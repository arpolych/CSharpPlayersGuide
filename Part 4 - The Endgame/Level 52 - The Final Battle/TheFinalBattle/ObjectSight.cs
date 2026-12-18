namespace TheFinalBattle
{
    /// <summary>
    /// Object sight is a defensive attack modifier used by the final battle's characters.
    /// </summary>
    public class ObjectSight : DefensiveAttackModifier
    {
        /// <summary>
        /// Object sight's name.
        /// </summary>
        public override string Name { get; } = "OBJECT SIGHT";
        /// <summary>
        /// The damage reduction of object sight.
        /// </summary>
        public override int DamageReduction { get; } = 2;

        /// <summary>
        /// Applied the Object Sight defense modifier on the attack data.
        /// </summary>
        /// <param name="attackData">The attack data to modify.</param>
        /// <returns>Attack data modifed by Object Sight.</returns>
        protected override AttackData ApplyDefenseOn(AttackData attackData)
        {
            if (attackData.DamageType == DamageType.Decoding)
            {
                return base.ApplyDamageReductionOn(attackData);
            }

            return attackData;
        }
    }
}
