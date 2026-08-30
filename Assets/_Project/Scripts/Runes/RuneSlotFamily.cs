namespace AshenVeil.Runes
{
    /// <summary>
    /// The three rune slot directions per skill (Docs/Planning rune plan section 6).
    /// Slot unlock levels: Transform from start, Operation at 18, Amplify at 35
    /// (see RuneLoadoutModel.GetUnlockLevel).
    /// Do not reorder existing entries (the integer value is serialized on SkillRuneData
    /// assets and in save files); only append new entries to the end.
    /// </summary>
    public enum RuneSlotFamily
    {
        /// <summary>변형 - changes how the skill feels (shape, area, added buff type). Never pure damage.</summary>
        Transform = 0,

        /// <summary>운용 - changes timing (wind-up, duration, cycle, cooldown), trading one axis for another.</summary>
        Operation = 1,

        /// <summary>증폭 - raises damage or buff strength with an explicit cost on another axis.</summary>
        Amplify = 2
    }
}
