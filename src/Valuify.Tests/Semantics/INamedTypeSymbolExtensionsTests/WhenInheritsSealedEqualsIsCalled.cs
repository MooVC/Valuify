namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using static Valuify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenInheritsSealedEqualsIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.InheritsSealedEquals(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", InheritsSealedEqualsClassRequired);
    }
}