namespace Valuify
{
    using System;
    using Light.GuardClauses.Exceptions;

    /// <summary>
    /// Keeps the parameter name in exceptions when a guard checks an escaped identifier or a member of an argument.
    /// </summary>
    internal static class GuardExceptions
    {
        internal static ArgumentException Invalid(string parameterName, string message)
        {
            return new ArgumentException(message, parameterName);
        }

        internal static ArgumentNullException Missing(string parameterName, string message)
        {
            return new ArgumentNullException(parameterName, message);
        }

        internal static EnumValueNotDefinedException Undefined(string parameterName, string message)
        {
            return new EnumValueNotDefinedException(parameterName, message);
        }
    }
}