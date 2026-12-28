namespace Valuify.Semantics.IPropertySymbolExtensionsTests;

using static Valuify.Semantics.IPropertySymbolExtensions_HasIgnore_Resources;

public sealed class WhenHasIgnoreIsCalled
{
    [Test]
    public void GivenANullPropertyThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => IPropertySymbolExtensions.HasIgnore(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "property", HasIgnorePropertyRequired);
    }
}