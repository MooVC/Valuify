namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using static Valuify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenCanOverrideEqualsIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.CanOverrideEquals(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", CanOverrideEqualsClassRequired);
    }
}