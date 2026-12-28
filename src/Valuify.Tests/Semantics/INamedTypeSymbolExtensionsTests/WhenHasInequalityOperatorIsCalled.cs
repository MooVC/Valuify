namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using static Valuify.Semantics.INamedTypeSymbolExtensions_HasInequalityOperator_Resources;

public sealed class WhenHasInequalityOperatorIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.HasInequalityOperator(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", HasInequalityOperatorClassRequired);
    }
}