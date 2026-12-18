namespace TheFinalBattle
{
    /// <summary>
    /// The stone defensive attack modifier used in the "Final Battle".
    /// </summary>
    public class StoneArmor : DefensiveAttackModifier
    {
        /// <summary>
        /// Defensive's modifier name.
        /// </summary>
        public override string Name { get; } = "STONE ARMOR";
        /// <summary>
        /// Defensive's modifier damage increase.
        /// </summary>
        public override int DamageReduction { get; } = 1;

        /// <summary>
        /// Applies the stone defensive attack modifier on the specified attack data.
        /// </summary>
        /// <param name="attackData">The attack data to modify.</param>
        /// <returns>The modified attack data with the stone offense modifier applied to them.</returns>
        protected override AttackData ApplyDefenseOn(AttackData attackData)
        {
            return base.ApplyDamageReductionOn(attackData);
        }
    }
}
