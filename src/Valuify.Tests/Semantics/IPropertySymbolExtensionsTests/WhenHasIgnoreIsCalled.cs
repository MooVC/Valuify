namespace Valuify.Semantics.IPropertySymbolExtensionsTests;

using static Valuify.Semantics.IPropertySymbolExtensions_Resources;

public sealed class WhenHasIgnoreIsCalled
{
    [Test]
    public void GivenANullPropertyThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => IPropertySymbolExtensions.HasIgnore(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "property", HasIgnorePropertyRequired);
    }
}