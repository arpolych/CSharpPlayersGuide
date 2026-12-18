namespace TheFinalBattle
{
    /// <summary>
    /// All attack modifiers used in the final battle ought to implement
    /// this interface in order to work properly.
    /// It ensures that all modifiers apply on attack data and that always
    /// have a name.
    /// </summary>
    public interface IAttackModifier
    {
        /// <summary>
        /// Modifier's name.
        /// </summary>
        string Name { get; }
        /// <summary>
        /// Applies modifier's effect on attack data.
        /// </summary>
        /// <param name="attackData">Attack data to modify.</param>
        /// <returns>Modfied attack data.</returns>
        AttackData ApplyOn(AttackData attackData);
    }
}
