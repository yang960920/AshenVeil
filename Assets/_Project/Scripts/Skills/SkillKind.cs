namespace AshenVeil.Skills
{
    /// <summary>
    /// How SkillCaster executes a skill. Demo v1 supports four behaviors; new kinds are
    /// appended to the end (the integer value is used by serialized SkillData assets).
    /// </summary>
    public enum SkillKind
    {
        /// <summary>Directional box in the aim direction (basic attack shape).</summary>
        MeleeBox = 0,

        /// <summary>Circle around the player damaging every enemy inside.</summary>
        AoeCircle = 1,

        /// <summary>Reposition toward the aim direction, then damage a circle at the landing point.</summary>
        Dash = 2,

        /// <summary>Timed self stat buff (no damage).</summary>
        SelfBuff = 3
    }
}
