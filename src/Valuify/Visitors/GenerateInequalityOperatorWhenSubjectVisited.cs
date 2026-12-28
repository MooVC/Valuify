namespace Valuify.Visitors
{
    using System.Collections.Generic;
    using Graphify;
    using Light.GuardClauses;
    using MooVC.Syntax.CSharp;
    using Valuify.Model;
    using Valuify.Syntax;

    using static Valuify.Visitors.GenerateInequalityOperatorWhenSubjectVisited_Resources;

    /// <summary>
    /// Generates the source needed to support the inequality operator.
    /// </summary>
    internal sealed class GenerateInequalityOperatorWhenSubjectVisited
        : ISubjectVisitor<Subject.Graph, Source>
    {
        /// <inheritdoc/>
        public IEnumerable<Source> Observe(Subject.Graph instance)
        {
            IGraph<Subject> graph = instance.MustNotBeNull(message: ObserveInstanceRequired);
            Subject subject = graph.Root.MustNotBeNull(() => GuardExceptions.Invalid(nameof(instance), ObserveRootRequired));

            return Generate(subject);
        }

        private static IEnumerable<Source> Generate(Subject subject)
        {
            if (subject.HasInequalityOperator)
            {
                yield break;
            }

            Comparison comparison = Comparison.Undefined
                .WithOperator(Comparison.Types.Inequality)
                .WithBody(Source);

            yield return subject.ToSource("Inequality", comparison);
        }
    }
}