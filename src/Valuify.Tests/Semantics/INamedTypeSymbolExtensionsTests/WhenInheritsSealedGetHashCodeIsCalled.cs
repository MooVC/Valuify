namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using static Valuify.Semantics.INamedTypeSymbolExtensions_InheritsSealedGetHashCode_Resources;

public sealed class WhenInheritsSealedGetHashCodeIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => INamedTypeSymbolExtensions.InheritsSealedGetHashCode(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", InheritsSealedGetHashCodeClassRequired);
    }
}