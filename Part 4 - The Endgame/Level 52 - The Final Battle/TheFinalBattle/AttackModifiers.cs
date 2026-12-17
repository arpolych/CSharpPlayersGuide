namespace TheFinalBattle
{
    /// <summary>
    /// Main template of the attack modifiers in the "Final Battle".
    /// </summary>
    public interface IAttackModifier
    {
        /// <summary>
        /// Name of the attack modifier.
        /// </summary>
        string Name { get; }
        /// <summary>
        /// Applies the attack modifier on the provided attack data.
        /// </summary>
        /// <param name="attackData">The attack data the modifier will apply on.</param>
        /// <returns>The attack data with the attack modifier applied on them.</returns>
        AttackData ApplyOn(AttackData attackData);
    }

    /// <summary>
    /// Main template of the offensive attack modifiers in the "Final Battle".
    /// </summary>
    public abstract class OffensiveAttackModifier : IAttackModifier
    {
        /// <summary>
        /// Name of the offensive attack modifier.
        /// </summary>
        public abstract string Name { get; }
        /// <summary>
        /// The value of damage increase this modifier is going to have.
        /// </summary>
        public abstract int DamageIncrease { get; }

        /// <summary>
        /// Applies the offensive attack modifier on the specified attack data.
        /// </summary>
        /// <param name="attackData">Some attack data this modifier will apply itself on.</param>
        /// <returns>Returns the attack data with certain value alterations.</returns>
        public AttackData ApplyOn(AttackData attackData)
        {
            return ApplyOffenseOn(attackData);
        }

        /// <summary>
        /// Applies the offense modifier effect on the given attack data.
        /// </summary>
        /// <param name="attackData">The attack data to apply the offense modifier.</param>
        /// <returns>The modified attack data.</returns>
        protected abstract AttackData ApplyOffenseOn(AttackData attackData);

        /// <summary>
        /// Applies a damage increase on the specified attack data.
        /// </summary>
        /// <param name="attackData">The attack data to modify.</param>
        /// <returns>The modified attack data with a damage increase applied to them.</returns>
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

    /// <summary>
    /// The defensive attack modifier used in the "Final Battle".
    /// </summary>
    public abstract class DefensiveAttackModifier : IAttackModifier
    {
        /// <summary>
        /// Defensive's attack modifier's name.
        /// </summary>
        public abstract string Name { get; }
        /// <summary>
        /// Defensive's attack modifier's damage reduction value.
        /// </summary>
        public abstract int DamageReduction { get; }

        /// <summary>
        /// Applies the defensive attack modifier on the specified attack data.
        /// </summary>
        /// <param name="attackData">Some attack data this modifier will apply itself on.</param>
        /// <returns>Returns the attack data with certain value alterations.</returns>
        public AttackData ApplyOn(AttackData attackData)
        {
            return ApplyDefenseOn(attackData);
        }

        /// <summary>
        /// Applies the defense modifier effect on the given attack data.
        /// </summary>
        /// <param name="attackData">The attack data to apply the defense modifier.</param>
        /// <returns>The modified attack data.</returns>
        protected abstract AttackData ApplyDefenseOn(AttackData attackData);

        /// <summary>
        /// Applies a damage decrease on the specified attack data.
        /// </summary>
        /// <param name="attackData">The attack data to modify.</param>
        /// <returns>The modified attack data with a damage decrease applied to them.</returns>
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
