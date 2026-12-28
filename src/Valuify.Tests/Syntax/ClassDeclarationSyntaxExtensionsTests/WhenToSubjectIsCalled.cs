namespace Valuify.Syntax.ClassDeclarationSyntaxExtensionsTests;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using static Valuify.Syntax.ClassDeclarationSyntaxExtensions_Resources;

public sealed class WhenToSubjectIsCalled
{
    [Test]
    public void GivenANullCompilationThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        ClassDeclarationSyntax syntax = SyntaxFactory.ClassDeclaration(nameof(WhenToSubjectIsCalled));
        Action action = () => syntax.ToSubject(default!, default);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "compilation", ToSubjectCompilationRequired);
    }

    [Test]
    public void GivenANullSyntaxNodeThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var compilation = CSharpCompilation.Create(nameof(WhenToSubjectIsCalled));
        Action action = () => ClassDeclarationSyntaxExtensions.ToSubject(default!, compilation, default);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "syntax", ToSubjectSyntaxRequired);
    }
}