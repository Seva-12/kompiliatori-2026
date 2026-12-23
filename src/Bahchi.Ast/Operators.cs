namespace Bahchi.Ast;

public enum BinaryOperator
{
    /// <summary>
    /// Сложение.
    /// </summary>
    Add,

    /// <summary>
    /// Вычитание.
    /// </summary>
    Subtract,

    /// <summary>
    /// Умножение.
    /// </summary>
    Multiply,

    /// <summary>
    /// Деление.
    /// </summary>
    Divide,

    /// <summary>
    /// Вычисление остатка от деления.
    /// </summary>
    Modulo,

    /// <summary>
    /// Проверка равенства.
    /// </summary>
    Equal,

    /// <summary>
    /// Проверка неравенства.
    /// </summary>
    NotEqual,

    /// <summary>
    /// Меньше.
    /// </summary>
    Less,

    /// <summary>
    /// Меньше или равно.
    /// </summary>
    LessEqual,

    /// <summary>
    /// Больше.
    /// </summary>
    Greater,

    /// <summary>
    /// Больше или равно.
    /// </summary>
    GreaterEqual,

    /// <summary>
    /// Логическое И.
    /// </summary>
    And,

    /// <summary>
    /// Логическое ИЛИ.
    /// </summary>
    Or,
}

public enum UnaryOperator
{
    /// <summary>
    /// Унарный плюс.
    /// </summary>
    Plus,

    /// <summary>
    /// Унарный минус.
    /// </summary>
    Minus,

    /// <summary>
    /// Логическое отрицание.
    /// </summary>
    Not,
}