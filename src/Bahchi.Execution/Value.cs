using Bahchi.Ast;

namespace Bahchi.Execution;

/// <summary>
/// Значение, вычисленное интерпретатором.
/// </summary>
public readonly struct Value
{
    private readonly BahchiType _type;
    private readonly int _intValue;
    private readonly bool _boolValue;
    private readonly double _doubleValue;

    private Value(BahchiType type, int intValue, bool boolValue, double doubleValue)
    {
        _type = type;
        _intValue = intValue;
        _boolValue = boolValue;
        _doubleValue = doubleValue;
    }

    public BahchiType Type => _type;

    public int AsInt => _type == BahchiType.Int
        ? _intValue
        : throw new InvalidOperationException($"Expected int, got {_type}.");

    public bool AsBool => _type == BahchiType.Bool
        ? _boolValue
        : throw new InvalidOperationException($"Expected bool, got {_type}.");

    public double AsDouble => _type == BahchiType.Double
        ? _doubleValue
        : throw new InvalidOperationException($"Expected double, got {_type}.");

    public static Value FromInt(int value) => new(BahchiType.Int, value, false, 0);

    public static Value FromBool(bool value) => new(BahchiType.Bool, 0, value, 0);

    public static Value FromDouble(double value)
    {
        if (!double.IsFinite(value))
        {
            throw new OverflowException("Non-finite floating-point value.");
        }

        return new Value(BahchiType.Double, 0, false, value);
    }
}