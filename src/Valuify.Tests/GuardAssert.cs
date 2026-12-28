namespace Valuify;

internal static class GuardAssert
{
    internal static void Throws<TException>(Action action, string parameter, string message)
        where TException : ArgumentException
    {
        Throws(action, typeof(TException), parameter, message);
    }

    internal static void Throws(Action action, Type expected, string parameter, string message)
    {
        ArgumentException exception = Should.Throw<ArgumentException>(action);
        exception
            .GetType()
            .ShouldBe(expected);
        exception.ParamName.ShouldBe(parameter);
        message.ShouldNotBeNullOrWhiteSpace();
        exception.Message.ShouldStartWith(message);
    }
}