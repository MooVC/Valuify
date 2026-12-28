namespace Valuify.Semantics.ISymbolExtensionsTests;

using static Valuify.Semantics.ISymbolExtensions_IsValuify_Resources;

public sealed class WhenIsValuifyIsCalled
{
    [Test]
    public void GivenANullSymbolThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => ISymbolExtensions.IsValuify(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "symbol", IsValuifySymbolRequired);
    }
}