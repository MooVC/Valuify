namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using static Valuify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenIsImmutableArrayIsCalled
{
    [Test]
    public void GivenANullCompilationThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        INamedTypeSymbol symbol = Substitute.For<INamedTypeSymbol>();
        Action action = () => symbol.IsImmutableArray(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "compilation", IsImmutableArrayCompilationRequired);
    }

    [Test]
    public void GivenANullTypeThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var compilation = CSharpCompilation.Create(nameof(WhenIsImmutableArrayIsCalled));
        Action action = () => INamedTypeSymbolExtensions.IsImmutableArray(default!, compilation);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "type", IsImmutableArrayTypeRequired);
    }
}