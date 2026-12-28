namespace Valuify.Syntax.ClassDeclarationSyntaxExtensionsTests;

using Microsoft.CodeAnalysis.CSharp;

using static Valuify.Syntax.ClassDeclarationSyntaxExtensions_ToSubject_Resources;

public sealed class WhenToSubjectIsCalled
{
    [Test]
    public void GivenANullCompilationThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var syntax = SyntaxFactory.ClassDeclaration(nameof(WhenToSubjectIsCalled));
        Action action = () => syntax.ToSubject(null!, default);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "compilation", ToSubjectCompilationRequired);
    }

    [Test]
    public void GivenANullSyntaxNodeThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var compilation = CSharpCompilation.Create(nameof(WhenToSubjectIsCalled));
        Action action = () => ClassDeclarationSyntaxExtensions.ToSubject(null!, compilation, default);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "syntax", ToSubjectSyntaxRequired);
    }
}