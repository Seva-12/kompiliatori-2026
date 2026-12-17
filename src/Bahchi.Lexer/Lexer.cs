using System.Globalization;
using System.Text;

namespace Bahchi.Lexer;

public class Lexer
{
    private static readonly Dictionary<string, TokenType> Keywords = new()
    {
        {
            "array", TokenType.Array
        },
        {
            "else", TokenType.Else
        },
        {
            "if", TokenType.If
        },
        {
            "while", TokenType.While
        },
        {
            "int", TokenType.Int
        },
        {
            "double", TokenType.Double
        },
        {
            "bool", TokenType.Bool
        },
        {
            "void", TokenType.Void
        },
        {
            "string", TokenType.String
        },
        {
            "struct", TokenType.Struct
        },
        {
            "print", TokenType.Print
        },
        {
            "read", TokenType.Read
        },
        {
            "return", TokenType.Return
        },
        {
            "true", TokenType.True
        },
        {
            "false", TokenType.False
        },
        {
            "for", TokenType.For
        },
        {
            "break", TokenType.Break
        },
    };

    private static readonly Dictionary<char, char> SimpleEscapes = new()
    {
        {
            'n', '\n'
        },
        {
            't', '\t'
        },
        {
            '"', '"'
        },
        {
            '\\', '\\'
        },
    };

    private readonly TextScanner _scanner;

    public Lexer(string code)
    {
        _scanner = new TextScanner(code);
    }

    public Token ParseToken()
    {
        SkipWhiteSpacesAndComments();

        if (_scanner.IsEnd())
        {
            return new Token(TokenType.EndOfFile);
        }

        char c = _scanner.Peek();
        if (char.IsAsciiLetter(c) || c == '_')
        {
            return ParseIdentifierOrKeyword();
        }

        if (char.IsAsciiDigit(c))
        {
            return ParseNumber();
        }

        if (c == '"')
        {
            return ParseStringLiteral();
        }

        switch (c)
        {
            case '+':
                _scanner.Advance();
                return new Token(TokenType.Plus);

            case '-':
                _scanner.Advance();
                return new Token(TokenType.Minus);

            case '*':
                _scanner.Advance();
                return new Token(TokenType.Star);

            case '/':
                _scanner.Advance();
                return new Token(TokenType.Slash);

            case '%':
                _scanner.Advance();
                return new Token(TokenType.Percent);

            case '=':
                _scanner.Advance();
                if (_scanner.Peek() == '=')
                {
                    _scanner.Advance();
                    return new Token(TokenType.Equal);
                }
                else
                {
                    return new Token(TokenType.Assign);
                }

            case '<':
                _scanner.Advance();
                if (_scanner.Peek() == '=')
                {
                    _scanner.Advance();
                    return new Token(TokenType.LessEqual);
                }

                return new Token(TokenType.Less);

            case '>':
                _scanner.Advance();
                if (_scanner.Peek() == '=')
                {
                    _scanner.Advance();
                    return new Token(TokenType.GreaterEqual);
                }

                return new Token(TokenType.Greater);

            case '&':
                _scanner.Advance();
                if (_scanner.Peek() == '&')
                {
                    _scanner.Advance();
                    return new Token(TokenType.And);
                }

                return new Token(TokenType.Error, "&");

            case '|':
                _scanner.Advance();
                if (_scanner.Peek() == '|')
                {
                    _scanner.Advance();
                    return new Token(TokenType.Or);
                }
                else
                {
                    return new Token(TokenType.Error, "|");
                }

            case '!':
                _scanner.Advance();
                if (_scanner.Peek() == '=')
                {
                    _scanner.Advance();
                    return new Token(TokenType.NotEqual);
                }

                return new Token(TokenType.Not);

            case '.':
                _scanner.Advance();
                return new Token(TokenType.Dot);

            case ',':
                _scanner.Advance();
                return new Token(TokenType.Comma);

            case ';':
                _scanner.Advance();
                return new Token(TokenType.Semicolon);

            case '(':
                _scanner.Advance();
                return new Token(TokenType.LeftParen);

            case ')':
                _scanner.Advance();
                return new Token(TokenType.RightParen);

            case '[':
                _scanner.Advance();
                return new Token(TokenType.LeftBracket);

            case ']':
                _scanner.Advance();
                return new Token(TokenType.RightBracket);

            case '{':
                _scanner.Advance();
                return new Token(TokenType.LeftBrace);

            case '}':
                _scanner.Advance();
                return new Token(TokenType.RightBrace);
        }

        _scanner.Advance();
        return new Token(TokenType.Error, c.ToString());
    }

