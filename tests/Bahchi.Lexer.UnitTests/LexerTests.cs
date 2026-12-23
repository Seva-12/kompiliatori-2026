namespace Bahchi.Lexer.UnitTests;

public class LexerTests
{
    [Fact]
    public void RejectsNonFiniteDoubleLiteral()
    {
        string literal = new string('9', 400) + ".0";

        Assert.Equal(
            new Token(TokenType.Error, literal),
            Assert.Single(Tokenize(literal)));
    }

    [Theory]
    [MemberData(nameof(GetTokenizeIdentifiersAndKeywordsData))]
    [MemberData(nameof(GetTokenizeLiteralsData))]
    [MemberData(nameof(GetSkipWhitespacesAndCommentsData))]
    [MemberData(nameof(GetTokenizePunctuationData))]
    [MemberData(nameof(GetTokenizeErrorsData))]
    public void Can_tokenize_lexemes(string code, List<Token> expected)
    {
        List<Token> actual = Tokenize(code);
        Assert.Equal(expected, actual);
    }

    public static TheoryData<string, List<Token>> GetTokenizeIdentifiersAndKeywordsData()
    {
        return new TheoryData<string, List<Token>>
        {
            {
                "alice Bob C00L D_2 x", [
                    new Token(TokenType.Identifier, "alice"),
                    new Token(TokenType.Identifier, "Bob"),
                    new Token(TokenType.Identifier, "C00L"),
                    new Token(TokenType.Identifier, "D_2"),
                    new Token(TokenType.Identifier, "x")
                ]
            },
            {
                "int one", [
                    new Token(TokenType.Int),
                    new Token(TokenType.Identifier, "one"),
                ]
            },
            {
                "if (n == 0) { return 1; } else { return n * factorial(n - 1); }", [
                    new Token(TokenType.If),
                    new Token(TokenType.LeftParen),
                    new Token(TokenType.Identifier, "n"),
                    new Token(TokenType.Equal),
                    new Token(TokenType.IntLiteral, 0),
                    new Token(TokenType.RightParen),
                    new Token(TokenType.LeftBrace),
                    new Token(TokenType.Return),
                    new Token(TokenType.IntLiteral, 1),
                    new Token(TokenType.Semicolon),
                    new Token(TokenType.RightBrace),
                    new Token(TokenType.Else),
                    new Token(TokenType.LeftBrace),
                    new Token(TokenType.Return),
                    new Token(TokenType.Identifier, "n"),
                    new Token(TokenType.Star),
                    new Token(TokenType.Identifier, "factorial"),
                    new Token(TokenType.LeftParen),
                    new Token(TokenType.Identifier, "n"),
                    new Token(TokenType.Minus),
                    new Token(TokenType.IntLiteral, 1),
                    new Token(TokenType.RightParen),
                    new Token(TokenType.Semicolon),
                    new Token(TokenType.RightBrace),
                ]
            },
            {
                "double", [
                    new Token(TokenType.Double),
                ]
            },
            {
                "bool", [
                    new Token(TokenType.Bool),
                ]
            },
            {
                "void", [
                    new Token(TokenType.Void),
                ]
            },
            {
                "string", [
                    new Token(TokenType.String),
                ]
            },
            {
                "struct", [
                    new Token(TokenType.Struct),
                ]
            },
            {
                "array", [
                    new Token(TokenType.Array),
                ]
            },
            {
                "print", [
                    new Token(TokenType.Print),
                ]
            },
            {
                "read", [
                    new Token(TokenType.Read),
                ]
            },
            {
                "true", [
                    new Token(TokenType.True),
                ]
            },
            {
                "false", [
                    new Token(TokenType.False),
                ]
            },
            {
                "while", [
                    new Token(TokenType.While),
                ]
            },
            {
                "_ _temp1 _9", [
                    new Token(TokenType.Identifier, "_"),
                    new Token(TokenType.Identifier, "_temp1"),
                    new Token(TokenType.Identifier, "_9"),
                ]
            },
            {
                "Int INT Array TRUE", [
                    new Token(TokenType.Identifier, "Int"),
                    new Token(TokenType.Identifier, "INT"),
                    new Token(TokenType.Identifier, "Array"),
                    new Token(TokenType.Identifier, "TRUE"),
                ]
            },
        };
    }

