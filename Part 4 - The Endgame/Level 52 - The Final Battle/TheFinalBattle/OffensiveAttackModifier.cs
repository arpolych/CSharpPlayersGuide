namespace TheFinalBattle
{
    /// <summary>
    /// A general offensive attack modifier template used for all offensive
    /// attack modifiers used in the final battle.
    /// </summary>
    public abstract class OffensiveAttackModifier : IAttackModifier
    {
        public abstract string Name { get; }
        /// <summary>
        /// Damage increase offered by this offensive modifier.
        /// </summary>
        public abstract int DamageIncrease { get; }

        public AttackData ApplyOn(AttackData attackData)
        {
            return ApplyOffenseOn(attackData);
        }

        /// <summary>
        /// Applies the offensive modifier on the attack data.
        /// </summary>
        /// <param name="attackData">Attack data the offensive effect will apply on.</param>
        /// <returns>Modified attack data from the offensive effect of this modifier.</returns>
        protected abstract AttackData ApplyOffenseOn(AttackData attackData);

        /// <summary>
        /// Applies the damage increase offered by this modifier.
        /// </summary>
        /// <param name="attackData">Attack data whose damage will be increased by this modifier.</param>
        /// <returns>Modified attack data from the damage increase offered by this modifier.</returns>
        protected AttackData ApplyDamageIncreaseOn(AttackData attackData)
        {
            int increase = attackData.IncreaseDamage(DamageIncrease);

            if (increase > 0)
            {
                Console.WriteLine($"   >> {Name} increased the attack by {increase} points.");
            }

            return attackData;
        }
    }
}
