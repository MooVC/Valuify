namespace Valuify.Semantics.PropertyNameEqualityComparerTests;

using Microsoft.CodeAnalysis;

public sealed class WhenEqualsIsCalled
{
    [Test]
    public void GivenTwoNullSymbolsThenTheyAreEqual()
    {
        // Arrange
        PropertyNameEqualityComparer comparer = PropertyNameEqualityComparer.Instance;

        // Act
        bool equal = comparer.Equals(default!, default!);

        // Assert
        equal.ShouldBeTrue();
    }

    [Test]
    public void GivenOneNullSymbolThenTheyAreNotEqual()
    {
        // Arrange
        PropertyNameEqualityComparer comparer = PropertyNameEqualityComparer.Instance;
        IPropertySymbol property = Substitute.For<IPropertySymbol>();

        // Act
        bool left = comparer.Equals(default!, property);
        bool right = comparer.Equals(property, default!);

        // Assert
        left.ShouldBeFalse();
        right.ShouldBeFalse();
    }
}