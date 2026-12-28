namespace Valuify.Semantics.ISymbolExtensionsTests;

using static Valuify.Semantics.ISymbolExtensions_Resources;

public sealed class WhenIsValuifyIsCalled
{
    [Test]
    public void GivenANullSymbolThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => ISymbolExtensions.IsValuify(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "symbol", IsValuifySymbolRequired);
    }
}