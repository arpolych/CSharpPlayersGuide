namespace TheFinalBattle
{
    /// <summary>
    /// The binary helm iron offensive attack modifier used in the "Final Battle".
    /// </summary>
    public class BinaryHelmIron : OffensiveAttackModifier
    {
        /// <summary>
        /// Attack modifier's name.
        /// </summary>
        public override string Name => "Binary Helm Iron";
        /// <summary>
        /// Attack modifier's damage increase.
        /// </summary>
        public override int DamageIncrease
        {
            get
            {
                string temp = string.Empty;

                for (int i = 0; i < 3; i++)
                    temp += Battle.Randomness.Next(2);

                return Convert.ToInt32(temp);
            }
        }

        /// <summary>
        /// Applies the binary helm iron offensive attack modifier on the specified attack data.
        /// </summary>
        /// <param name="attackData">The attack data to modify.</param>
        /// <returns>The modified attack data with the binary helm iron offense modifier applied to them.</returns>
        protected override AttackData ApplyOffenseOn(AttackData attackData)
        {
            throw new NotImplementedException();
        }
    }
}
