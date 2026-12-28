namespace Valuify.Semantics.ISymbolExtensionsTests;

using Light.GuardClauses.Exceptions;
using static Valuify.Semantics.ISymbolExtensions_Resources;
using ISymbol = Microsoft.CodeAnalysis.ISymbol;

public sealed class WhenIsAttributeIsCalled
{
    [Test]
    public void GivenANullSymbolThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => ISymbolExtensions.IsAttribute(default!, nameof(Valuify));

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "symbol", IsAttributeSymbolRequired);
    }

    [Test]
    [Arguments(default, typeof(ArgumentNullException))]
    [Arguments("", typeof(EmptyStringException))]
    [Arguments("  ", typeof(WhiteSpaceStringException))]
    public void GivenAnInvalidNameThenAnExceptionIsThrown(string? name, Type expected)
    {
        // Arrange
        ISymbol symbol = Substitute.For<ISymbol>();
        Action action = () => symbol.IsAttribute(name!);

        // Act and Assert
        GuardAssert.Throws(action, expected, "name", IsAttributeNameRequired);
    }
}