using System;

namespace AshenVeil.Progression
{
    public static class ExperienceBonus
    {
        // Retain fractional bonus XP so small rewards still receive exactly 5% over time.
        public static int Apply(int amount, float percent, ref double remainder)
        {
            if (amount <= 0 || percent <= 0) return amount;
            double bonus = amount * (double)percent / 100d + remainder;
            double whole = Math.Floor(bonus + 1e-9d);
            remainder = Math.Max(0d, bonus - whole);
            return (int)Math.Min(int.MaxValue, amount + whole);
        }
    }
}
