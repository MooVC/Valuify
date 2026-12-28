namespace Valuify.Semantics
{
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;

    using static Valuify.Semantics.INamedTypeSymbolExtensions_HasInequalityOperator_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="INamedTypeSymbol"/>.
    /// </summary>
    internal static partial class INamedTypeSymbolExtensions
    {
        private const string InequalityOperatorName = "op_Inequality";

        /// <summary>
        /// Determines whether or not the <paramref name="class"/> declares an its own inequality operator.
        /// </summary>
        /// <param name="class">
        /// The <paramref name="class"/> to be checked.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the <paramref name="class"/> declares the inequality operator, otherwise <see langword="false"/>.
        /// </returns>
        public static bool HasInequalityOperator(this INamedTypeSymbol @class)
        {
            _ = @class.MustNotBeNull(() => GuardExceptions.Missing(nameof(@class), HasInequalityOperatorClassRequired));

            return @class.HasOperator(InequalityOperatorName);
        }
    }
}