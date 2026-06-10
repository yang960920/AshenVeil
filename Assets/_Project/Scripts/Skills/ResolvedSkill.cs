namespace AshenVeil.Skills
{
    /// <summary>
    /// A skill's effective numbers after purchased enhancement nodes are applied.
    /// Built by SkillTreeModel.Resolve (or From for the raw, tree-less values).
    /// </summary>
    public readonly struct ResolvedSkill
    {
        public readonly SkillData Source;
        public readonly float Damage;
        public readonly float DamageMultiplier;
        public readonly float Cooldown;
        public readonly float Range;
        public readonly float Width;
        public readonly float Radius;
        public readonly float DashDistance;
        public readonly float BuffAttackPower;
        public readonly float BuffDuration;

        public SkillKind Kind => Source != null ? Source.Kind : SkillKind.MeleeBox;

        public ResolvedSkill(SkillData source, float damage, float damageMultiplier, float cooldown,
            float range, float width, float radius, float dashDistance, float buffAttackPower, float buffDuration)
        {
            Source = source;
            Damage = damage;
            DamageMultiplier = damageMultiplier;
            Cooldown = cooldown;
            Range = range;
            Width = width;
            Radius = radius;
            DashDistance = dashDistance;
            BuffAttackPower = buffAttackPower;
            BuffDuration = buffDuration;
        }

        /// <summary>Raw values straight from the SkillData, with no tree enhancements.</summary>
        public static ResolvedSkill From(SkillData skill)
        {
            return new ResolvedSkill(
                skill,
                skill.Damage,
                skill.DamageMultiplier,
                skill.Cooldown,
                skill.Range,
                skill.AttackWidth,
                skill.Radius,
                skill.DashDistance,
                skill.BuffAttackPower,
                skill.BuffDuration);
        }
    }
}
