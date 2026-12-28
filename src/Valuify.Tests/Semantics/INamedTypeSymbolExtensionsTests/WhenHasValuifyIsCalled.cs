namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using static Valuify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenHasValuifyIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var compilation = CSharpCompilation.Create(nameof(WhenHasValuifyIsCalled));
        Action action = () => INamedTypeSymbolExtensions.HasValuify(default!, compilation);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", HasValuifyClassRequired);
    }

    [Test]
    public void GivenANullCompilationThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        INamedTypeSymbol symbol = Substitute.For<INamedTypeSymbol>();
        Action action = () => symbol.HasValuify(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "compilation", HasValuifyCompilationRequired);
    }

    [Test]
    public void GivenANullSymbolThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.HasValuify(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "symbol", HasValuifySymbolRequired);
    }
}