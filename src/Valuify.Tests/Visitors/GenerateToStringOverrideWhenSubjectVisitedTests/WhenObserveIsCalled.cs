namespace Valuify.Visitors.GenerateToStringOverrideWhenSubjectVisitedTests;

using Valuify.Model;

using static Valuify.Visitors.GenerateToStringOverrideWhenSubjectVisited_Resources;

public sealed class WhenObserveIsCalled
{
    [Test]
    public void GivenANullInstanceThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var visitor = new GenerateToStringOverrideWhenSubjectVisited();
        Action action = () => visitor.Observe(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "instance", ObserveInstanceRequired);
    }

    [Test]
    public void GivenANullRootThenAnArgumentExceptionIsThrown()
    {
        // Arrange
        var visitor = new GenerateToStringOverrideWhenSubjectVisited();
        var instance = new Subject.Graph(null!);
        Action action = () => visitor.Observe(instance);

        // Act and Assert
        GuardAssert.Throws<ArgumentException>(action, "instance", ObserveRootRequired);
    }
}