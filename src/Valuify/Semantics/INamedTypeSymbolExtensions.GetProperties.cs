namespace Valuify.Semantics
{
    using System.Collections.Generic;
    using System.Linq;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using Valuify.Model;

    using static Valuify.Semantics.INamedTypeSymbolExtensions_Resources;

    internal static partial class INamedTypeSymbolExtensions
    {
        /// <summary>
        /// Returns a collection of <see cref="Property"/> for each property belonging to <paramref name="class"/>.
        /// </summary>
        /// <param name="class">
        /// The class from which the properties are to be retrieved.
        /// </param>
        /// <param name="compilation">
        /// The compilation used to resolve the types and attributes of the properties.
        /// </param>
        /// <returns>
        /// The collection of <see cref="Property"/> for each property belonging to <paramref name="class"/>.
        /// </returns>
        public static IReadOnlyList<Property> GetProperties(this INamedTypeSymbol @class, Compilation compilation)
        {
            _ = @class.MustNotBeNull(() => GuardExceptions.Missing(nameof(@class), GetPropertiesClassRequired));
            _ = compilation.MustNotBeNull(message: GetPropertiesCompilationRequired);

            return @class
                .GetAllProperties(compilation)
                .ToArray();
        }
    }
}