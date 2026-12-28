namespace Valuify.Semantics.INamedTypeSymbolExtensionsTests;

using Light.GuardClauses.Exceptions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Valuify.Model;

using static Valuify.Semantics.INamedTypeSymbolExtensions_Resources;

public sealed class WhenToSubjectIsCalled
{
    [Test]
    public void GivenANullClassThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var compilation = CSharpCompilation.Create(nameof(WhenToSubjectIsCalled));
        Action action = () => INamedTypeSymbolExtensions.ToSubject(default!, compilation, [], nameof(Subject));

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "class", ToSubjectClassRequired);
    }

    [Test]
    public void GivenANullCompilationThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        INamedTypeSymbol symbol = Substitute.For<INamedTypeSymbol>();
        Action action = () => symbol.ToSubject(default!, [], nameof(Subject));

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "compilation", ToSubjectCompilationRequired);
    }

    [Test]
    public void GivenANullNestingListThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        INamedTypeSymbol symbol = Substitute.For<INamedTypeSymbol>();
        var compilation = CSharpCompilation.Create(nameof(WhenToSubjectIsCalled));
        Action action = () => symbol.ToSubject(compilation, default!, nameof(Subject));

        // Act and Assert
        GuardAssert.Throws<ArgumentNullException>(action, "nesting", ToSubjectNestingRequired);
    }

    [Test]
    [Arguments(default, typeof(ArgumentNullException))]
    [Arguments("", typeof(EmptyStringException))]
    [Arguments("  ", typeof(WhiteSpaceStringException))]
    public void GivenAnInvalidTypeThenAnExceptionIsThrown(string? type, Type expected)
    {
        // Arrange
        INamedTypeSymbol symbol = Substitute.For<INamedTypeSymbol>();
        var compilation = CSharpCompilation.Create(nameof(WhenToSubjectIsCalled));
        Action action = () => symbol.ToSubject(compilation, [], type!);

        // Act and Assert
        GuardAssert.Throws(action, expected, "type", ToSubjectTypeRequired);
    }
}