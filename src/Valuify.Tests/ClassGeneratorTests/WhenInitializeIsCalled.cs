namespace Valuify.ClassGeneratorTests;

using Light.GuardClauses.Exceptions;

using static Valuify.ClassGenerator_Resources;

public sealed class WhenInitializeIsCalled
{
    [Test]
    public void GivenADefaultContextThenAnArgumentDefaultExceptionIsThrown()
    {
        // Arrange
        var generator = new ClassGenerator();
        Action action = () => generator.Initialize(default);

        // Act and Assert
        GuardAssert.Throws<ArgumentDefaultException>(action, "context", InitializeContextRequired);
    }
}