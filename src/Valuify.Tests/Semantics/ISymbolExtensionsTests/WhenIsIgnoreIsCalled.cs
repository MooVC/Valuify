namespace Valuify.Semantics.ISymbolExtensionsTests;

using static Valuify.Semantics.ISymbolExtensions_IsIgnore_Resources;

public sealed class WhenIsIgnoreIsCalled
{
    [Test]
    public void GivenANullSymbolThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => ISymbolExtensions.IsIgnore(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "symbol", IsIgnoreSymbolRequired);
    }
}