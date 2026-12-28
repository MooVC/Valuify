namespace Valuify.Visitors.GenerateGetHashCodeOverrideWhenSubjectVisitedTests;

using Valuify.Model;

using static Valuify.Visitors.GenerateGetHashCodeOverrideWhenSubjectVisited_Resources;

public sealed class WhenObserveIsCalled
{
    [Test]
    public void GivenANullInstanceThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var visitor = new GenerateGetHashCodeOverrideWhenSubjectVisited();
        Action action = () => visitor.Observe(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "instance", ObserveInstanceRequired);
    }

    [Test]
    public void GivenANullRootThenAnArgumentExceptionIsThrown()
    {
        // Arrange
        var visitor = new GenerateGetHashCodeOverrideWhenSubjectVisited();
        var instance = new Subject.Graph(null!);
        Action action = () => visitor.Observe(instance);

        // Act and Assert
        GuardAssert.Throws<ArgumentException>(action, "instance", ObserveRootRequired);
    }
}