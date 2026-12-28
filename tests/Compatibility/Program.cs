namespace Valuify.Compatibility;

internal static class Program
{
    private static void Main()
    {
        var route = new Route("Morning", "Oak", "Elm");
        var equivalent = new Route("Evening", "Oak", "Elm");
        var reversed = new Route("Morning", "Elm", "Oak");
        IEquatable<Route> equatable = route;

        if (!equatable.Equals(equivalent) || route != equivalent)
        {
            throw new InvalidOperationException("Routes with the same stops must be equal regardless of their labels.");
        }

        if (route.GetHashCode() != equivalent.GetHashCode())
        {
            throw new InvalidOperationException("Equal routes must have the same hash code.");
        }

        if (route == reversed)
        {
            throw new InvalidOperationException("Changing the order of the stops must change route equality.");
        }
    }
}

[Valuify]
internal sealed partial class Route(string label, params string[] stops)
{
    [Ignore]
    public string Label { get; } = label;

    public string[] Stops { get; } = stops;
}