namespace Valuify.Syntax.TypeDeclarationSyntaxExtensionsTests;

using static Valuify.Syntax.TypeDeclarationSyntaxExtensions_Resources;

public sealed class WhenIsPartialIsCalled
{
    [Test]
    public void GivenANullSyntaxNodeThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => TypeDeclarationSyntaxExtensions.IsPartial(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "syntax", IsPartialSyntaxRequired);
    }
}