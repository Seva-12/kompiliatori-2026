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

        while (_currentToken.Type is TokenType.Int or TokenType.Double or TokenType.Bool
        || (_currentToken.Type == TokenType.Void
        && _nextToken.Value?.ToString() != LanguageFunctions.Main))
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
            || _currentToken.Value?.ToString() != LanguageFunctions.Main)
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

    private Expression ParseExpression()
    {
        Expression left = ParseAnd();
        while (_currentToken.Type == TokenType.Or)
        {
            Advance();
            Expression right = ParseAnd();
            left = new BinaryExpression(left, BinaryOperator.Or, right);
        }

        return left;
    }

    private Expression ParseAnd()
    {
        Expression left = ParseEquality();
        while (_currentToken.Type == TokenType.And)
        {
            Advance();
            Expression right = ParseEquality();
            left = new BinaryExpression(left, BinaryOperator.And, right);
        }

        return left;
    }

    private Expression ParseEquality()
    {
        Expression left = ParseComparison();
        while (_currentToken.Type is TokenType.Equal or TokenType.NotEqual)
        {
            BinaryOperator op = _currentToken.Type == TokenType.Equal
                ? BinaryOperator.Equal
                : BinaryOperator.NotEqual;
            Advance();
            Expression right = ParseComparison();
            left = new BinaryExpression(left, op, right);
        }

        return left;
    }

    private Expression ParseComparison()
    {
        Expression left = ParseAdditive();
        while (_currentToken.Type is TokenType.Less or TokenType.LessEqual
            or TokenType.Greater or TokenType.GreaterEqual)
        {
            BinaryOperator op = _currentToken.Type switch
            {
                TokenType.Less => BinaryOperator.Less,
                TokenType.LessEqual => BinaryOperator.LessEqual,
                TokenType.Greater => BinaryOperator.Greater,
                TokenType.GreaterEqual => BinaryOperator.GreaterEqual,
                _ => throw new InvalidOperationException(),
            };
            Advance();
            Expression right = ParseAdditive();
            left = new BinaryExpression(left, op, right);
        }

        return left;
    }

    private Expression ParseAdditive()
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

        if (_currentToken.Type == TokenType.Not)
        {
            Advance();
            return new UnaryExpression(UnaryOperator.Not, ParseUnaryExpression());
        }

        return ParsePrimaryExpression();
    }

    private Expression ParsePrimaryExpression()
    {
        if (_currentToken.Type == TokenType.Read)
        {
            return ParseReadCall();
        }

        if (_currentToken.Type == TokenType.Identifier && _nextToken.Type == TokenType.LeftParen)
        {
            string? name = _currentToken.Value?.ToString();
            if (name == LanguageFunctions.Abs)
            {
                return ParseAbsCall();
            }

            if (LanguageFunctions.IsMinMax(name))
            {
                return ParseMinMaxCall();
            }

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

        if (_currentToken.Type == TokenType.True)
        {
            Advance();
            return new BooleanLiteral(true);
        }

        if (_currentToken.Type == TokenType.False)
        {
            Advance();
            return new BooleanLiteral(false);
        }

        if (_currentToken.Type == TokenType.DoubleLiteral)
        {
            TokenValue doubleTokenValue = _currentToken.Value
                ?? throw new FormatException("Expected double literal.");

            double doubleValue = doubleTokenValue.ToDouble();
            Advance();
            return new DoubleLiteral(doubleValue);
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

    private Statement ParseVariableDeclaration()
    {
        BahchiType type = ParseType();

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
        return new VariableDeclaration(name, type, initializer);
    }

    private BahchiType ParseType()
    {
        if (_currentToken.Type == TokenType.Int)
        {
            Advance();
            return BahchiType.Int;
        }

        if (_currentToken.Type == TokenType.Bool)
        {
            Advance();
            return BahchiType.Bool;
        }

        if (_currentToken.Type == TokenType.Double)
        {
            Advance();
            return BahchiType.Double;
        }

        throw new FormatException("Expected type.");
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

    private Statement ParseIfStatement()
    {
        Expect(TokenType.If);
        Expect(TokenType.LeftParen);
        Expression condition = ParseExpression();
        Expect(TokenType.RightParen);
        Statement thenBranch = ParseStatement();
        Statement? elseBranch = null;

        if (_currentToken.Type == TokenType.Else)
        {
            Advance();
            elseBranch = ParseStatement();
        }

        return new IfStatement(condition, thenBranch, elseBranch);
    }

    private Statement ParseWhileStatement()
    {
        Expect(TokenType.While);
        Expect(TokenType.LeftParen);
        Expression condition = ParseExpression();
        Expect(TokenType.RightParen);
        Statement body = ParseStatement();
        return new WhileStatement(condition, body);
    }

    private Statement ParseForStatement()
    {
        Expect(TokenType.For);
        Expect(TokenType.LeftParen);

        Statement? initializer = null;
        if (_currentToken.Type != TokenType.Semicolon)
        {
            initializer = ParseForClause();
        }

        Expect(TokenType.Semicolon);

        Expression? condition = null;
        if (_currentToken.Type != TokenType.Semicolon)
        {
            condition = ParseExpression();
        }

        Expect(TokenType.Semicolon);

        Statement? update = null;
        if (_currentToken.Type != TokenType.RightParen)
        {
            if (_currentToken.Type is TokenType.Int or TokenType.Bool or TokenType.Double)
            {
                throw new FormatException("Variable declaration is not allowed in the for update clause.");
            }

            update = ParseForClause();
        }

        Expect(TokenType.RightParen);

        Statement body = ParseStatement();
        return new ForStatement(initializer, condition, update, body);
    }

    private Statement ParseForClause()
    {
        if (_currentToken.Type is TokenType.Int or TokenType.Bool or TokenType.Double)
        {
            BahchiType type = ParseType();

            if (_currentToken.Type != TokenType.Identifier)
            {
                throw new FormatException("Expected variable name.");
            }

            string name = _currentToken.Value?.ToString()
                ?? throw new FormatException("Expected variable name.");
            Advance();
            Expect(TokenType.Assign);
            Expression initializer = ParseExpression();
            return new VariableDeclaration(name, type, initializer);
        }

        if (_currentToken.Type == TokenType.Identifier && _nextToken.Type == TokenType.Assign)
        {
            string name = _currentToken.Value?.ToString()
                ?? throw new FormatException("Expected variable name.");
            Advance();
            Expect(TokenType.Assign);
            Expression value = ParseExpression();
            return new AssignmentStatement(name, value);
        }

        Expression expression = ParseExpression();
        return new ExpressionStatement(expression);
    }

    private Statement ParseBreakStatement()
    {
        Expect(TokenType.Break);
        Expect(TokenType.Semicolon);
        return new BreakStatement();
    }

    private Statement ParseStatement()
    {
        if (_currentToken.Type is TokenType.Int or TokenType.Bool or TokenType.Double)
        {
            throw new FormatException("Variable declaration requires a block.");
        }

        return ParseInstruction();
    }

    private BlockStatement ParseBlockStatement()
    {
        Expect(TokenType.LeftBrace);
        List<Statement> statements = ParseInstructionList();
        Expect(TokenType.RightBrace);
        return new BlockStatement(statements);
    }

    private Statement ParseInstruction()
    {
        if (_currentToken.Type == TokenType.Return)
        {
            return ParseReturnStatement();
        }

        if (_currentToken.Type is TokenType.Int or TokenType.Bool or TokenType.Double)
        {
            return ParseVariableDeclaration();
        }

        if (_currentToken.Type == TokenType.Print)
        {
            Expression value = ParsePrintInstruction();
            Expect(TokenType.Semicolon);
            return new PrintStatement(value);
        }

        if (_currentToken.Type == TokenType.If)
        {
            return ParseIfStatement();
        }

        if (_currentToken.Type == TokenType.While)
        {
            return ParseWhileStatement();
        }

        if (_currentToken.Type == TokenType.For)
        {
            return ParseForStatement();
        }

        if (_currentToken.Type == TokenType.Break)
        {
            return ParseBreakStatement();
        }

        if (_currentToken.Type == TokenType.Identifier && _nextToken.Type == TokenType.Assign)
        {
            return ParseAssignment();
        }

        if (_currentToken.Type == TokenType.LeftBrace)
        {
            return ParseBlockStatement();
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
        string functionName = _currentToken.Value?.ToString()
            ?? throw new FormatException("Expected function name.");
        Advance();

        Expect(TokenType.LeftParen);
        List<Expression> arguments = ParseArgumentList();
        Expect(TokenType.RightParen);

        if (functionName == LanguageFunctions.ReadDouble)
        {
            if (arguments.Count != 0)
            {
                throw new FormatException("readDouble expects no arguments.");
            }

            return ReadExpression.DoubleInstance;
        }

        if (functionName is LanguageFunctions.ToInt or LanguageFunctions.ToDouble)
        {
            if (arguments.Count != 1)
            {
                throw new FormatException($"{functionName} expects one argument.");
            }

            BahchiType targetType = functionName == LanguageFunctions.ToDouble
                ? BahchiType.Double
                : BahchiType.Int;

            return new NumericConversionExpression(arguments[0], targetType);
        }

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

        return new MinMaxExpression(arguments, functionName == LanguageFunctions.Min);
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
        BahchiType returnType;

        if (_currentToken.Type == TokenType.Void)
        {
            returnType = BahchiType.Void;
            Advance();
        }
        else
        {
            returnType = ParseType();
        }

        if (_currentToken.Type != TokenType.Identifier)
        {
            throw new FormatException("Expected function name.");
        }

        string name = _currentToken.Value?.ToString()
            ?? throw new FormatException("Expected function name.");
        Advance();

        Expect(TokenType.LeftParen);
        List<FunctionParameter> parameters = ParseParameterList();
        Expect(TokenType.RightParen);
        Expect(TokenType.LeftBrace);
        List<Statement> body = ParseInstructionList();
        Expect(TokenType.RightBrace);

        return new FunctionDeclaration(name, returnType, parameters, body);
    }

    private List<FunctionParameter> ParseParameterList()
    {
        List<FunctionParameter> parameters = [];

        if (_currentToken.Type == TokenType.RightParen)
        {
            return parameters;
        }

        while (true)
        {
            BahchiType type = ParseType();

            if (_currentToken.Type != TokenType.Identifier)
            {
                throw new FormatException("Expected parameter name.");
            }

            string name = _currentToken.Value?.ToString()
                ?? throw new FormatException("Expected parameter name.");

            parameters.Add(new FunctionParameter(name, type));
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