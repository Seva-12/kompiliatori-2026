using System.Globalization;

using Bahchi.Lexer;

using SourceLexer = Bahchi.Lexer.Lexer;

namespace Bahchi.Parser;

public class Parser
{
    private readonly SourceLexer _lexer;
    private readonly TextWriter _output;
    private readonly TextReader _input;
    private Token _currentToken;

    public Parser(string code, TextReader input, TextWriter output)
    {
        _lexer = new SourceLexer(code);
        _currentToken = _lexer.ParseToken();
        _output = output;
        _input = input;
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
        ParseInstructionList();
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

    private int ParsePrimaryExpression()
    {
        if (_currentToken.Type == TokenType.Read)
        {
            return ParseReadCall();
        }

        if (_currentToken.Type == TokenType.Identifier && _currentToken.Value?.ToString() == "abs")
        {
            return ParseAbsCall();
        }

        if (_currentToken.Type == TokenType.Identifier && (_currentToken.Value?.ToString() is "min" or "max"))
        {
            return ParseMinMaxCall();
        }

        if (_currentToken.Type == TokenType.LeftParen)
        {
            Advance();
            int number = ParseExpression();
            Expect(TokenType.RightParen);
            return number;
        }

        if (_currentToken.Type != TokenType.IntLiteral)
        {
            throw new FormatException("Expected integer literal.");
        }

        TokenValue? tokenValue = _currentToken.Value;

        if (tokenValue == null)
        {
            throw new FormatException("Expected integer literal.");
        }

        int value = tokenValue.ToInt();

        Advance();

        return value;
    }

    private int ParseUnaryExpression()
    {
        if (_currentToken.Type == TokenType.Plus)
        {
            Advance();
            return ParseUnaryExpression();
        }

        if (_currentToken.Type == TokenType.Minus)
        {
            Advance();
            int number = ParseUnaryExpression();
            return checked(-number);
        }

        return ParsePrimaryExpression();
    }

    private void ParseInstruction()
    {
        if (_currentToken.Type == TokenType.Print)
        {
            int value = ParsePrintInstruction();
            Expect(TokenType.Semicolon);
            _output.WriteLine(value.ToString(CultureInfo.InvariantCulture));
            return;
        }

        ParseExpression();

        Expect(TokenType.Semicolon);
    }

    private void ParseInstructionList()
    {
        while (_currentToken.Type != TokenType.RightBrace)
        {
            ParseInstruction();
        }
    }

    private int ParsePrintInstruction()
    {
        Expect(TokenType.Print);
        Expect(TokenType.LeftParen);
        int value = ParseExpression();
        Expect(TokenType.RightParen);

        return value;
    }

    private int ParseTerm()
    {
        int leftOperand = ParseUnaryExpression();
        while (_currentToken.Type is TokenType.Star or TokenType.Slash or TokenType.Percent)
        {
            TokenType operation = _currentToken.Type;
            Advance();
            int rightOperand = ParseUnaryExpression();
            switch (operation)
            {
                case TokenType.Star:
                    leftOperand = checked(leftOperand * rightOperand);
                    break;
                case TokenType.Slash:
                    leftOperand = checked(leftOperand / rightOperand);
                    break;
                case TokenType.Percent:
                    leftOperand = checked(leftOperand % rightOperand);
                    break;
            }
        }

        return leftOperand;
    }

    private int ParseExpression()
    {
        int leftOperand = ParseTerm();
        while (_currentToken.Type is TokenType.Plus or TokenType.Minus)
        {
            TokenType operation = _currentToken.Type;
            Advance();
            int rightOperand = ParseTerm();
            switch (operation)
            {
                case TokenType.Plus:
                    leftOperand = checked(leftOperand + rightOperand);
                    break;
                case TokenType.Minus:
                    leftOperand = checked(leftOperand - rightOperand);
                    break;
            }
        }

        return leftOperand;
    }

    private int ParseAbsCall()
    {
        Advance();
        Expect(TokenType.LeftParen);
        int arg = ParseExpression();
        Expect(TokenType.RightParen);
        return Math.Abs(arg);
    }

    private int ParseMinMaxCall()
    {
        string? functionName = _currentToken.Value?.ToString();
        Advance();
        Expect(TokenType.LeftParen);
        int a = ParseExpression();
        Expect(TokenType.Comma);
        int b = ParseExpression();
        Expect(TokenType.RightParen);
        if (functionName == "min")
        {
            return Math.Min(a, b);
        }
        else
        {
            return Math.Max(a, b);
        }
    }

    private int ParseReadCall()
    {
        Expect(TokenType.Read);
        Expect(TokenType.LeftParen);
        Expect(TokenType.RightParen);
        string? read = _input.ReadLine();
        if (!int.TryParse(read, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number) || read?.Contains('\0') == true)
        {
            throw new InvalidOperationException("Invalid integer input.");
        }

        return number;
    }
}