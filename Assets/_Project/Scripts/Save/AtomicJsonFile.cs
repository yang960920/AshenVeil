using System;
using System.IO;

namespace AshenVeil.Save
{
    /// <summary>
    /// Corruption-resistant JSON file IO shared by SaveSystem and CharacterRoster (owner
    /// request 2026-07-29): every write lands in a temp file first and only replaces the
    /// target once fully written, keeping the previous good content as a .bak sibling - a
    /// crash mid-write can therefore never leave a half-written save as the only copy, and a
    /// failed write never clobbers the existing file with empty data. Reads fall back to the
    /// .bak when the main file is unreadable. Plain C#; callers handle their own logging so
    /// this stays engine-free for EditMode tests.
    /// </summary>
    public static class AtomicJsonFile
    {
        private const string TempSuffix = ".tmp";
        private const string BackupSuffix = ".bak";

        /// <summary>
        /// Atomically writes <paramref name="content"/> to <paramref name="path"/>:
        /// temp write -> replace, with the previous file preserved at path.bak. Returns false
        /// (target untouched) on any IO failure.
        /// </summary>
        public static bool Write(string path, string content)
        {
            string tempPath = path + TempSuffix;
            try
            {
                string directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllText(tempPath, content);

                if (File.Exists(path))
                {
                    // Replace is atomic on the same volume and keeps the old content as .bak -
                    // the built-in recovery copy for the read fallback below.
                    File.Replace(tempPath, path, path + BackupSuffix);
                }
                else
                {
                    File.Move(tempPath, path);
                }
                return true;
            }
            catch (Exception)
            {
                // The half-written temp must not linger and must never be mistaken for a save.
                try
                {
                    if (File.Exists(tempPath))
                    {
                        File.Delete(tempPath);
                    }
                }
                catch (Exception)
                {
                    // Best-effort cleanup only.
                }
                return false;
            }
        }

        /// <summary>
        /// Reads and CONTENT-validates the file, falling back to its .bak sibling whenever the
        /// main copy is missing, unreadable, or fails the caller's validation (corrupt JSON,
        /// wrong version, failed data checks) - the .bak holds the previous good write, so a
        /// half-corrupted main file no longer wins just because it could be opened.
        /// <paramref name="fromBackup"/> reports a successful backup recovery so callers can
        /// log it. Returns null only when BOTH copies fail. A recovery deliberately does NOT
        /// rewrite the main file here - read paths never write; the next regular atomic save
        /// heals it, and the broken main copy stays available for inspection until then.
        /// </summary>
        public static string ReadValidatedWithBackupFallback(string path, Func<string, bool> isValid, out bool fromBackup)
        {
            fromBackup = false;
            string main = TryRead(path);
            if (main != null && (isValid == null || isValid(main)))
            {
                return main;
            }
            string backup = TryRead(path + BackupSuffix);
            if (backup != null && (isValid == null || isValid(backup)))
            {
                fromBackup = true;
                return backup;
            }
            return null;
        }

        private static string TryRead(string path)
        {
            try
            {
                return File.Exists(path) ? File.ReadAllText(path) : null;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