    public static TheoryData<string, List<Token>> GetTokenizeLiteralsData()
    {
        return new TheoryData<string, List<Token>>
        {
            {
                "0 1234 56789 17", [
                    new Token(TokenType.IntLiteral, 0),
                    new Token(TokenType.IntLiteral, 1234),
                    new Token(TokenType.IntLiteral, 56789),
                    new Token(TokenType.IntLiteral, 17),
                ]
            },
            {
                "1.2 3.14 7.432", [
                    new Token(TokenType.DoubleLiteral, 1.2),
                    new Token(TokenType.DoubleLiteral, 3.14),
                    new Token(TokenType.DoubleLiteral, 7.432),
                ]
            },
            {
                """
                "" "0" "Hello, world!"
                """,
                [
                    new Token(TokenType.StringLiteral, ""),
                    new Token(TokenType.StringLiteral, "0"),
                    new Token(TokenType.StringLiteral, "Hello, world!"),
                ]
            },
            {
                // Разбор простых escape-последовательностей
                """
                "\n\t\"\\"
                """,
                [
                    new Token(TokenType.StringLiteral, "\n\t\"\\"),
                ]
            },
            {
                "2147483647", [
                    new Token(TokenType.IntLiteral, int.MaxValue),
                ]
            },
        };
    }

    public static TheoryData<string, List<Token>> GetSkipWhitespacesAndCommentsData()
    {
        return new TheoryData<string, List<Token>>
        {
            {
                // Пропуск пробельных символов.
                "x \t\r\ny", [
                    new Token(TokenType.Identifier, "x"),
                    new Token(TokenType.Identifier, "y"),
                ]
            },
            {
                "x // комментарий\n y", [
                    new Token(TokenType.Identifier, "x"),
                    new Token(TokenType.Identifier, "y"),
                ]
            },
        };
    }

    public static TheoryData<string, List<Token>> GetTokenizePunctuationData()
    {
        return new TheoryData<string, List<Token>>
        {
            {
                "x + y / (10 - z * 2)", [
                    new Token(TokenType.Identifier, "x"),
                    new Token(TokenType.Plus),
                    new Token(TokenType.Identifier, "y"),
                    new Token(TokenType.Slash),
                    new Token(TokenType.LeftParen),
                    new Token(TokenType.IntLiteral, 10),
                    new Token(TokenType.Minus),
                    new Token(TokenType.Identifier, "z"),
                    new Token(TokenType.Star),
                    new Token(TokenType.IntLiteral, 2),
                    new Token(TokenType.RightParen),
                ]
            },
            {
                "a < b || a > c || b == c", [
                    new Token(TokenType.Identifier, "a"),
                    new Token(TokenType.Less),
                    new Token(TokenType.Identifier, "b"),
                    new Token(TokenType.Or),
                    new Token(TokenType.Identifier, "a"),
                    new Token(TokenType.Greater),
                    new Token(TokenType.Identifier, "c"),
                    new Token(TokenType.Or),
                    new Token(TokenType.Identifier, "b"),
                    new Token(TokenType.Equal),
                    new Token(TokenType.Identifier, "c"),
                ]
            },
            {
                "a <= b && b >= c && a != c", [
                    new Token(TokenType.Identifier, "a"),
                    new Token(TokenType.LessEqual),
                    new Token(TokenType.Identifier, "b"),
                    new Token(TokenType.And),
                    new Token(TokenType.Identifier, "b"),
                    new Token(TokenType.GreaterEqual),
                    new Token(TokenType.Identifier, "c"),
                    new Token(TokenType.And),
                    new Token(TokenType.Identifier, "a"),
                    new Token(TokenType.NotEqual),
                    new Token(TokenType.Identifier, "c"),
                ]
            },
            {
                "speed.x = v[0]", [
                    new Token(TokenType.Identifier, "speed"),
                    new Token(TokenType.Dot),
                    new Token(TokenType.Identifier, "x"),
                    new Token(TokenType.Assign),
                    new Token(TokenType.Identifier, "v"),
                    new Token(TokenType.LeftBracket),
                    new Token(TokenType.IntLiteral, 0),
                    new Token(TokenType.RightBracket),
                ]
            },
            {
                "(foo(x);0)", [
                    new Token(TokenType.LeftParen),
                    new Token(TokenType.Identifier, "foo"),
                    new Token(TokenType.LeftParen),
                    new Token(TokenType.Identifier, "x"),
                    new Token(TokenType.RightParen),
                    new Token(TokenType.Semicolon),
                    new Token(TokenType.IntLiteral, 0),
                    new Token(TokenType.RightParen),
                ]
            },
            {
                "a % b == 0 && !flag", [
                    new Token(TokenType.Identifier, "a"),
                    new Token(TokenType.Percent),
                    new Token(TokenType.Identifier, "b"),
                    new Token(TokenType.Equal),
                    new Token(TokenType.IntLiteral, 0),
                    new Token(TokenType.And),
                    new Token(TokenType.Not),
                    new Token(TokenType.Identifier, "flag"),
                ]
            },
            {
                ",", [
                    new Token(TokenType.Comma),
                ]
            },
        };
    }

