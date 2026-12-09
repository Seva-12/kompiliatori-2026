using Bahchi.Lexer;

using SourceLexer = Bahchi.Lexer.Lexer;

namespace Bahchi.Parser;

public class Parser
{
    private readonly SourceLexer _lexer;
    private Token _currentToken;

    public Parser(string code)
    {
        _lexer = new SourceLexer(code);
        _currentToken = _lexer.ParseToken();
    }

    public void ParseProgram()
    {
        ParseMainFunction();
        Expect(TokenType.EndOfFile);
    }

    private void ParseMainFunction()
    {
        Expect(TokenType.Void);

        if (_currentToken.Type != TokenType.Identifier
            || _currentToken.Value?.ToString() != "main")
        {
            throw new FormatException("Expected main function.");
        }

        Advance();

        Expect(TokenType.LeftParen);
        Expect(TokenType.RightParen);
        Expect(TokenType.LeftBrace);
        Expect(TokenType.RightBrace);
    }

    private void Advance()
    {
        _currentToken = _lexer.ParseToken();
    }

    private void Expect(TokenType expected)
    {
        if (_currentToken.Type != expected)
        {
            throw new FormatException(
                $"Expected {expected}, got {_currentToken.Type}.");
        }

        Advance();
    }
}