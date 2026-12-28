namespace Valuify.AttributeAnalyzerTests;

using static Valuify.AttributeAnalyzer_Resources;

public sealed class WhenInitializeIsCalled
{
    [Test]
    public void GivenANullContextWhenInitializingTheIgnoreAttributeAnalyzerThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var analyzer = new IgnoreAttributeAnalyzer();
        Action action = () => analyzer.Initialize(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "context", InitializeContextRequired);
    }

    [Test]
    public void GivenANullContextWhenInitializingTheValuifyAttributeAnalyzerThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var analyzer = new ValuifyAttributeAnalyzer();
        Action action = () => analyzer.Initialize(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "context", InitializeContextRequired);
    }
}