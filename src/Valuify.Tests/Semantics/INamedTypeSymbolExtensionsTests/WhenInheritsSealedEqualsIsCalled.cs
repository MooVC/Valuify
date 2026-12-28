namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using static Valuify.Semantics.INamedTypeSymbolExtensions_InheritsSealedEquals_Resources;

public sealed class WhenInheritsSealedEqualsIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.InheritsSealedEquals(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", InheritsSealedEqualsClassRequired);
    }
}