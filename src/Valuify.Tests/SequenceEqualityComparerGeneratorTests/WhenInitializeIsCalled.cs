namespace Valuify.SequenceEqualityComparerGeneratorTests;

using Light.GuardClauses.Exceptions;

using static Valuify.SequenceEqualityComparerGenerator_Resources;

public sealed class WhenInitializeIsCalled
{
    [Test]
    public void GivenADefaultContextThenAnArgumentDefaultExceptionIsThrown()
    {
        // Arrange
        var generator = new SequenceEqualityComparerGenerator();
        Action action = () => generator.Initialize(default);

        // Act and Assert
        GuardAssert.Throws<ArgumentDefaultException>(action, "context", InitializeContextRequired);
    }
}