    public static TheoryData<string, List<Token>> GetTokenizeErrorsData()
    {
        return new TheoryData<string, List<Token>>
        {
            {
                "012",
                [
                    new Token(TokenType.Error, "012"),
                ]
            },
            {
                "& | @", [
                    new Token(TokenType.Error, "&"),
                    new Token(TokenType.Error, "|"),
                    new Token(TokenType.Error, "@"),
                ]
            },
            {
                "\"abc", [
                    new Token(TokenType.Error, "abc"),
                ]
            },
            {
                "\"\\q\"", [
                    new Token(TokenType.Error, "\\q"),
                ]
            },
            {
                "\"abc\n\"", [
                    new Token(TokenType.Error, "abc"),
                    new Token(TokenType.Error, ""),
                ]
            },
            {
                "2147483648", [
                    new Token(TokenType.Error, "2147483648"),
                ]
            },
            {
                "x\vy", [
                    new Token(TokenType.Identifier, "x"),
                    new Token(TokenType.Error, "\v"),
                    new Token(TokenType.Identifier, "y"),
                ]
            },
            {
                "x\fy", [
                    new Token(TokenType.Identifier, "x"),
                    new Token(TokenType.Error, "\f"),
                    new Token(TokenType.Identifier, "y"),
                ]
            },
            {
                "x\u00A0y", [
                    new Token(TokenType.Identifier, "x"),
                    new Token(TokenType.Error, "\u00A0"),
                    new Token(TokenType.Identifier, "y"),
                ]
            },
        };
    }

    [Fact]
    public void TokenAndTokenValue_Methods_ReturnExpectedResults()
    {
        TokenValue strVal = new("213");
        TokenValue intVal = new(42);
        TokenValue doubleVal = new(3.5);
        TokenValue boolVal = new(true);

        Assert.Equal(213, strVal.ToInt());
        Assert.Equal(42, intVal.ToInt());
        Assert.Equal(3.5, doubleVal.ToDouble());
        Assert.True(boolVal.ToBool());
        Assert.Equal("42", intVal.ToString());
        Assert.Equal("true", boolVal.ToString());
        Assert.Equal("213", strVal.ToString());
        Assert.Equal("3.5", doubleVal.ToString());
        Token tokenWithVal = new(TokenType.IntLiteral, 42);
        Assert.Equal("IntLiteral (42)", tokenWithVal.ToString());
        Token tokenWithoutVal = new(TokenType.Plus);
        Assert.Equal("Plus", tokenWithoutVal.ToString());

        Assert.Throws<NotImplementedException>(() => boolVal.ToInt());
        Assert.Throws<NotImplementedException>(() => intVal.ToBool());
    }

    private static List<Token> Tokenize(string code)
    {
        List<Token> results = [];
        Lexer lexer = new(code);
        for (Token t = lexer.ParseToken(); t.Type != TokenType.EndOfFile; t = lexer.ParseToken())
        {
            results.Add(t);
        }

        return results;
    }
}