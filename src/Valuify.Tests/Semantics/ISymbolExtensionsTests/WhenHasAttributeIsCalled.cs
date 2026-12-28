namespace Valuify.Semantics.ISymbolExtensionsTests;

using static Valuify.Semantics.ISymbolExtensions_Resources;
using ISymbol = Microsoft.CodeAnalysis.ISymbol;

public sealed class WhenHasAttributeIsCalled
{
    [Test]
    public void GivenANullPredicateThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        ISymbol symbol = Substitute.For<ISymbol>();
        Action action = () => symbol.HasAttribute(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "predicate", HasAttributePredicateRequired);
    }

    [Test]
    public void GivenANullSymbolThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => ISymbolExtensions.HasAttribute(null!, _ => true);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "symbol", HasAttributeSymbolRequired);
    }
}