namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using Light.GuardClauses.Exceptions;
using Microsoft.CodeAnalysis;

using static Valuify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenCanOverrideIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.CanOverride(default!, nameof(ToString), SpecialType.System_String);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", CanOverrideClassRequired);
    }

    [Test]
    [Arguments(default, typeof(ArgumentNullException))]
    [Arguments("", typeof(EmptyStringException))]
    [Arguments("  ", typeof(WhiteSpaceStringException))]
    public void GivenAnInvalidNameThenAnExceptionIsThrown(string? name, Type expected)
    {
        // Arrange
        INamedTypeSymbol symbol = Substitute.For<INamedTypeSymbol>();
        Action action = () => symbol.CanOverride(name!, SpecialType.System_String);

        // Act and Assert
        GuardAssert.Throws(action, expected, "name", CanOverrideNameRequired);
    }

    [Test]
    public void GivenAnUndefinedReturnTypeThenAnEnumValueNotDefinedExceptionIsThrown()
    {
        // Arrange
        INamedTypeSymbol symbol = Substitute.For<INamedTypeSymbol>();
        Action action = () => symbol.CanOverride(nameof(ToString), (SpecialType)(-1));

        // Act and Assert
        GuardAssert.Throws<EnumValueNotDefinedException>(action, "return", CanOverrideReturnInvalid);
    }
}