namespace Valuify.Visitors.GenerateEqualityOperatorWhenSubjectVisitedTests;

using Valuify.Model;

using static Valuify.Visitors.GenerateEqualityOperatorWhenSubjectVisited_Resources;

public sealed class WhenObserveIsCalled
{
    [Test]
    public void GivenANullInstanceThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var visitor = new GenerateEqualityOperatorWhenSubjectVisited();
        Action action = () => visitor.Observe(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "instance", ObserveInstanceRequired);
    }

    [Test]
    public void GivenANullRootThenAnArgumentExceptionIsThrown()
    {
        // Arrange
        var visitor = new GenerateEqualityOperatorWhenSubjectVisited();
        var instance = new Subject.Graph(default!);
        Action action = () => visitor.Observe(instance);

        // Act and Assert
        GuardAssert.Throws<ArgumentException>(action, "instance", ObserveRootRequired);
    }
}