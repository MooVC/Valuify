namespace Valuify.HashCodeGeneratorTests;

using Light.GuardClauses.Exceptions;

using static Valuify.HashCodeGenerator_Resources;

public sealed class WhenInitializeIsCalled
{
    [Test]
    public void GivenADefaultContextThenAnArgumentDefaultExceptionIsThrown()
    {
        // Arrange
        var generator = new HashCodeGenerator();
        Action action = () => generator.Initialize(default);

        // Act and Assert
        GuardAssert.Throws<ArgumentDefaultException>(action, "context", InitializeContextRequired);
    }
}