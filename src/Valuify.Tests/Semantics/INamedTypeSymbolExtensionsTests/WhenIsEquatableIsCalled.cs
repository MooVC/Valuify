namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using static Valuify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenIsEquatableIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var compilation = CSharpCompilation.Create(nameof(WhenIsEquatableIsCalled));
        Action action = () => INamedTypeSymbolExtensions.IsEquatable(null!, compilation);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", IsEquatableClassRequired);
    }

    [Test]
    public void GivenANullCompilationThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        INamedTypeSymbol symbol = Substitute.For<INamedTypeSymbol>();
        Action action = () => symbol.IsEquatable(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "compilation", IsEquatableCompilationRequired);
    }
}