namespace Valuify.Syntax.SyntaxNodeExtensionsTests;

using Light.GuardClauses.Exceptions;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using static Valuify.Syntax.SyntaxNodeExtensions_Resources;

public sealed class WhenGetParentIsCalled
{
    [Test]
    public void GivenADefaultContextThenAnArgumentDefaultExceptionIsThrown()
    {
        // Arrange
        ClassDeclarationSyntax syntax = SyntaxFactory.ClassDeclaration(nameof(WhenGetParentIsCalled));
        Action action = () => syntax.GetParent<TypeDeclarationSyntax>(default);

        // Act and Assert
        GuardAssert.Throws<ArgumentDefaultException>(action, "context", GetParentContextRequired);
    }

    [Test]
    public void GivenADefaultContextWhenReturningTheParentThenAnArgumentDefaultExceptionIsThrown()
    {
        // Arrange
        ClassDeclarationSyntax syntax = SyntaxFactory.ClassDeclaration(nameof(WhenGetParentIsCalled));
        Action action = () => syntax.GetParent<TypeDeclarationSyntax>(default, out _);

        // Act and Assert
        GuardAssert.Throws<ArgumentDefaultException>(action, "context", GetParentContextRequired);
    }

    [Test]
    public void GivenANullSyntaxNodeThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => SyntaxNodeExtensions.GetParent<TypeDeclarationSyntax>(default!, default);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "syntax", GetParentSyntaxRequired);
    }

    [Test]
    public void GivenANullSyntaxNodeWhenReturningTheParentThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => SyntaxNodeExtensions.GetParent<TypeDeclarationSyntax>(default!, default, out _);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "syntax", GetParentSyntaxRequired);
    }
}