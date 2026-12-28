namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using static Valuify.Semantics.INamedTypeSymbolExtensions_CanOverrideToString_Resources;

public sealed class WhenCanOverrideToStringIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.CanOverrideToString(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", CanOverrideToStringClassRequired);
    }
}