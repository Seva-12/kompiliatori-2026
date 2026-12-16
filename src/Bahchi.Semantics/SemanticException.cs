namespace Bahchi.Semantics;

public sealed class SemanticException : InvalidOperationException
{
    public SemanticException()
    {
    }

    public SemanticException(string message)
        : base(message)
    {
    }

    public SemanticException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}