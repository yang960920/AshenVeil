using System.Text;
using AshenVeil.Inventory;
using AshenVeil.Items;
using UnityEngine;

namespace AshenVeil.UI
{
    public static class ItemSetTooltip
    {
        public static string Build(ItemSetData set, EquipmentSet worn)
        {
            if (set == null) return "";
            int count = worn?.CountSetPieces(set) ?? 0;
            string green = ColorUtility.ToHtmlStringRGB(RarityColors.SetColor);
            var text = new StringBuilder();
            text.AppendLine();
            text.Append("<color=#").Append(green).Append('>');
            text.AppendFormat(UiTextSource.Get("ui.set.title"), UiTextSource.Get(set.NameKey), count, set.Members.Count);
            text.AppendLine("</color>");
            foreach (var member in set.Members)
            {
                if (member == null) continue;
                bool equipped = worn?.Get(member.EquipmentSlot)?.ItemId == member.ItemId;
                text.Append("<color=#").Append(equipped ? green : "8C8980").Append('>');
                text.Append(UiTextSource.Get(member.DisplayNameKey)).AppendLine("</color>");
            }
            foreach (var threshold in set.Thresholds)
            {
                text.Append("<color=#").Append(count >= threshold.pieces ? green : "8C8980").Append('>');
                text.AppendFormat(UiTextSource.Get("ui.set.threshold"), threshold.pieces,
                    string.Format(UiTextSource.Get(threshold.descriptionKey), threshold.experiencePercent,
                        threshold.shoutPowerPercent, threshold.shoutDurationPercent));
                text.AppendLine("</color>");
            }
            return text.ToString();
        }
    }
}
