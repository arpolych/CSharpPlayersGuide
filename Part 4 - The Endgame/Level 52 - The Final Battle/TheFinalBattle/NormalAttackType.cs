namespace TheFinalBattle
{
    /// <summary>
    /// All the requirements of attack types found in the final battle game.
    /// </summary>
    public interface IAttackType
    {
        /// <summary>
        /// Attack's name.
        /// </summary>
        string Name { get; }
        /// <summary>
        /// Generates the attack data (when the attack is used).
        /// </summary>
        /// <returns></returns>
        AttackData GenerateAttackData();
    }

    #region - Standard Character Attack Types.
    /// <summary>
    /// All the requirements of normal attack types found in the final battle game.
    /// </summary>
    public abstract class NormalAttackType : IAttackType
    {
        public abstract string Name { get; }
        public abstract AttackData GenerateAttackData();
    }

    /// <summary>
    /// Punch -- a normal attack type in the game.
    /// </summary>
    public class Punch : NormalAttackType
    {
        public override string Name => "PUNCH";

        public override AttackData GenerateAttackData()
            => new(damage: 1, missRate: 15);
    }

    /// <summary>
    /// Bone crunch -- a normal attack type in the game.
    /// </summary>
    public class BoneCrunch : NormalAttackType
    {
        public override string Name => "BONE CRUNCH";

        public override AttackData GenerateAttackData()
            => new(damage: Battle.Randomness.Next(2), missRate: 12);
    }

    /// <summary>
    /// Unraveling attack -- a normal attack type in the game.
    /// </summary>
    public class UnravelingAttack : NormalAttackType
    {
        public override string Name => "UNRAVELING";

        public override AttackData GenerateAttackData()
            => new(damage: Battle.Randomness.Next(4),
                   missRate: 10,
                   damageType: DamageType.Decoding);
    }

    /// <summary>
    /// Bite -- a normal attack type in the game.
    /// </summary>
    public class Bite : NormalAttackType
    {
        public override string Name => "BITE";

        public override AttackData GenerateAttackData()
            => new(damage: 1, missRate: 5);
    }
    #endregion

    #region - Special Attack Types
    /// <summary>
    /// All the requirements of special attack types found in the final battle game.
    /// </summary>
    public abstract class SpecialAttackType : IAttackType
    {
        public abstract string Name { get; }

        /// <summary>
        /// Multiplier effect of the special attack.
        /// </summary>
        public int Multiplier { get; internal set; } = 1;

        /// <summary>
        /// The equippable gear item who has this attack type.
        /// </summary>
        public EquippableGearItem? Weapon { get; }

        /// <summary>
        /// Creates a special attack type object.
        /// </summary>
        public SpecialAttackType() { }

        /// <summary>
        /// Creates a special attack type with a weapon (gear item).
        /// </summary>
        /// <param name="weapon">Weapon used with this special attack type.</param>
        public SpecialAttackType(EquippableGearItem weapon) { Weapon = weapon; }

        public abstract AttackData GenerateAttackData();
    }

    /// <summary>
    /// Slash attack -- a special attack type in the game.
    /// </summary>
    public class SlashAttackType : SpecialAttackType
    {
        public override string Name => "SLASH";

        public override AttackData GenerateAttackData()
            => new(damage: 2 * Multiplier, missRate: 21);
    }

    /// <summary>
    /// Stab attack -- a special attack type in the game.
    /// </summary>
    public class StabAttackType : SpecialAttackType
    {
        public override string Name => "STAB";

        public override AttackData GenerateAttackData()
            => new(damage: 1 * Multiplier, missRate: 23);
    }

    /// <summary>
    /// Quick shot attack type -- a special attack type in the game.
    /// </summary>
    public class QuickShotAttackType : SpecialAttackType
    {
        public override string Name => "Quick Shot";

        public override AttackData GenerateAttackData()
            => new(damage: 3 * Multiplier, missRate: 50);
    }

    /// <summary>
    /// Bit slash -- a special attack type in the game.
    /// </summary>
    public class BitSlash : SpecialAttackType
    {
        public override string Name { get; } = "BIT SLASH";

        public override AttackData GenerateAttackData()
            => new(damage: 3 * Multiplier, missRate: 26);
    }

    /// <summary>
    /// Binary helm powered slash -- a special attack type in the game.
    /// </summary>
    public class BinaryHelmPoweredSlash : SpecialAttackType
    {
        public override string Name => "B-HELM POWERED SLASH";

        /// <summary>
        /// Creates a binary helm powered slash object.
        /// </summary>
        /// <param name="theBinaryHelm"></param>
        public BinaryHelmPoweredSlash(EquippableGearItem theBinaryHelm)
            : base(theBinaryHelm) { }

        public override AttackData GenerateAttackData()
            => new(damage: ((3 * Multiplier) + Weapon!.GearOffenseModifier!.DamageIncrease), missRate: 11);
    }
    #endregion

    /// <summary>
    /// Holds all information relating to every attack action that occurs in the game.
    /// </summary>
    public class AttackData
    {
        /// <summary>
        /// Damage value.
        /// </summary>
        public int Damage { get; private set; }

        /// <summary>
        /// Miss rate.
        /// </summary>
        public int MissRate { get; private set; }

        /// <summary>
        /// Damage type of this attack.
        /// </summary>
        public DamageType DamageType { get; private set; }

        /// <summary>
        /// Flag of a missed attack or not.
        /// </summary>
        private bool? _hasMissed;

        /// <summary>
        /// Creates an attack data object with 3 settings.
        /// </summary>
        /// <param name="damage">Damage value of the attack.</param>
        /// <param name="missRate">Miss-rate of the attack.</param>
        /// <param name="damageType">Damage type of this attack.</param>
        public AttackData(int damage, int missRate, DamageType damageType = default)
        {
            Damage = damage;
            MissRate = missRate;
            DamageType = damageType;
        }

        /// <summary>
        /// Informs if attack has missed or not.
        /// </summary>
        /// <returns>True for missed; false for otherwise.</returns>
        public bool HasMissedTarget()
        {
            if (!_hasMissed.HasValue)
            {
                var rolledValue = Battle.Randomness.Next(100); // [0, 99] values...

                _hasMissed = (0 <= rolledValue) && (rolledValue < MissRate);
            }

            return _hasMissed.Value;
        }

        /// <summary>
        /// Increases damage value of the attack.
        /// </summary>
        /// <param name="amount">Amount to increase the attack damage.</param>
        /// <returns>The increased damage amount.</returns>
        public int IncreaseDamage(int amount)
        {
            if (amount <= 0) return 0;
            else
            {
                Damage += amount;

                return amount;
            }
        }

        /// <summary>
        /// Decreases damage value of the attack.
        /// </summary>
        /// <param name="amount">Amount to decrease the attack daamge.</param>
        /// <returns>The decrease damage amount.</returns>
        public int DecreaseDamage(int amount)
        {
            int newDamage = Damage - amount;
            if (newDamage < 0) newDamage = 0;

            if (Damage <= newDamage) return 0;
            else
            {
                int reduction = Damage - newDamage;

                Damage = newDamage;

                return reduction;
            }
        }
    }
}
