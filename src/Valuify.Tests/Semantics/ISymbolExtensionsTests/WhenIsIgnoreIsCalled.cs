namespace Valuify.Semantics.ISymbolExtensionsTests;

using static Valuify.Semantics.ISymbolExtensions_Resources;

public sealed class WhenIsIgnoreIsCalled
{
    [Test]
    public void GivenANullSymbolThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => ISymbolExtensions.IsIgnore(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "symbol", IsIgnoreSymbolRequired);
    }
}