namespace Valuify.Syntax.SubjectExtensionsTests;

using Light.GuardClauses.Exceptions;
using MooVC.Syntax;
using MooVC.Syntax.CSharp;
using Valuify.Model;

using static Valuify.Syntax.SubjectExtensions_ToSource_Resources;
using Type = System.Type;

public sealed class WhenToSourceIsCalled
{
    [Test]
    public void GivenANullComparisonThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var subject = new Subject();
        Action action = () => subject.ToSource(nameof(Subject), comparison: null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "comparison", ToSourceComparisonRequired);
    }

    [Test]
    public void GivenANullContractThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var subject = new Subject();
        Action action = () => subject.ToSource(nameof(Subject), contract: null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "contract", ToSourceContractRequired);
    }

    [Test]
    public void GivenANullMemberThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var subject = new Subject();
        Action action = () => subject.ToSource(nameof(Subject), member: null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "member", ToSourceMemberRequired);
    }

    [Test]
    public void GivenANullMethodThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var subject = new Subject();
        Action action = () => subject.ToSource(nameof(Subject), method: null!);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "method", ToSourceMethodRequired);
    }

    [Test]
    public void GivenANullSubjectWhenGeneratingAComparisonThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => SubjectExtensions.ToSource(null!, nameof(Subject), Comparison.Undefined);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "subject", ToSourceSubjectRequired);
    }

    [Test]
    public void GivenANullSubjectWhenGeneratingAMemberThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => SubjectExtensions.ToSource(null!, nameof(Subject), Snippet.Empty);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "subject", ToSourceSubjectRequired);
    }

    [Test]
    public void GivenANullSubjectWhenGeneratingAMethodThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => SubjectExtensions.ToSource(null!, nameof(Subject), Method.Undefined);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "subject", ToSourceSubjectRequired);
    }

    [Test]
    public void GivenANullSubjectWhenGeneratingAnInterfaceThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action action = () => SubjectExtensions.ToSource(null!, nameof(Subject), Symbol.Undefined);

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "subject", ToSourceSubjectRequired);
    }

    [Test]
    [Arguments(null, typeof(ArgumentNullException))]
    [Arguments("", typeof(EmptyStringException))]
    [Arguments("  ", typeof(WhiteSpaceStringException))]
    public void GivenAnInvalidHintWhenGeneratingAComparisonThenAnExceptionIsThrown(string? hint, Type expected)
    {
        // Arrange
        var subject = new Subject();
        Action action = () => subject.ToSource(hint!, Comparison.Undefined);

        // Act and Assert
        GuardAssert.Throws(action, expected, "hint", ToSourceHintRequired);
    }

    [Test]
    [Arguments(null, typeof(ArgumentNullException))]
    [Arguments("", typeof(EmptyStringException))]
    [Arguments("  ", typeof(WhiteSpaceStringException))]
    public void GivenAnInvalidHintWhenGeneratingAMemberThenAnExceptionIsThrown(string? hint, Type expected)
    {
        // Arrange
        var subject = new Subject();
        Action action = () => subject.ToSource(hint!, Snippet.Empty);

        // Act and Assert
        GuardAssert.Throws(action, expected, "hint", ToSourceHintRequired);
    }

    [Test]
    [Arguments(null, typeof(ArgumentNullException))]
    [Arguments("", typeof(EmptyStringException))]
    [Arguments("  ", typeof(WhiteSpaceStringException))]
    public void GivenAnInvalidHintWhenGeneratingAMethodThenAnExceptionIsThrown(string? hint, Type expected)
    {
        // Arrange
        var subject = new Subject();
        Action action = () => subject.ToSource(hint!, Method.Undefined);

        // Act and Assert
        GuardAssert.Throws(action, expected, "hint", ToSourceHintRequired);
    }

    [Test]
    [Arguments(null, typeof(ArgumentNullException))]
    [Arguments("", typeof(EmptyStringException))]
    [Arguments("  ", typeof(WhiteSpaceStringException))]
    public void GivenAnInvalidHintWhenGeneratingAnInterfaceThenAnExceptionIsThrown(string? hint, Type expected)
    {
        // Arrange
        var subject = new Subject();
        Action action = () => subject.ToSource(hint!, Symbol.Undefined);

        // Act and Assert
        GuardAssert.Throws(action, expected, "hint", ToSourceHintRequired);
    }
}