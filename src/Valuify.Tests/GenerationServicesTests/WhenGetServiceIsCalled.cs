namespace Valuify.GenerationServicesTests;

using static Valuify.GenerationServices_Resources;

public sealed class WhenGetServiceIsCalled
{
    [Test]
    public void GivenANullServiceTypeThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var services = new GenerationServices();
        Action action = () => services.GetService(default!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "serviceType", GetServiceServiceTypeRequired);
    }
}