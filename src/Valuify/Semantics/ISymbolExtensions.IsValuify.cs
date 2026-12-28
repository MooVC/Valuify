namespace Valuify.Semantics
{
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;

    using static Valuify.Semantics.ISymbolExtensions_IsValuify_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="ISymbol"/>.
    /// </summary>
    internal static partial class ISymbolExtensions
    {
        /// <summary>
        /// Determines whether or not the <paramref name="symbol"/> represents the Valuify attribute.
        /// </summary>
        /// <param name="symbol">
        /// The symbol to check.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the <paramref name="symbol"/> is the Valuify attribute, otherwise <see langword="false"/>.
        /// </returns>
        public static bool IsValuify(this ISymbol symbol)
        {
            _ = symbol.MustNotBeNull(message: IsValuifySymbolRequired);

            return symbol.IsAttribute(ValuifyAttributeGenerator.Name);
        }
    }
}