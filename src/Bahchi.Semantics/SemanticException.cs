namespace Bahchi.Semantics;

// Семантические ошибки создаются только с сообщением о нарушенном правиле.
#pragma warning disable RCS1194
public sealed class SemanticException : InvalidOperationException
{
    public SemanticException(string message)
        : base(message)
    {
    }
}
#pragma warning restore RCS1194