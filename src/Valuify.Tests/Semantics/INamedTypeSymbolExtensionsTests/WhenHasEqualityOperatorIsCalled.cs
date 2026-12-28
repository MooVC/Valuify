namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using static Valuify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenHasEqualityOperatorIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.HasEqualityOperator(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", HasEqualityOperatorClassRequired);
    }
}