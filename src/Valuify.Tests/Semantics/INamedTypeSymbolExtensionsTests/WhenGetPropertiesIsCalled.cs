namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using static Valuify.Semantics.INamedTypeSymbolExtensions_GetProperties_Resources;

public sealed class WhenGetPropertiesIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var compilation = CSharpCompilation.Create(nameof(WhenGetPropertiesIsCalled));
        Action action = () => INamedTypeSymbolExtensions.GetProperties(null!, compilation);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", GetPropertiesClassRequired);
    }

    [Test]
    public void GivenANullCompilationThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var symbol = Substitute.For<INamedTypeSymbol>();
        Action action = () => symbol.GetProperties(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "compilation", GetPropertiesCompilationRequired);
    }
}