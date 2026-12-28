namespace Valuify.Visitors.GenerateEquatableMembersWhenSubjectVisitedTests;

using Valuify.Model;

using static Valuify.Visitors.GenerateEquatableMembersWhenSubjectVisited_Resources;

public sealed class WhenObserveIsCalled
{
    [Test]
    public void GivenANullInstanceThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var visitor = new GenerateEquatableMembersWhenSubjectVisited();
        Action action = () => visitor.Observe(null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "instance", ObserveInstanceRequired);
    }

    [Test]
    public void GivenANullRootThenAnArgumentExceptionIsThrown()
    {
        // Arrange
        var visitor = new GenerateEquatableMembersWhenSubjectVisited();
        var instance = new Subject.Graph(null!);
        Action action = () => visitor.Observe(instance);

        // Act and Assert
        GuardAssert.Throws<ArgumentException>(action, "instance", ObserveRootRequired);
    }
}