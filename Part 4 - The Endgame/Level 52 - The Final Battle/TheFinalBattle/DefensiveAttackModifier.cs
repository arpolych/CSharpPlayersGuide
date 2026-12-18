namespace TheFinalBattle
{
    /// <summary>
    /// A general defensive attack modifier template used for all defensive
    /// attack modifiers used in the final battle.
    /// </summary>
    public abstract class DefensiveAttackModifier : IAttackModifier
    {
        public abstract string Name { get; }
        /// <summary>
        /// Damage reduction value of this defensive attack modifier.
        /// </summary>
        public abstract int DamageReduction { get; }

        public AttackData ApplyOn(AttackData attackData)
        {
            return ApplyDefenseOn(attackData);
        }

        /// <summary>
        /// The defensive attack modifier gets applied onto the attack data.
        /// </summary>
        /// <param name="attackData">Attack data that are going to be affected by this modifier.</param>
        /// <returns>The modified attack data that have this modifier's effect.</returns>
        protected abstract AttackData ApplyDefenseOn(AttackData attackData);

        /// <summary>
        /// Applies the damage reduction value of this modifier.
        /// </summary>
        /// <param name="attackData">Attack data on which this modifier will apply a damage reduction effect.</param>
        /// <returns>Modified attack data with the damage reduction effect of this modifier.</returns>
        protected AttackData ApplyDamageReductionOn(AttackData attackData)
        {
            int reduction = attackData.DecreaseDamage(DamageReduction);

            if (reduction > 0)
            {
                Console.WriteLine($"   >> {Name} reduced the attack by {reduction} point.");
            }

            return attackData;
        }
    }
}
