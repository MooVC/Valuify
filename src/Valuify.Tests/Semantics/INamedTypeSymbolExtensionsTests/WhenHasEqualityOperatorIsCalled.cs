namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using static Valuify.Semantics.INamedTypeSymbolExtensions_HasEqualityOperator_Resources;

public sealed class WhenHasEqualityOperatorIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.HasEqualityOperator(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", HasEqualityOperatorClassRequired);
    }
}