    private void SkipWhiteSpacesAndComments()
    {
        do
        {
            SkipWhiteSpaces();
        }
        while (SkipSingleLineComment());
    }

    private void SkipWhiteSpaces()
    {
        while (_scanner.Peek() is ' ' or '\t' or '\r' or '\n')
        {
            _scanner.Advance();
        }
    }

    private bool SkipSingleLineComment()
    {
        if (_scanner.Peek() == '/' && _scanner.Peek(1) == '/')
        {
            _scanner.Advance(); // Пропускаем '/'.
            _scanner.Advance(); // Пропускаем '/'.

            while (!_scanner.IsEnd() && _scanner.Peek() != '\n')
            {
                _scanner.Advance();
            }

            return true;
        }

        return false;
    }

    private Token ParseIdentifierOrKeyword()
    {
        string value = _scanner.Peek().ToString();
        _scanner.Advance();

        for (char c = _scanner.Peek(); char.IsAsciiLetter(c) || c == '_' || char.IsAsciiDigit(c); c = _scanner.Peek())
        {
            value += c;
            _scanner.Advance();
        }

        // Проверяем на совпадение с ключевым словом (с учётом регистра).
        if (Keywords.TryGetValue(value, out TokenType type))
        {
            return new Token(type);
        }

        // Возвращаем токен идентификатора.
        return new Token(TokenType.Identifier, value);
    }

    private Token ParseNumber()
    {
        // NOTE: Сохраняем цифры в буфер, чтобы не терять данные при возврате лексемы Error.
        StringBuilder sb = new();
        for (char ch = _scanner.Peek(); char.IsAsciiDigit(ch); ch = _scanner.Peek())
        {
            sb.Append(ch);
            _scanner.Advance();
        }

        string digits = sb.ToString();
        if (digits.Length > 1 && digits[0] == '0')
            {
                return new Token(TokenType.Error, digits);
            }

        if (_scanner.Peek() == '.' && char.IsAsciiDigit(_scanner.Peek(1)))
        {
            sb.Append('.');
            _scanner.Advance();

            for (char ch = _scanner.Peek(); char.IsAsciiDigit(ch); ch = _scanner.Peek())
            {
                sb.Append(ch);
                _scanner.Advance();
            }

            string doubleText = sb.ToString();

            if (double.TryParse(doubleText, CultureInfo.InvariantCulture, out double doubleValue))
            {
                return new Token(TokenType.DoubleLiteral, doubleValue);
            }

            return new Token(TokenType.Error, doubleText);
        }

        if (int.TryParse(digits, CultureInfo.InvariantCulture, out int value))
        {
            return new Token(TokenType.IntLiteral, value);
        }

        return new Token(TokenType.Error, digits);
    }

    private Token ParseStringLiteral()
    {
        StringBuilder valueBuilder = new();
        bool hasError = false;

        // Пропускаем открывающую кавычку.
        _scanner.Advance();

        for (char c = _scanner.Peek(); c != '"'; c = _scanner.Peek())
        {
            if (_scanner.IsEnd())
            {
                return new Token(TokenType.Error, valueBuilder.ToString());
            }

            if (c == '\n' || c == '\r')
            {
                return new Token(TokenType.Error, valueBuilder.ToString());
            }

            if (c == '\\')
            {
                if (!DecodeEscapeSequence(valueBuilder))
                {
                    hasError = true;
                    valueBuilder.Append('\\');
                }
            }
            else
            {
                valueBuilder.Append(c);
                _scanner.Advance();
            }
        }

        // Пропускаем закрывающую кавычку.
        _scanner.Advance();

        if (hasError)
        {
            return new Token(TokenType.Error, valueBuilder.ToString());
        }

        return new Token(TokenType.StringLiteral, valueBuilder.ToString());
    }

    private bool DecodeEscapeSequence(StringBuilder valueBuilder)
    {
        // Предполагаем, что первый символ — обратный слеш "\".
        _scanner.Advance();

        char ch1 = _scanner.Peek();

        // Разбор простой escape-последовательности: "\n", "\"" и так далее.
        if (SimpleEscapes.TryGetValue(ch1, out char unescaped1))
        {
            _scanner.Advance();
            valueBuilder.Append(unescaped1);
            return true;
        }

        return false;
    }
}