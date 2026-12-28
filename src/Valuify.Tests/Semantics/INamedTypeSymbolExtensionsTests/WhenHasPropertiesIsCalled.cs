namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using static Valuify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenHasPropertiesIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var compilation = CSharpCompilation.Create(nameof(WhenHasPropertiesIsCalled));
        Action action = () => INamedTypeSymbolExtensions.HasProperties(default!, compilation, _ => true);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", HasPropertiesClassRequired);
    }

    [Test]
    public void GivenANullCompilationThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        INamedTypeSymbol symbol = Substitute.For<INamedTypeSymbol>();
        Action action = () => symbol.HasProperties(default!, _ => true);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "compilation", HasPropertiesCompilationRequired);
    }

    [Test]
    public void GivenANullPredicateThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        INamedTypeSymbol symbol = Substitute.For<INamedTypeSymbol>();
        var compilation = CSharpCompilation.Create(nameof(WhenHasPropertiesIsCalled));
        Action action = () => symbol.HasProperties(compilation, default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "predicate", HasPropertiesPredicateRequired);
    }
}