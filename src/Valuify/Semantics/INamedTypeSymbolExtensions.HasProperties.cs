namespace Valuify.Semantics
{
    using System;
    using System.Linq;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using Valuify.Model;

    using static Valuify.Semantics.INamedTypeSymbolExtensions_HasProperties_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="INamedTypeSymbol"/>.
    /// </summary>
    internal static partial class INamedTypeSymbolExtensions
    {
        /// <summary>
        /// Checks whether or not a <paramref name="class"/> has compatible properties.
        /// </summary>
        /// <param name="class">
        /// The class to check for compatible properties.
        /// </param>
        /// <param name="compilation">
        /// Used to determine characteristics of the properties, such as whether or not they are equatable.
        /// </param>
        /// <param name="predicate">
        /// The predicate to apply to the properties.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the <paramref name="class"/> defines compatible properties, otherwise <see langword="false"/>.
        /// </returns>
        public static bool HasProperties(this INamedTypeSymbol @class, Compilation compilation, Func<Property, bool> predicate)
        {
            _ = @class.MustNotBeNull(() => GuardExceptions.Missing(nameof(@class), HasPropertiesClassRequired));
            _ = compilation.MustNotBeNull(message: HasPropertiesCompilationRequired);
            _ = predicate.MustNotBeNull(message: HasPropertiesPredicateRequired);

            return @class
                .GetAllProperties(compilation)
                .Any(predicate);
        }
    }
}