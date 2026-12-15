namespace Bahchi.UnitTests;

public class InterpreterTests
{
    public static TheoryData<string, string, string> ValidPrograms()
    {
        return new TheoryData<string, string, string>
        {
            { "void main() { print(2 + 3 * 4); }", "", "14\n" },
            { "void main() { print((2 + 3) * 4); }", "", "20\n" },
            { "void main() { print(20 - 5 - 3); }", "", "12\n" },
            { "void main() { print(10 / 3); }", "", "3\n" },
            { "void main() { print(10 % 3); }", "", "1\n" },
            { "void main() { print(--5); }", "", "5\n" },
            { "void main() { print(abs(-7)); }", "", "7\n" },
            { "void main() { print(min(3, 8)); }", "", "3\n" },
            { "void main() { print(max(3, 8)); }", "", "8\n" },
            { "void main() { print(read() * 2); }", "21", "42\n" },
            { "void main() { print(read() - read()); }", "10\n3", "7\n" },
            { "void main() {}", "", "" },
            { "void main() { 2 + 3; 42; }", "", "" },
            { "void main() { print(1); 42; print(2); print(3); }", "", "1\n2\n3\n" },
            { "void main() { print(-7 / 3); }", "", "-2\n" },
            { "void main() { print(-7 % 3); }", "", "-1\n" },
            { "void main() { print(24 / 3 * 2); }", "", "16\n" },
            { "void main() { print(20 - 8 / 2); }", "", "16\n" },
            { "void main() { print(---5); }", "", "-5\n" },
            { "void main() { print(max(min(8, 3), abs(-5))); }", "", "5\n" },
            { "void main() { int x = 5; print(x); }", "", "5\n" },
            { "void main() { int x = 5; x = x + 3; print(x); }", "", "8\n" },
            { "void main() { int x = 5; int y = x; x = 10; print(y); }", "", "5\n" },
            { "void main() { int x = 5; int y = 0; y = x; x = 10; print(y); }", "", "5\n" },
            { "void main() { int x = read(); print(x * 2); }", "21", "42\n" },
            { "void main() { int x = 5; int X = 10; print(x); print(X); }", "", "5\n10\n" },
            { "void main() { int x = 5; print(-x); }", "", "-5\n" },
            { "void main() { int abs = 5; int min = 3; int max = 8; print(abs + min + max); }", "", "16\n" },
            { "void main() { int x = 5; x + 3; }", "", "" },
            { "void main() { int x = 2 + 3 * 4; print(x); }", "", "14\n" },
            { "void main() { int x = 1; x = 2; x = 3; print(x); }", "", "3\n" },
            { "void main() { int x = read(); int y = read(); print(x - y); }", "10\n3", "7\n" },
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
            { "void main() { print(-2147483647 - 2); }", "" },
            { "void main() { print((-2147483647 - 1) / -1); }", "" },
            { "void main() { print(abs(-2147483647 - 1)); }", "" },
            { "void main() { print(1); print(2 + ); }", "" },
            { "void main() { print(1); @; }", "" },
            { "void main() { print(1); } 42", "" },
            { "void main() { print(x); }", "" },
            { "void main() { x = 10; }", "" },
            { "void main() { int x = 5; int x = 10; }", "" },
            { "void main() { int x = x + 1; }", "" },
            { "void main() { int x = y; int y = 5; }", "" },
            { "void main() { int x; }", "" },
            { "void main() { int x = 2147483647 + 1; }", "" },
            { "void main() { int x = 2147483647; x = x + 1; }", "" },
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
            Assert.Equal(expected.Replace("\n", Environment.NewLine), output.ToString());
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
        Assert.Equal(1, exitCode);
        Assert.Empty(output.ToString());
        Assert.NotEmpty(error.ToString());
    }

    [Fact]
    public void InterpreterRejectsEmptyFilePath()
    {
        using StringWriter output = new();
        using StringWriter error = new();
        int exitCode = Program.Run([""], TextReader.Null, output, error);
        Assert.Equal(1, exitCode);
        Assert.Empty(output.ToString());
        Assert.NotEmpty(error.ToString());
    }

    [Fact]
    public void InterpreterStopsExecutionOnError()
    {
        string path = Path.GetTempFileName();
        string code = "void main() { print(1); print(10 / 0); print(2); }";
        using StringWriter output = new();
        using StringWriter error = new();
        try
        {
            File.WriteAllText(path, code);
            int exitCode = Program.Run([path], TextReader.Null, output, error);
            Assert.Equal(1, exitCode);
            Assert.Equal("1" + Environment.NewLine, output.ToString());
            Assert.NotEmpty(error.ToString());
        }
        finally
        {
            File.Delete(path);
        }
    }
}