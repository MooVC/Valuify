namespace Valuify.Visitors
{
    using System.Collections.Generic;
    using System.Linq;
    using Graphify;
    using Light.GuardClauses;
    using MooVC.Syntax.CSharp;
    using Valuify.Model;
    using Valuify.Syntax;

    using static Valuify.Visitors.GenerateToStringOverrideWhenSubjectVisited_Resources;
    using Property = Valuify.Model.Property;

    /// <summary>
    /// Generates the source needed to support <see cref="object.ToString()"/>.
    /// </summary>
    internal sealed class GenerateToStringOverrideWhenSubjectVisited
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
            if (!subject.CanOverrideToString)
            {
                yield break;
            }

            string value = string.Format(EmptyValue, subject.Name);

            Property[] properties = subject.Properties
                .Where(property => !property.IsIgnored)
                .ToArray();

            if (properties.Length > 0)
            {
                IEnumerable<string> values = properties.Select((property, index) => string.Format(PropertyValue, property.Name, index));
                string format = string.Format(Format, subject.Name, string.Join(", ", values));
                IEnumerable<string> names = properties.Select(property => property.Name);
                string parameters = string.Join(", ", names);

                value = string.Format(Value, format, parameters);
            }

            Method method = Method.Undefined
                .Named(nameof(ToString))
                .WithExtensibility(Modifiers.Override)
                .Returns(Result.Void.OfType(typeof(string)))
                .WithBody(string.Format(Body, value));

            yield return subject.ToSource(nameof(ToString), method);
        }
    }
}