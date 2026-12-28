namespace Valuify.Syntax.TypeDeclarationSyntaxExtensionsTests;

using static Valuify.Syntax.TypeDeclarationSyntaxExtensions_IsPartial_Resources;

public sealed class WhenIsPartialIsCalled
{
    [Test]
    public void GivenANullSyntaxNodeThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => TypeDeclarationSyntaxExtensions.IsPartial(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "syntax", IsPartialSyntaxRequired);
    }
}