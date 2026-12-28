namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using Light.GuardClauses.Exceptions;
using Microsoft.CodeAnalysis;

using static Valuify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenInheritsSealedIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.InheritsSealed(default!, nameof(ToString), SpecialType.System_String);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", InheritsSealedClassRequired);
    }

    [Test]
    [Arguments(default, typeof(ArgumentNullException))]
    [Arguments("", typeof(EmptyStringException))]
    [Arguments("  ", typeof(WhiteSpaceStringException))]
    public void GivenAnInvalidNameThenAnExceptionIsThrown(string? name, Type expected)
    {
        // Arrange
        INamedTypeSymbol symbol = Substitute.For<INamedTypeSymbol>();
        Action action = () => symbol.InheritsSealed(name!, SpecialType.System_String);

        // Act and Assert
        GuardAssert.Throws(action, expected, "name", InheritsSealedNameRequired);
    }

    [Test]
    public void GivenAnUndefinedReturnTypeThenAnEnumValueNotDefinedExceptionIsThrown()
    {
        // Arrange
        INamedTypeSymbol symbol = Substitute.For<INamedTypeSymbol>();
        Action action = () => symbol.InheritsSealed(nameof(ToString), (SpecialType)(-1));

        // Act and Assert
        GuardAssert.Throws<EnumValueNotDefinedException>(action, "return", InheritsSealedReturnInvalid);
    }
}