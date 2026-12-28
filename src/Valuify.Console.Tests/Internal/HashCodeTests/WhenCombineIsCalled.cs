namespace Valuify.Internal.HashCodeTests;

public sealed class WhenCombineIsCalled
{
    [Test]
    public void GivenANullArrayThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => HashCode.Combine(null!);

        // Act
        ArgumentNullException exception = Should.Throw<ArgumentNullException>(action);

        // Assert
        exception.ParamName.ShouldBe("values");
        exception.Message.ShouldStartWith("The array of values to combine cannot be null.");
    }

    [Test]
    public void GivenANullElementThenItsHashIsZero()
    {
        // Arrange
        object[] values = [null!];

        // Act
        int result = HashCode.Combine(values);

        // Assert
        result.ShouldBe(HashCode.Combine(0));
    }
}