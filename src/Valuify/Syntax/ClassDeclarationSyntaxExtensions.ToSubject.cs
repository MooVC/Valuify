namespace Valuify.Syntax
{
    using System.Collections.Generic;
    using System.Threading;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;
    using Microsoft.CodeAnalysis.CSharp.Syntax;
    using Valuify.Model;
    using Valuify.Semantics;

    using static Valuify.Syntax.ClassDeclarationSyntaxExtensions_ToSubject_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="ClassDeclarationSyntax"/>.
    /// </summary>
    internal static partial class ClassDeclarationSyntaxExtensions
    {
        /// <summary>
        /// Maps the required Semantics from the <paramref name="syntax"/>, using the <paramref name="compilation"/>
        /// and places it within an instance of <see cref="Subject"/>.
        ///
        /// The semantics will only be mapped if the <paramref name="syntax"/> is annotated with the Valuify attribute and it,
        /// along with its parents, are marked as partial.
        /// </summary>
        /// <param name="syntax">
        /// The syntax for the class to be mapped.
        /// </param>
        /// <param name="compilation">
        /// Information relating to the compilation, used to obtain the semantic model for <paramref name="syntax"/>.
        /// </param>
        /// <param name="cancellationToken">
        /// A <see cref="CancellationToken" /> that can be used to cancel the operation.
        /// </param>
        /// <returns>
        /// When the <paramref name="syntax"/> is annotated with the Valuify attribute and it, and its parents are marked as partial,
        /// the required semantics mapped from <paramref name="syntax"/> using <paramref name="compilation"/>, otherwise <see langword="null"/>.
        /// </returns>
        public static Subject ToSubject(this ClassDeclarationSyntax syntax, Compilation compilation, CancellationToken cancellationToken)
        {
            _ = syntax.MustNotBeNull(message: ToSubjectSyntaxRequired);
            _ = compilation.MustNotBeNull(message: ToSubjectCompilationRequired);

            var nesting = new Stack<Nesting>();

            if (!syntax.IsPartial())
            {
                return default;
            }

            SemanticModel model = compilation.GetSemanticModel(syntax.SyntaxTree);
            ISymbol symbol = model.GetDeclaredSymbol(syntax, cancellationToken: cancellationToken);

            if (!(symbol is INamedTypeSymbol @class && @class.IsSupported(nesting)))
            {
                return default;
            }

            string type = GetTypeReference(@class, model, syntax.OpenBraceToken.Span.End);

            return @class.ToSubject(compilation, nesting.ToArray(), type);
        }

        private static string GetTypeReference(INamedTypeSymbol symbol, SemanticModel model, int position)
        {
            string qualified = symbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

            if (symbol.ContainingType?.IsGenericType != true)
            {
                return qualified;
            }

            TypeSyntax syntax = SyntaxFactory.ParseTypeName(qualified);
            ITypeSymbol resolved = model.GetSpeculativeTypeInfo(position, syntax, SpeculativeBindingOption.BindAsTypeOrNamespace).Type;

            // A nested type can hide an enclosing type parameter used in the qualified name.
            return SymbolEqualityComparer.Default.Equals(resolved, symbol)
                ? qualified
                : symbol.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
        }
    }
}