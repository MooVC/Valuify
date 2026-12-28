namespace Valuify.Semantics
{
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;

    using static Valuify.Semantics.INamedTypeSymbolExtensions_CanOverrideGetHashCode_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="INamedTypeSymbol"/>.
    /// </summary>
    internal static partial class INamedTypeSymbolExtensions
    {
        /// <summary>
        /// Determines whether or not the <paramref name="class"/> can override <see cref="object.GetHashCode()"/>.
        /// </summary>
        /// <param name="class">
        /// The <paramref name="class"/> to be checked.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the <paramref name="class"/> can override <see cref="object.GetHashCode()"/>, otherwise <see langword="false"/>.
        /// </returns>
        public static bool CanOverrideGetHashCode(this INamedTypeSymbol @class)
        {
            _ = @class.MustNotBeNull(() => GuardExceptions.Missing(nameof(@class), CanOverrideGetHashCodeClassRequired));

            return @class.CanOverride(nameof(GetHashCode), SpecialType.System_Int32);
        }
    }
}