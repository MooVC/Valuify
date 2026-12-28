namespace Valuify.Semantics
{
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;

    using static Valuify.Semantics.ISymbolExtensions_IsIgnore_Resources;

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
        public static bool IsIgnore(this ISymbol symbol)
        {
            _ = symbol.MustNotBeNull(message: IsIgnoreSymbolRequired);

            return symbol.IsAttribute(IgnoreAttributeGenerator.Name);
        }
    }
}