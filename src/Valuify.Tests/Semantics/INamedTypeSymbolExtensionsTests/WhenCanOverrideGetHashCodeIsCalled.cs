namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using static Valuify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenCanOverrideGetHashCodeIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.CanOverrideGetHashCode(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", CanOverrideGetHashCodeClassRequired);
    }
}