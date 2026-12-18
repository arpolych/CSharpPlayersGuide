namespace TheFinalBattle
{
    /// <summary>
    /// The stone offensive attack modifier used in the "Final Battle".
    /// </summary>
    public class Stone : OffensiveAttackModifier
    {
        /// <summary>
        /// Attack modifier's name.
        /// </summary>
        public override string Name { get; } = "Stone";
        /// <summary>
        /// Attack modifier's damage increase.
        /// </summary>
        public override int DamageIncrease { get; } = 3;

        /// <summary>
        /// Applies the stone offensive attack modifier on the specified attack data.
        /// </summary>
        /// <param name="attackData">The attack data to modify.</param>
        /// <returns>The modified attack data with the stone offense modifier applied to them.</returns>
        protected override AttackData ApplyOffenseOn(AttackData attackData)
        {
            return base.ApplyDamageIncreaseOn(attackData);
        }
    }
}
