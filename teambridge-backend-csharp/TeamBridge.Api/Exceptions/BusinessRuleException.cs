namespace TeamBridge.Api.Exceptions;

public class BusinessRuleException(string message, string? code = null)
    : Exception(message)
{
    public string? Code { get; } = code;
}
