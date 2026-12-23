using System.Globalization;

namespace Bahchi.Execution;

/// <summary>
/// Реализация <see cref="IEnvironment"/> поверх <see cref="TextReader"/> и <see cref="TextWriter"/>.
/// </summary>
public sealed class ConsoleEnvironment(TextReader input, TextWriter output) : IEnvironment
{
    public int ReadInt()
    {
        string? line = input.ReadLine();
        if (line == null
            || line.Contains('\0')
            || !int.TryParse(line, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
        {
            throw new InvalidOperationException("Invalid integer input.");
        }

        return value;
    }

    public void WriteInt(int value)
    {
        output.WriteLine(value.ToString(CultureInfo.InvariantCulture));
    }

    public void WriteDouble(double value)
    {
        output.WriteLine(value.ToString(CultureInfo.InvariantCulture));
    }

    public double ReadDouble()
    {
        string? line = input.ReadLine();

        if (line == null
            || line.Contains('\0')
            || !double.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
            || !double.IsFinite(value))
        {
            throw new InvalidOperationException("Invalid floating-point input.");
        }

        return value;
    }
}