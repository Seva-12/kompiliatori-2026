namespace Bahchi.UnitTests;

public class InterpreterTests
{
    public static TheoryData<string, string, string> ValidPrograms()
    {
        return new TheoryData<string, string, string>
        {
            { "void main() { print(2 + 3 * 4); }", "", "14" },
            { "void main() { print((2 + 3) * 4); }", "", "20" },
            { "void main() { print(20 - 5 - 3); }", "", "12" },
            { "void main() { print(10 / 3); }", "", "3" },
            { "void main() { print(10 % 3); }", "", "1" },
            { "void main() { print(--5); }", "", "5" },
            { "void main() { print(abs(-7)); }", "", "7" },
            { "void main() { print(min(3, 8)); }", "", "3" },
            { "void main() { print(max(3, 8)); }", "", "8" },
            { "void main() { print(read() * 2); }", "21", "42" },
            { "void main() { print(read() - read()); }", "10\n3", "7" },
        };
    }

    public static TheoryData<string, string> InvalidPrograms()
    {
        return new TheoryData<string, string>
        {
            { "void start() {}", "" },
            { "void main() { print(10 / 0); }", "" },
            { "void main() { print(read()); }", "abc" },
            { "void main() { print(42) }", "" },
            { "void main() { print(10 % 0); }", "" },
            { "void main() { print(2147483647 + 1); }", "" },
            { "void main() { print(min(1)); }", "" },
            { "void main() { @; }", "" },
            { "void main() { print(read()); }", "" },
        };
    }

    [Theory]
    [MemberData(nameof(ValidPrograms))]
    public void InterpreterExecutesProgram(string code, string input, string expected)
    {
        string path = Path.GetTempFileName();
        using StringReader reader = new(input);
        using StringWriter output = new();
        using StringWriter error = new();
        try
        {
            File.WriteAllText(path, code);
            int exitCode = Program.Run([path], reader, output, error);
            Assert.Equal(0, exitCode);
            Assert.Equal(expected + Environment.NewLine, output.ToString());
            Assert.Empty(error.ToString());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Theory]
    [MemberData(nameof(InvalidPrograms))]
    public void InterpreterRejectsInvalidPrograms(string code, string input)
    {
        string path = Path.GetTempFileName();
        using StringReader reader = new(input);
        using StringWriter output = new();
        using StringWriter error = new();
        try
        {
            File.WriteAllText(path, code);
            int exitCode = Program.Run([path], reader, output, error);
            Assert.Equal(1, exitCode);
            Assert.Empty(output.ToString());
            Assert.NotEmpty(error.ToString());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void InterpreterRejectsMissingArguments()
    {
        using StringWriter output = new();
        using StringWriter error = new();
        int exitCode = Program.Run([], TextReader.Null, output, error);
        Assert.Equal(1, exitCode);
        Assert.Empty(output.ToString());
        Assert.NotEmpty(error.ToString());
    }

    [Fact]
    public void InterpreterRejectsMissingFile()
    {
        using StringWriter output = new();
        using StringWriter error = new();
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        int exitCode = Program.Run([path], TextReader.Null, output, error);
    }
}