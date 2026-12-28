namespace Valuify.Semantics.PropertyNameEqualityComparerTests;

using Microsoft.CodeAnalysis;

using static Valuify.Semantics.PropertyNameEqualityComparer_Resources;

public sealed class WhenGetHashCodeIsCalled
{
    [Test]
    public void GivenANullNameThenAnArgumentExceptionIsThrown()
    {
        // Arrange
        IPropertySymbol property = Substitute.For<IPropertySymbol>();
        _ = property.Name.Returns((string)null!);
        Action action = () => PropertyNameEqualityComparer.Instance.GetHashCode(property);

        // Act and Assert
        GuardAssert.Throws<ArgumentException>(action, "obj", GetHashCodeNameRequired);
    }

    [Test]
    public void GivenANullPropertyThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => PropertyNameEqualityComparer.Instance.GetHashCode(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "obj", GetHashCodeObjRequired);
    }
}