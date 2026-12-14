using System.Globalization;

namespace Bahchi.Execution.UnitTests;

public class ConsoleEnvironmentTests
{
    public static TheoryData<string, int> ValidInputs()
    {
        return new TheoryData<string, int>
        {
            { "42", 42 },
            { "-15", -15 },
            { "+7", 7 },
            { "0042", 42 },
            { " 42 ", 42 },
            { "\t\v42\f", 42 },
            { "-2147483648", -2147483648 },
            { "2147483647", 2147483647 },
        };
    }

    public static TheoryData<string> InvalidInputs()
    {
        return new TheoryData<string>
        {
            { "abc" },
            { "" },
            { "\n" },
            { "1.5" },
            { "42\0" },
            { "4 2" },
            { "-2147483649" },
            { "2147483648" },
        };
    }

    [Theory]
    [MemberData(nameof(ValidInputs))]
    public void ReadIntAcceptsValidInput(string input, int expected)
    {
        using StringReader reader = new(input);
        ConsoleEnvironment environment = new(reader, TextWriter.Null);
        int number = environment.ReadInt();
        Assert.Equal(expected, number);
    }

    [Theory]
    [MemberData(nameof(InvalidInputs))]
    public void ReadIntRejectsInvalidInput(string input)
    {
        using StringReader reader = new(input);
        ConsoleEnvironment environment = new(reader, TextWriter.Null);
        Assert.Throws<InvalidOperationException>(() => environment.ReadInt());
    }

    [Fact]
    public void WriteIntIgnoresCulture()
    {
        NumberFormatInfo numberFormat = new()
        {
            NegativeSign = "\u2212",
        };
        using StringWriter writer = new(numberFormat);
        ConsoleEnvironment environment = new(TextReader.Null, writer);
        environment.WriteInt(-42);
        Assert.Equal("-42" + Environment.NewLine, writer.ToString());
    }
}