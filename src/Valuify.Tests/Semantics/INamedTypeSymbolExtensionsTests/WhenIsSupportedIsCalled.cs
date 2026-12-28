namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;
using Valuify.Model;

using static Valuify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenIsSupportedIsCalled
{
    [Test]
    public void GivenANullNestingStackThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        INamedTypeSymbol symbol = Substitute.For<INamedTypeSymbol>();
        Action action = () => symbol.IsSupported(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "nesting", IsSupportedNestingRequired);
    }

    [Test]
    public void GivenANullSymbolThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.IsSupported(default!, new Stack<Nesting>());

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "symbol", IsSupportedSymbolRequired);
    }
}