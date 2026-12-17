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
            { "int getFive() { return 5; } void main() { print(getFive()); }", "", "5\n" },
            { "int add(int a, int b) { return a + b; } void main() { print(add(2, 3)); }", "", "5\n" },
            { "void hello() { print(42); } void main() { hello(); }", "", "42\n" },
            { "void show(int x) { print(x); } void main() { show(10); }", "", "10\n" },
            { "int sub(int a, int b) { return a - b; } void main() { print(sub(read(), read())); }", "10\n3", "7\n" },
            { "void main() { print(min(1)); }", "", "1\n" },
            { "void main() { print(max(5)); }", "", "5\n" },
            { "void main() { print(min(8, 3, 5, 1)); }", "", "1\n" },
            { "void main() { print(max(8, 3, 5, 1)); }", "", "8\n" },
            { "void main() { print(min(-8, -3, -5)); }", "", "-8\n" },
            { "void main() { print(max(-8, -3, -5)); }", "", "-3\n" },
            { "void main() { print(max(read(), read() + 10, read())); }", "1\n5\n3", "15\n" },
            { "int rectangleArea(int width, int height) { return width * height; } void main() { int width = read(); int height = read(); print(rectangleArea(width, height)); }", "6\n7", "42\n" },
            { "int spread(int a, int b, int c) { return max(a, b, c) - min(a, b, c); } void main() { print(spread(read(), read(), read())); }", "9\n-4\n5", "13\n" },
            { "int inc(int x) { return x + 1; } void main() { print(inc(inc(5))); }", "", "7\n" },
            { "int inc(int x) { x = x + 1; return x; } void main() { int x = 5; print(inc(x)); print(x); }", "", "6\n5\n" },
            { "int f() { return 5; print(99); } void main() { print(f()); }", "", "5\n" },
            { "int f() { int x = 5; return x; } void main() { print(f()); print(f()); }", "", "5\n5\n" },
            { "void f() { return; print(99); } void main() { f(); print(1); }", "", "1\n" },
            { "void main() { return; print(99); }", "", "" },
            { "int f() { return 7; } void main() { int f = 2; print(f); print(f()); }", "", "2\n7\n" },
            { "int f() { return g(); } int g() { return 5; } void main() { print(f()); }", "", "5\n" },
            { "int p(int a) { print(a); return a; } void main() { print(max(p(1), p(2), p(3), p(4))); }", "", "1\n2\n3\n4\n4\n" },
            { "int fact(int n) { if (n <= 1) return 1; return n * fact(n - 1); } void main() { print(fact(5)); }", "", "120\n" },
            { "int fib(int n) { if (n < 2) return n; return fib(n - 1) + fib(n - 2); } void main() { print(fib(10)); }", "", "55\n" },
            { "int isEven(int n) { if (n == 0) return 1; return isOdd(n - 1); } int isOdd(int n) { if (n == 0) return 0; return isEven(n - 1); } void main() { print(isEven(6)); print(isOdd(6)); }", "", "1\n0\n" },
            { "int sum(int n) { if (n == 0) return 0; return n + sum(n - 1); } void main() { print(sum(100)); }", "", "5050\n" },
            { "void main() { bool b = true; if (b) print(1); else print(2); }", "", "1\n" },
            { "void main() { bool b = false; if (b) print(1); else print(2); }", "", "2\n" },
            { "void main() { int i = 0; while (i < 3) { print(i); i = i + 1; } }", "", "0\n1\n2\n" },
            { "void main() { for (int i = 0; i < 3; i = i + 1) { print(i); } }", "", "0\n1\n2\n" },
            { "void main() { int i = 0; while (true) { if (i == 2) break; print(i); i = i + 1; } }", "", "0\n1\n" },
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
            { "void main() { print(min()); }", "" },
            { "void main() { print(max()); }", "" },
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
            { "void main() { print(Abs(-5)); }", "" },
            { "void main() { print(Max(1, 2)); }", "" },
            { "void main() { unknown(); }", "" },
            { "int f(int x) { return x; } void main() { f(); }", "" },
            { "int f(int x) { return x; } void main() { f(1, 2); }", "" },
            { "int f() {} void main() { f(); }", "" },
            { "int f() { return; } void main() { f(); }", "" },
            { "void f() { return 5; } void main() { f(); }", "" },
            { "void f() {} void main() { print(f()); }", "" },
            { "int f() { return x; } void main() { int x = 5; print(f()); }", "" },
            { "int f() { return 1; } int f() { return 2; } void main() {}", "" },
            { "int f(int x, int x) { return x; } void main() { f(1, 2); }", "" },
            { "int f(int x, int x) { return x; } void main() {}", "" },
            { "void main() { return 1; }", "" },
            { "void main() { main(); }", "" },
            { "int abs() { return 1; } void main() {}", "" },
            { "int min() { return 1; } void main() {}", "" },
            { "int max() { return 1; } void main() {}", "" },
            { "void main() { print((-2147483647 - 1) % -1); }", "" },
        };
    }

    public static TheoryData<string> SemanticErrorCases()
    {
        return new TheoryData<string>
        {
            "void main() { print(1); print(x); }",
            "void main() { print(1); x = 5; }",
            "void main() { print(1); int x = 5; int x = 6; }",
            "void main() { print(1); unknown(); }",
            "int f(int x) { return x; } void main() { print(1); f(); }",
            "int f() { return; } void main() {}",
            "void f() { return 1; } void main() {}",
            "int f() {} void main() {}",
            "void f() { print(x); } void main() {}",
            "void main() { print(1); return 1; }",
            "void f() {} void main() { print(1); print(f()); }",
            "void f() {} int g() { return f(); } void main() {}",
            "int f(int x) { return x; } void g() {} void main() { f(g()); }",
            "void main() { return; print(x); }",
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

    [Theory]
    [MemberData(nameof(SemanticErrorCases))]
    public void InterpreterRejectsSemanticErrorsBeforeExecution(string code)
    {
        string path = Path.GetTempFileName();
        using StringWriter output = new();
        using StringWriter error = new();

        try
        {
            File.WriteAllText(path, code);

            int exitCode = Program.Run([path], TextReader.Null, output, error);

            Assert.Equal(1, exitCode);
            Assert.Empty(output.ToString());
            Assert.StartsWith("Semantic error:", error.ToString());
        }
        finally
        {
            File.Delete(path);
        }
    }
}