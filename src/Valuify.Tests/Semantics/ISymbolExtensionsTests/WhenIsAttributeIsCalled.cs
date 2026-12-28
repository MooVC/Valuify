namespace Valuify.Semantics.ISymbolExtensionsTests;

using Light.GuardClauses.Exceptions;
using static Valuify.Semantics.ISymbolExtensions_IsAttribute_Resources;
using ISymbol = Microsoft.CodeAnalysis.ISymbol;

public sealed class WhenIsAttributeIsCalled
{
    [Test]
    public void GivenANullSymbolThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => ISymbolExtensions.IsAttribute(null!, nameof(Valuify));

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "symbol", IsAttributeSymbolRequired);
    }

    [Test]
    [Arguments(null, typeof(ArgumentNullException))]
    [Arguments("", typeof(EmptyStringException))]
    [Arguments("  ", typeof(WhiteSpaceStringException))]
    public void GivenAnInvalidNameThenAnExceptionIsThrown(string? name, Type expected)
    {
        // Arrange
        var symbol = Substitute.For<ISymbol>();
        Action action = () => symbol.IsAttribute(name!);

        // Act and Assert
        GuardAssert.Throws(action, expected, "name", IsAttributeNameRequired);
    }
}