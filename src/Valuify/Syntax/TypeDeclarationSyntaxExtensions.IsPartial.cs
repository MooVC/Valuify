namespace Valuify.Syntax
{
    using System.Linq;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;
    using Microsoft.CodeAnalysis.CSharp.Syntax;

    using static Valuify.Syntax.TypeDeclarationSyntaxExtensions_IsPartial_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="TypeDeclarationSyntax"/>.
    /// </summary>
    internal static partial class TypeDeclarationSyntaxExtensions
    {
        /// <summary>
        /// Determines whether or not the <paramref name="syntax"/> provided is annotated with the partial keyword.
        /// </summary>
        /// <param name="syntax">
        /// The declaration for the type to be checked for the presence of the partial keyword.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the partial keyword is present on the <paramref name="syntax"/>, otherwise <see langword="false"/>.
        /// </returns>
        public static bool IsPartial(this TypeDeclarationSyntax syntax)
        {
            _ = syntax.MustNotBeNull(message: IsPartialSyntaxRequired);

            return syntax.Modifiers.Any(modifier => modifier.IsKind(SyntaxKind.PartialKeyword));
        }
    }
}