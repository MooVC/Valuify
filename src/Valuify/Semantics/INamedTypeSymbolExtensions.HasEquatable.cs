namespace Valuify.Semantics
{
    using System.Linq;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;

    using static Valuify.Semantics.INamedTypeSymbolExtensions_HasEquatable_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="INamedTypeSymbol"/>.
    /// </summary>
    internal static partial class INamedTypeSymbolExtensions
    {
        /// <summary>
        /// Determines whether or not the <paramref name="class"/> declares an implementaton for Equals.
        /// </summary>
        /// <param name="class">
        /// The <paramref name="class"/> to be checked.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the <paramref name="class"/> implements Equals, otherwise <see langword="false"/>.
        /// </returns>
        public static bool HasEquatable(this INamedTypeSymbol @class)
        {
            _ = @class.MustNotBeNull(() => GuardExceptions.Missing(nameof(@class), HasEquatableClassRequired));

            return @class
                .GetMembers(nameof(Equals))
                .OfType<IMethodSymbol>()
                .Any(method => method.ReturnType.SpecialType == SpecialType.System_Boolean
                            && method.Parameters.Length == 1
                            && SymbolEqualityComparer.Default.Equals(method.Parameters[0].Type.OriginalDefinition, @class));
        }
    }
}