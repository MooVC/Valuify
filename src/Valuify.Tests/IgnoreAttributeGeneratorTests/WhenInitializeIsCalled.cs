namespace Valuify.IgnoreAttributeGeneratorTests;

using Light.GuardClauses.Exceptions;

using static Valuify.IgnoreAttributeGenerator_Resources;

public sealed class WhenInitializeIsCalled
{
    [Test]
    public void GivenADefaultContextThenAnArgumentDefaultExceptionIsThrown()
    {
        // Arrange
        var generator = new IgnoreAttributeGenerator();
        Action action = () => generator.Initialize(default);

        // Act and Assert
        GuardAssert.Throws<ArgumentDefaultException>(action, "context", InitializeContextRequired);
    }
}