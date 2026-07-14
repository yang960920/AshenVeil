namespace AshenVeil.Skills
{
    /// <summary>
    /// How SkillCaster executes a skill. New kinds are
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
        SelfBuff = 3,

        /// <summary>Straight-flying projectile(s) toward the aim direction. Range = max travel distance.</summary>
        Projectile = 4,

        /// <summary>Circle damage at the cursor position, clamped to Range from the player.</summary>
        AoeAtCursor = 5,

        /// <summary>
        /// Committed radial melee cast around the player. Unlike AoeCircle, damage is delayed
        /// to the authored contact frame and movement/basic attacks stay locked for the animation.
        /// </summary>
        RadialMelee = 6
    }
}
