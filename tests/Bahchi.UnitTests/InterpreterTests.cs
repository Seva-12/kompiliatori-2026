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
            { "void main() { int x = 1; { int x = 2; print(x); } print(x); }", "", "2\n1\n" },
            { "void main() { int x = 1; { x = 3; } print(x); }", "", "3\n" },
            { "void main() { int i = 9; for (int i = 0; i < 2; i = i + 1) { print(i); } print(i); }", "", "0\n1\n9\n" },
            { "void main() { if (false && (1 / 0 == 0)) print(1); else print(2); }", "", "2\n" },
            { "void main() { if (true || (1 / 0 == 0)) print(1); }", "", "1\n" },
            { "void main() { for (;;) { while (true) { break; } print(1); break; } print(2); }", "", "1\n2\n" },
            { "void main() { print(1.5); }", "", "1.5\n" },
            { "void main() { double x = 2.5; print(x); }", "", "2.5\n" },
            { "void main() { print(1.5 + 2.25); }", "", "3.75\n" },
            { "void main() { print(5.5 - 2.0); }", "", "3.5\n" },
            { "void main() { print(1.5 * 2.0); }", "", "3\n" },
            { "void main() { print(5.0 / 2.0); }", "", "2.5\n" },
            { "void main() { print(-2.5); }", "", "-2.5\n" },
            { "void main() { if (2.5 > 1.5) print(1); }", "", "1\n" },
            { "void main() { print(toDouble(5) / 2.0); }", "", "2.5\n" },
            { "void main() { print(toInt(-3.9)); }", "", "-3\n" },
            { "void main() { print(readDouble()); }", "2.75", "2.75\n" },
            { "double square(double x) { return x * x; } void main() { print(square(1.5)); }", "", "2.25\n" },
            { "void main() { print(+2.5); }", "", "2.5\n" },
            { "void main() { double x = 1.5; x = x * 2.0; print(x); }", "", "3\n" },
            { "void main() { if (1.5 < 2.0 && 2.0 >= 2.0 && 1.5 != 2.0) print(1); }", "", "1\n" },
            { "void main() { if (1.5 <= 1.5 && 2.0 > 1.5 && 2.0 == 2.0) print(1); }", "", "1\n" },
            { "void main() { print(toInt(3.9)); }", "", "3\n" },
            { "void main() { print(toDouble(-5)); }", "", "-5\n" },
            { "void main() { print(readDouble()); }", "-2.5", "-2.5\n" },
            { "void main() { print(readDouble()); }", "2e2", "200\n" },
            { "bool positive(double x) { return x > 0.0; } void main() { if (positive(2.5)) print(1); }", "", "1\n" },
            { "bool invert(bool x) { return !x; } void main() { if (invert(false)) print(1); }", "", "1\n" },
            { "void show(bool b, double x) { if (b) print(x); } void main() { show(true, 2.5); }", "", "2.5\n" },
            { "double f(int x, double y) { return toDouble(x) + y; } void main() { print(f(2, 0.5)); }", "", "2.5\n" },
            { "int fact(int n) { if (n <= 1) return 1; return n * fact(n - 1); } void main() { print(fact(read())); }", "5", "120\n" },
            { "int fact(int n) { if (n <= 1) return 1; return n * fact(n - 1); } void main() { print(fact(read())); }", "0", "1\n" },
            { "void main() { int a = read(); int b = read(); while (b != 0) { int r = a % b; a = b; b = r; } print(a); }", "48\n18", "6\n" },
            { "void main() { int n = read(); bool prime = n > 1; for (int d = 2; prime && d <= n / d; d = d + 1) { if (n % d == 0) prime = false; } if (prime) print(1); else print(0); }", "17", "1\n" },
            { "void main() { int n = read(); bool prime = n > 1; for (int d = 2; prime && d <= n / d; d = d + 1) { if (n % d == 0) prime = false; } if (prime) print(1); else print(0); }", "18", "0\n" },
            { "double average(double a, double b) { return (a + b) / 2.0; } void main() { double result = average(readDouble(), readDouble()); print(result); print(toInt(result)); }", "2.5\n4.0", "3.25\n3\n" },
            { "void main() { if (false || true) print(1); }", "", "1\n" },
            { "void main() { if (false || false) print(1); else print(2); }", "", "2\n" },
            { "void main() { if (5 >= 5) print(1); }", "", "1\n" },
            { "int f() { { return 7; } } void main() { print(f()); }", "", "7\n" },
            { "void main() { for (read(); false; read()) print(99); print(read()); }", "5\n7", "7\n" },
            { "void main() { print(toInt(2147483647.9)); }", "", "2147483647\n" },
            { "void main() { print(toInt(-2147483648.9)); }", "", "-2147483648\n" },
            { "void main() { if (true || read() > 0) print(read()); }", "42", "42\n" },
            { "void f() { print(1); } void main() { for (f(); false; f()) {} }", "", "1\n" },
            { "void main() { double x = -2.5; print(x); }", "", "-2.5\n" },
            { "void f() { print(42); } void main() { (f()); }", "", "42\n" },
            { "void f() { print(42); } void main() { ((f())); }", "", "42\n" },
            { "void main() { while (true) { { int x = 1; break; } } int x = 2; print(x); }", "", "2\n" },
            { "void main() { for (;;) { { int x = 1; break; } } int x = 2; print(x); }", "", "2\n" },
            { "void main() { int x = 5; while (true) { { int x = 10; break; } } print(x); }", "", "5\n" },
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
            { "void main() { print(1.0 / 0.0); }", "" },
            { "void main() { double x = 10.0; for (int i = 0; i < 400; i = i + 1) x = x * 10.0; }", "" },
            { "void main() { print(readDouble()); }", "abc" },
            { "void main() { print(readDouble()); }", "NaN" },
            { "void main() { print(readDouble()); }", "Infinity" },
            { "void main() { print(readDouble()); }", "" },
            { "void main() { print(toInt(2147483648.0)); }", "" },
            { "void main() { readDouble(1); }", "" },
            { "void main() { toInt(); }", "" },
            { "void main() { toDouble(1, 2); }", "" },
            { "void main() { print(readDouble()); }", "3,14" },
            { "void main() { print(readDouble()); }", "1.5\0" },
            { "void main() { print(toInt(-2147483649.0)); }", "" },
            { "void main() { print(1.0 / -0.0); }", "" },
            { "void main() { if (true) int x = 1; }", "" },
            { "void main() { while (false) int x = 1; }", "" },
            { "void main() { for (int i = 0; i < 3; i = i + 1) int x = 1; }", "" },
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
            "void main() { print(1); int x = true; }",
            "void main() { print(1); bool x = 10; }",
            "void main() { print(1); if (10) {} }",
            "void main() { print(1); while (1) {} }",
            "void main() { print(1); for (; 1;) {} }",
            "void main() { print(1); { int x = 10; } print(x); }",
            "void main() { print(1); for (int i = 0; i < 2; i = i + 1) {} print(i); }",
            "void main() { print(1); break; }",
            "void main() { if (false) { print(unknown); } }",
            "void main() { bool b = false && (1 + true == 0); }",
            "int f(int x) { if (x > 0) return 1; } void main() {}",
            "void main() { print(1); print(1.5 + 2); }",
            "void main() { print(1); print(2 + 1.5); }",
            "void main() { print(1); print(5.5 % 2.0); }",
            "void main() { print(1); if (1.5 == 1) {} }",
            "void main() { print(1); double x = true; }",
            "void main() { print(1); toInt(true); }",
            "void main() { print(1); toDouble(false); }",
            "void main() { print(1); toInt(5); }",
            "void main() { print(1); toDouble(5.5); }",
            "int readDouble() { return 1; } void main() {}",
            "int toInt() { return 1; } void main() {}",
            "int toDouble() { return 1; } void main() {}",
            "double f(double x) { return x; } void main() { f(1); }",
            "bool f(bool x) { return x; } void main() { f(0); }",
            "double f() { return 1; } void main() {}",
            "bool f() { return 1; } void main() {}",
            "bool f(bool x, int x) { return true; } void main() {}",
            "int f(double x) { int x = 1; return x; } void main() {}",
            "double f() { if (true) return 1.0; } void main() {}",
            "void main() { print(1); print(true + 1); }",
            "void main() { print(1); print(true); }",
            "void main() { print(1); bool x = -true; }",
            "void main() { print(1); bool x = !5; }",
            "void main() { bool x = true; x = 1; }",
            "void main() { double x = 1.0; x = 2; }",
            "void main() { print(true); }",
            "void main() { print(1); main(); }",
            "void main() { print(1); bool x = true; print(x); }",
            "int f() { while (true) { return 1; } } void main() {}",
            "int f() { for (;;) { return 1; } } void main() {}",
            "void main() { print(1); bool x = true && 1; }",
            "void main() { print(1); bool x = 1 && true; }",
            "void main() { print(1); bool x = false || 1; }",
            "void main() { print(1); bool x = 1 || false; }",
            "void main() { print(1); bool x = true == false; }",
            "void main() { print(1); bool x = true < false; }",
            "void main() { print(1); abs(true); }",
            "void main() { print(1); abs(1.5); }",
            "void main() { print(1); min(1, true); }",
            "void main() { print(1); max(1, 2.5); }",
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