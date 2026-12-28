namespace Valuify.Visitors
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Graphify;
    using Light.GuardClauses;
    using MooVC.Syntax;
    using MooVC.Syntax.CSharp;
    using Valuify.Model;
    using Valuify.Syntax;

    using static Valuify.Visitors.GenerateEquatableMembersWhenSubjectVisited_Resources;
    using Property = Valuify.Model.Property;

    /// <summary>
    /// Generates the source needed to support <see cref="IEquatable{T}"/>.
    /// </summary>
    internal sealed class GenerateEquatableMembersWhenSubjectVisited
        : ISubjectVisitor<Subject.Graph, Source>
    {
        private const string Conditional = "\n    && ";

        /// <inheritdoc/>
        public IEnumerable<Source> Observe(Subject.Graph instance)
        {
            IGraph<Subject> graph = instance.MustNotBeNull(message: ObserveInstanceRequired);
            Subject subject = graph.Root.MustNotBeNull(() => GuardExceptions.Invalid(nameof(instance), ObserveRootRequired));

            return Generate(subject);
        }

        private static IEnumerable<Source> Generate(Subject subject)
        {
            Symbol type = ToSymbol(subject.Type);

            if (!subject.IsEquatable)
            {
                yield return subject.ToSource("IEquatable", type.As(typeof(IEquatable<>)));
            }

            if (!subject.HasEquatable)
            {
                yield return GenerateImplementation(subject, type);
            }
        }

        private static Source GenerateImplementation(Subject subject, Symbol type)
        {
            IEnumerable<string> comparisons = subject.Properties
                .Where(property => !property.IsIgnored)
                .Select(property => string.Format(PropertyCondition, GetComparer(property), property.Name));

            string conditions = string.Join(Conditional, comparisons.DefaultIfEmpty("true"));
            var body = Snippet.From(Configuration.Options, string.Format(Body, conditions));

            Method method = Method.Undefined
                .Named(nameof(Equals))
                .Accepts(parameter => parameter
                    .Named("Other")
                    .OfType(type))
                .Returns(Result.Void.OfType(typeof(bool)))
                .WithBody(body);

            return subject.ToSource("IEquatable.Equals", method);
        }

        private static string GetComparer(Property property)
        {
            Symbol comparer = property.UsesSequenceEquality
                ? (Symbol)(Name: "SequenceEqualityComparer", Qualifier: "Valuify.Internal")
                : ToSymbol(property.Type)
                    .As(typeof(EqualityComparer<>));

            return comparer.ToSnippet(Configuration.Options);
        }

        private static Symbol ToSymbol(string type)
        {
            return (Qualification)(Moniker)type;
        }
    }
}