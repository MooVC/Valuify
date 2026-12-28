namespace Valuify
{
    using Light.GuardClauses;
    using MooVC.Syntax;

    using static Valuify.Source_Resources;

    /// <summary>
    /// Represents a unit of source code to be added to the output.
    /// </summary>
    internal sealed class Source
    {
        /// <summary>
        /// Constructs an instance of representing a unit of source code to be added to the output.
        /// </summary>
        /// <param name="code">
        /// The contents of the source file.
        /// </param>
        /// <param name="hint">
        /// The hint name to be used for the source file.
        /// </param>
        public Source(Snippet code, string hint)
        {
            Code = code.MustNotBeNull(message: ConstructorCodeRequired);
            Hint = hint.MustNotBeNullOrWhiteSpace(message: ConstructorHintRequired);
        }

        /// <summary>
        /// Gets the contents of the source file.
        /// </summary>
        /// <value>
        /// The contents of the source file.
        /// </value>
        public Snippet Code { get; }

        /// <summary>
        /// Gets the hint name to be used for the source file.
        /// </summary>
        /// <value>
        /// The hint name to be used for the source file.
        /// </value>
        public string Hint { get; }
    }
}