namespace TheFinalBattle
{
    /// <summary>
    /// The binary helm armor, a defensive attack modifier in the game.
    /// </summary>
    public class BinaryHelmArmor : DefensiveAttackModifier
    {
        /// <summary>
        /// "B-HELM ARMOR".
        /// </summary>
        public override string Name => "B-HELM ARMOR";
        /// <summary>
        /// Damage reduction.
        /// </summary>
        public override int DamageReduction
        {
            get
            {
                string temp = string.Empty;

                for (int i = 0; i < 3; i++)
                    temp += Battle.Randomness.Next(3);

                return Convert.ToInt32(temp);
            }
        }

        /// <summary>
        /// Applies the object sight defense modifier.
        /// </summary>
        /// <param name="attackData">The attack data to modify.</param>
        /// <returns>Attack data modified by the sight defense modifier.</returns>
        protected override AttackData ApplyDefenseOn(AttackData attackData)
        {
            return base.ApplyDamageReductionOn(attackData);
        }
    }

}
