namespace Valuify.ValuifyAttributeGeneratorTests;

using Light.GuardClauses.Exceptions;

using static Valuify.ValuifyAttributeGenerator_Resources;

public sealed class WhenInitializeIsCalled
{
    [Test]
    public void GivenADefaultContextThenAnArgumentDefaultExceptionIsThrown()
    {
        // Arrange
        var generator = new ValuifyAttributeGenerator();
        Action action = () => generator.Initialize(default);

        // Act and Assert
        GuardAssert.Throws<ArgumentDefaultException>(action, "context", InitializeContextRequired);
    }
}