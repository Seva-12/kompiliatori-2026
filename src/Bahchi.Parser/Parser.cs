using Bahchi.Ast;

using Bahchi.Lexer;

using SourceLexer = Bahchi.Lexer.Lexer;

namespace Bahchi.Parser;

public class Parser
{
    private readonly SourceLexer _lexer;
    private Token _currentToken;
    private Token _nextToken;

    public Parser(string code)
    {
        _lexer = new SourceLexer(code);
        _currentToken = _lexer.ParseToken();
        _nextToken = _lexer.ParseToken();
    }

    public ProgramNode ParseProgram()
    {
        List<FunctionDeclaration> functions = [];

        while (_currentToken.Type == TokenType.Int || (_currentToken.Type == TokenType.Void
        && _nextToken.Value?.ToString() != "main"))
        {
            functions.Add(ParseFunctionDeclaration());
        }

        MainFunction mainFunction = ParseMainFunction();
        Expect(TokenType.EndOfFile);
        return new ProgramNode(mainFunction, functions);
    }

    private MainFunction ParseMainFunction()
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
        List<Statement> body = ParseInstructionList();
        Expect(TokenType.RightBrace);
        return new MainFunction(body);
    }

    private void Advance()
    {
        _currentToken = _nextToken;
        _nextToken = _lexer.ParseToken();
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

    private Expression ParsePrimaryExpression()
    {
        if (_currentToken.Type == TokenType.Read)
        {
            return ParseReadCall();
        }

        if (_currentToken.Type == TokenType.Identifier
            && _currentToken.Value?.ToString() == "abs" && _nextToken.Type == TokenType.LeftParen)
        {
            return ParseAbsCall();
        }

        if (_currentToken.Type == TokenType.Identifier
            && _currentToken.Value?.ToString() is "min" or "max" && _nextToken.Type == TokenType.LeftParen)
        {
            return ParseMinMaxCall();
        }

        if (_currentToken.Type == TokenType.Identifier && _nextToken.Type == TokenType.LeftParen)
        {
            return ParseFunctionCall();
        }

        if (_currentToken.Type == TokenType.LeftParen)
        {
            Advance();
            Expression inner = ParseExpression();
            Expect(TokenType.RightParen);
            return inner;
        }

        if (_currentToken.Type == TokenType.Identifier)
        {
            string name = _currentToken.Value?.ToString() ?? throw new FormatException("Expected variable name.");
            Advance();
            return new VariableExpression(name);
        }

        if (_currentToken.Type != TokenType.IntLiteral)
        {
            throw new FormatException("Expected integer literal.");
        }

        TokenValue? tokenValue = _currentToken.Value
            ?? throw new FormatException("Expected integer literal.");

        int value = tokenValue.ToInt();
        Advance();
        return new IntLiteral(value);
    }

    private Expression ParseUnaryExpression()
    {
        if (_currentToken.Type == TokenType.Plus)
        {
            Advance();
            return new UnaryExpression(UnaryOperator.Plus, ParseUnaryExpression());
        }

        if (_currentToken.Type == TokenType.Minus)
        {
            Advance();
            return new UnaryExpression(UnaryOperator.Minus, ParseUnaryExpression());
        }

        return ParsePrimaryExpression();
    }

    private Expression ParseTerm()
    {
        Expression left = ParseUnaryExpression();
        while (_currentToken.Type is TokenType.Star or TokenType.Slash or TokenType.Percent)
        {
            BinaryOperator op = _currentToken.Type switch
            {
                TokenType.Star => BinaryOperator.Multiply,
                TokenType.Slash => BinaryOperator.Divide,
                TokenType.Percent => BinaryOperator.Modulo,
                _ => throw new InvalidOperationException(),
            };
            Advance();
            Expression right = ParseUnaryExpression();
            left = new BinaryExpression(left, op, right);
        }

        return left;
    }

    private Expression ParseExpression()
    {
        Expression left = ParseTerm();
        while (_currentToken.Type is TokenType.Plus or TokenType.Minus)
        {
            BinaryOperator op = _currentToken.Type switch
            {
                TokenType.Plus => BinaryOperator.Add,
                TokenType.Minus => BinaryOperator.Subtract,
                _ => throw new InvalidOperationException(),
            };
            Advance();
            Expression right = ParseTerm();
            left = new BinaryExpression(left, op, right);
        }

        return left;
    }

    private Statement ParseVariableDeclaration()
    {
        Expect(TokenType.Int);

        if (_currentToken.Type != TokenType.Identifier)
        {
            throw new FormatException("Expected variable name.");
        }

        string name = _currentToken.Value?.ToString()
            ?? throw new FormatException("Expected variable name.");

        Advance();

        Expect(TokenType.Assign);
        Expression initializer = ParseExpression();
        Expect(TokenType.Semicolon);
        return new VariableDeclaration(name, initializer);
    }

    private Statement ParseAssignment()
    {
        if (_currentToken.Type != TokenType.Identifier)
        {
            throw new FormatException("Expected variable name.");
        }

        string name = _currentToken.Value?.ToString()
            ?? throw new FormatException("Expected variable name.");

        Advance();

        Expect(TokenType.Assign);
        Expression value = ParseExpression();
        Expect(TokenType.Semicolon);
        return new AssignmentStatement(name, value);
    }

    private Statement ParseReturnStatement()
    {
        Expect(TokenType.Return);
        Expression? value = null;

        if (_currentToken.Type != TokenType.Semicolon)
        {
            value = ParseExpression();
        }

        Expect(TokenType.Semicolon);
        return new ReturnStatement(value);
    }

    private Statement ParseInstruction()
    {
        if (_currentToken.Type == TokenType.Return)
        {
            return ParseReturnStatement();
        }

        if (_currentToken.Type == TokenType.Int)
        {
            return ParseVariableDeclaration();
        }

        if (_currentToken.Type == TokenType.Print)
        {
            Expression value = ParsePrintInstruction();
            Expect(TokenType.Semicolon);
            return new PrintStatement(value);
        }

        if (_currentToken.Type == TokenType.Identifier && _nextToken.Type == TokenType.Assign)
        {
            return ParseAssignment();
        }

        Expression expression = ParseExpression();
        Expect(TokenType.Semicolon);
        return new ExpressionStatement(expression);
    }

    private List<Statement> ParseInstructionList()
    {
        List<Statement> statements = [];
        while (_currentToken.Type != TokenType.RightBrace)
        {
            statements.Add(ParseInstruction());
        }

        return statements;
    }

    private Expression ParsePrintInstruction()
    {
        Expect(TokenType.Print);
        Expect(TokenType.LeftParen);
        Expression value = ParseExpression();
        Expect(TokenType.RightParen);
        return value;
    }

    private Expression ParseAbsCall()
    {
        Advance();
        Expect(TokenType.LeftParen);
        Expression argument = ParseExpression();
        Expect(TokenType.RightParen);
        return new AbsExpression(argument);
    }

    private Expression ParseFunctionCall()
    {
        string functionName = _currentToken.Value?.ToString() ?? throw new FormatException("Expected function name.");
        Advance();

        Expect(TokenType.LeftParen);
        List<Expression> arguments = ParseArgumentList();
        Expect(TokenType.RightParen);
        return new FunctionCallExpression(functionName, arguments);
    }

    private Expression ParseMinMaxCall()
    {
        string? functionName = _currentToken.Value?.ToString();
        Advance();
        Expect(TokenType.LeftParen);
        List<Expression> arguments = ParseArgumentList();
        Expect(TokenType.RightParen);

        if (arguments.Count == 0)
        {
            throw new FormatException("Expected at least one argument.");
        }

        return new MinMaxExpression(arguments, functionName == "min");
    }

    private Expression ParseReadCall()
    {
        Expect(TokenType.Read);
        Expect(TokenType.LeftParen);
        Expect(TokenType.RightParen);
        return ReadExpression.Instance;
    }

    private FunctionDeclaration ParseFunctionDeclaration()
    {
        if (_currentToken.Type != TokenType.Int && _currentToken.Type != TokenType.Void)
        {
            throw new FormatException("Expected function return type.");
        }

        bool returnsValue = _currentToken.Type == TokenType.Int;

        Advance();

        if (_currentToken.Type != TokenType.Identifier)
        {
            throw new FormatException("Expected function name.");
        }

        string name = _currentToken.Value?.ToString() ?? throw new FormatException("Expected function name.");
        Advance();

        Expect(TokenType.LeftParen);
        List<string> parameters = ParseParameterList();
        Expect(TokenType.RightParen);
        Expect(TokenType.LeftBrace);
        List<Statement> body = ParseInstructionList();
        Expect(TokenType.RightBrace);
        return new FunctionDeclaration(name, returnsValue, parameters, body);
    }

    private List<string> ParseParameterList()
    {
        List<string> parameters = [];

        if (_currentToken.Type == TokenType.RightParen)
        {
            return parameters;
        }

        while (true)
        {
            Expect(TokenType.Int);

            if (_currentToken.Type != TokenType.Identifier)
            {
                throw new FormatException("Expected parameter name.");
            }

            string name = _currentToken.Value?.ToString() ?? throw new FormatException("Expected parameter name.");

            parameters.Add(name);

            Advance();

            if (_currentToken.Type != TokenType.Comma)
            {
                return parameters;
            }

            Advance();
        }
    }

    private List<Expression> ParseArgumentList()
    {
        List<Expression> arguments = [];

        if (_currentToken.Type == TokenType.RightParen)
        {
            return arguments;
        }

        while (true)
        {
            arguments.Add(ParseExpression());

            if (_currentToken.Type != TokenType.Comma)
            {
                return arguments;
            }

            Advance();
        }
    }
}