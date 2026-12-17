namespace Bahchi.Lexer;

public enum TokenType
{
    /// <summary>
    /// Ключевое слово int.
    /// </summary>
    Int,

    /// <summary>
    /// Ключевое слово double.
    /// </summary>
    Double,

    /// <summary>
    /// Ключевое слово bool.
    /// </summary>
    Bool,

    /// <summary>
    /// Ключевое слово void.
    /// </summary>
    Void,

    /// <summary>
    /// Ключевое слово string.
    /// </summary>
    String,

    /// <summary>
    /// Ключевое слово struct.
    /// </summary>
    Struct,

    /// <summary>
    /// Ключевое слово array.
    /// </summary>
    Array,

    /// <summary>
    /// Ключевое слово print.
    /// </summary>
    Print,

    /// <summary>
    /// Ключевое слово read.
    /// </summary>
    Read,

    /// <summary>
    /// Ключевое слово if.
    /// </summary>
    If,

    /// <summary>
    /// Ключевое слово else.
    /// </summary>
    Else,

    /// <summary>
    /// Ключевое слово while.
    /// </summary>
    While,

    /// <summary>
    /// Ключевое слово return.
    /// </summary>
    Return,

    /// <summary>
    /// Ключевое слово true.
    /// </summary>
    True,

    /// <summary>
    /// Ключевое слово false.
    /// </summary>
    False,

    /// <summary>
    /// Признак конца файла.
    /// </summary>
    EndOfFile,

    /// <summary>
    /// Некорректная лексема (ошибка лексического анализа).
    /// </summary>
    Error,

    /// <summary>
    /// Идентификатор (имя переменной, функции, структуры).
    /// </summary>
    Identifier,

    /// <summary>
    /// Литерал целого числа (int).
    /// </summary>
    IntLiteral,

    /// <summary>
    /// Литерал вещественного числа (double).
    /// </summary>
    DoubleLiteral,

    /// <summary>
    /// Строковый литерал (string).
    /// </summary>
    StringLiteral,

    /// <summary>
    /// Оператор сложения (+).
    /// </summary>
    Plus,

    /// <summary>
    /// Оператор вычитания (-).
    /// </summary>
    Minus,

    /// <summary>
    /// Оператор умножения (*).
    /// </summary>
    Star,

    /// <summary>
    /// Оператор деления (/).
    /// </summary>
    Slash,

    /// <summary>
    /// Оператор остатка от деления (%).
    /// </summary>
    Percent,

    /// <summary>
    /// Оператор присваивания (=).
    /// </summary>
    Assign,

    /// <summary>
    /// Оператор сравнения «равно» (==).
    /// </summary>
    Equal,

    /// <summary>
    /// Оператор сравнения «не равно» (!=).
    /// </summary>
    NotEqual,

    /// <summary>
    /// Оператор сравнения «меньше» (<).
    /// </summary>
    Less,

    /// <summary>
    /// Оператор сравнения «меньше или равно» (<=).
    /// </summary>
    LessEqual,

    /// <summary>
    /// Оператор сравнения «больше» (>).
    /// </summary>
    Greater,

    /// <summary>
    /// Оператор сравнения «больше или равно» (>=).
    /// </summary>
    GreaterEqual,

    /// <summary>
    /// Логическое И (&&).
    /// </summary>
    And,

    /// <summary>
    /// Логическое ИЛИ (||).
    /// </summary>
    Or,

    /// <summary>
    /// Логическое НЕ (!).
    /// </summary>
    Not,

    /// <summary>
    /// Оператор доступа к полю (.).
    /// </summary>
    Dot,

    /// <summary>
    /// Открывающая круглая скобка (().
    /// </summary>
    LeftParen,

    /// <summary>
    /// Закрывающая круглая скобка ()).
    /// </summary>
    RightParen,

    /// <summary>
    /// Открывающая фигурная скобка ({).
    /// </summary>
    LeftBrace,

    /// <summary>
    /// Закрывающая фигурная скобка (}).
    /// </summary>
    RightBrace,

    /// <summary>
    /// Открывающая квадратная скобка ([).
    /// </summary>
    LeftBracket,

    /// <summary>
    /// Закрывающая квадратная скобка (]).
    /// </summary>
    RightBracket,

    /// <summary>
    /// Разделитель-запятая (,).
    /// </summary>
    Comma,

    /// <summary>
    /// Разделитель-точка с запятой (;).
    /// </summary>
    Semicolon,

        /// <summary>
    /// Ключевое слово for.
    /// </summary>
    For,

    /// <summary>
    /// Ключевое слово break.
    /// </summary>
    Break,
}