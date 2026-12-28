namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using static Valuify.Semantics.INamedTypeSymbolExtensions_CanOverrideEquals_Resources;

public sealed class WhenCanOverrideEqualsIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.CanOverrideEquals(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", CanOverrideEqualsClassRequired);
    }
}