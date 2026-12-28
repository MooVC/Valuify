namespace Valuify.Syntax
{
    using Light.GuardClauses;
    using MooVC.Syntax;
    using MooVC.Syntax.CSharp;
    using Valuify.Model;

    using static Valuify.Syntax.SubjectExtensions_Resources;

    /// <summary>
    /// Builds partial class declarations for the subject's generated members.
    /// </summary>
    internal static partial class SubjectExtensions
    {
        public static Source ToSource(this Subject subject, string hint, Comparison comparison)
        {
            _ = subject.MustNotBeNull(message: ToSourceSubjectRequired);
            _ = hint.MustNotBeNullOrWhiteSpace(message: ToSourceHintRequired);
            _ = comparison.MustNotBeNull(message: ToSourceComparisonRequired);

            // The comparison renderer takes its left operand from the containing type's declaration.
            Class operand = Class.Undefined.Named((Declaration)subject.Type);
            var member = comparison.ToSnippet(Configuration.Options, operand);

            return subject.ToSource(hint, member);
        }

        public static Source ToSource(this Subject subject, string hint, Method method)
        {
            _ = subject.MustNotBeNull(message: ToSourceSubjectRequired);
            _ = hint.MustNotBeNullOrWhiteSpace(message: ToSourceHintRequired);
            _ = method.MustNotBeNull(message: ToSourceMethodRequired);

            var member = Declare(subject)
                .WithMethods(method)
                .ToSnippet(Configuration.Options);

            return new Source(member, hint);
        }

        public static Source ToSource(this Subject subject, string hint, Symbol contract)
        {
            _ = subject.MustNotBeNull(message: ToSourceSubjectRequired);
            _ = hint.MustNotBeNullOrWhiteSpace(message: ToSourceHintRequired);
            _ = contract.MustNotBeNull(message: ToSourceContractRequired);

            var member = Declare(subject)
                .Implements(contract)
                .ToSnippet(Configuration.Options);

            return new Source(member, hint);
        }

        public static Source ToSource(this Subject subject, string hint, Snippet member)
        {
            _ = subject.MustNotBeNull(message: ToSourceSubjectRequired);
            _ = hint.MustNotBeNullOrWhiteSpace(message: ToSourceHintRequired);
            _ = member.MustNotBeNull(message: ToSourceMemberRequired);

            return new Source(member.Block(Configuration.Options, $"partial class {subject.Qualification}"), hint);
        }

        private static Class Declare(Subject subject)
        {
            return Class.Undefined
                .Named((Declaration)subject.Qualification)
                .WithExtensibility(Modifiers.Implicit)
                .WithScope(Scopes.Unspecified);
        }
    }
}