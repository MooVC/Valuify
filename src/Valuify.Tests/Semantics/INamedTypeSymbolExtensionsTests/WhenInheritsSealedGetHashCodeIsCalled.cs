namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using static Valuify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenInheritsSealedGetHashCodeIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.InheritsSealedGetHashCode(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", InheritsSealedGetHashCodeClassRequired);
    }
}