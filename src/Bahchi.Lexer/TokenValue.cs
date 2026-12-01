using System.Globalization;

namespace Bahchi.Lexer;

/// <summary>
/// Представляет значение токена — идентификатора или литерала.
/// </summary>
public class TokenValue
{
    private readonly object _value;

    public TokenValue(string value)
    {
        _value = value;
    }

    public TokenValue(int value)
    {
        _value = value;
    }

    public TokenValue(double value)
    {
        _value = value;
    }

    public TokenValue(bool value)
    {
        _value = value;
    }

    /// <summary>
    /// Возвращает значение токена в виде строки.
    /// </summary>
    /// <remarks>
    ///  Имя метода перекрывает стандартный метод ToString(), поэтому добавлен `override`.
    /// </remarks>
    public override string ToString()
    {
        return _value switch
        {
            string s => s,
            double d => d.ToString(CultureInfo.InvariantCulture),
            bool b => b ? "true" : "false",
            int d => d.ToString(CultureInfo.InvariantCulture),
            _ => throw new NotImplementedException(),
        };
    }

    /// <summary>
    /// Возвращает значение токена в виде целого числа.
    /// </summary>
    public int ToInt()
    {
        return _value switch
        {
            string s => int.Parse(s, CultureInfo.InvariantCulture),
            int i => i,
            _ => throw new NotImplementedException(),
        };
    }

    /// <summary>
    /// Возвращает значение токена в виде дробного числа.
    /// </summary>
    public double ToDouble()
    {
        return _value switch
        {
            string s => double.Parse(s, CultureInfo.InvariantCulture),
            double d => d,
            _ => throw new NotImplementedException(),
        };
    }

    /// <summary>
    /// Возвращает значение true или false.
    /// </summary>
    public bool ToBool()
    {
        return _value switch
        {
            bool b => b,
            _ => throw new NotImplementedException(),
        };
    }

    /// <summary>
    /// Сравнивает значения токенов по внутреннему объекту.
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (obj is TokenValue other)
        {
            return Equals(_value, other._value);
        }

        return false;
    }

    /// <summary>
    /// Возвращает хеш-код внутреннего значения.
    /// </summary>
    public override int GetHashCode()
    {
        return _value.GetHashCode();
    }
}