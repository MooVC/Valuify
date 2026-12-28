namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using static Valuify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenGetPropertiesIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var compilation = CSharpCompilation.Create(nameof(WhenGetPropertiesIsCalled));
        Action action = () => INamedTypeSymbolExtensions.GetProperties(default!, compilation);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", GetPropertiesClassRequired);
    }

    [Test]
    public void GivenANullCompilationThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        INamedTypeSymbol symbol = Substitute.For<INamedTypeSymbol>();
        Action action = () => symbol.GetProperties(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "compilation", GetPropertiesCompilationRequired);
    }
}