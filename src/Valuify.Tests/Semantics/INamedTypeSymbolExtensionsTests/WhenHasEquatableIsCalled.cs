namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using static Valuify.Semantics.INamedTypeSymbolExtensions_HasEquatable_Resources;

public sealed class WhenHasEquatableIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.HasEquatable(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", HasEquatableClassRequired);
    }
}