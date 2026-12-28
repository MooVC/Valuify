namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using static Valuify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenCanOverrideToStringIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.CanOverrideToString(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", CanOverrideToStringClassRequired);
    }
}