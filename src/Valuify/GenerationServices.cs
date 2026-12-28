namespace Valuify
{
    using System;
    using System.Collections.Generic;
    using Light.GuardClauses;
    using Valuify.Model;
    using Valuify.Visitors;

    using static Valuify.GenerationServices_Resources;

    /// <summary>
    /// Provides the source generation visitors to the model navigator.
    /// </summary>
    internal sealed class GenerationServices
        : IServiceProvider
    {
        private static readonly ISubjectVisitor<Subject.Graph, Source>[] _visitors =
        {
            new GenerateEqualityOperatorWhenSubjectVisited(),
            new GenerateEqualsOverrideWhenSubjectVisited(),
            new GenerateEquatableMembersWhenSubjectVisited(),
            new GenerateGetHashCodeOverrideWhenSubjectVisited(),
            new GenerateInequalityOperatorWhenSubjectVisited(),
            new GenerateToStringOverrideWhenSubjectVisited(),
        };

        /// <inheritdoc/>
        public object GetService(Type serviceType)
        {
            _ = serviceType.MustNotBeNull(message: GetServiceServiceTypeRequired);

            return serviceType == typeof(IEnumerable<ISubjectVisitor<Subject.Graph, Source>>) ? _visitors : default;
        }
    }
}