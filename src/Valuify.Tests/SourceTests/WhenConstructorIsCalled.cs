namespace Valuify.SourceTests;

using Light.GuardClauses.Exceptions;
using MooVC.Syntax;

using static Valuify.Source_Resources;

public sealed class WhenConstructorIsCalled
{
    [Test]
    [Arguments(default, typeof(ArgumentNullException))]
    [Arguments("", typeof(EmptyStringException))]
    [Arguments("  ", typeof(WhiteSpaceStringException))]
    public void GivenAnInvalidHintThenAnExceptionIsThrown(string? hint, Type expected)
    {
        // Arrange
        Action action = () => _ = new Source(Snippet.Empty, hint!);

        // Act and Assert
        GuardAssert.Throws(action, expected, "hint", ConstructorHintRequired);
    }

    [Test]
    public void GivenNullCodeThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => _ = new Source(default!, nameof(Source));

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "code", ConstructorCodeRequired);
    }
}