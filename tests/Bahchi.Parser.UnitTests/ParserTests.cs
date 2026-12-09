using ProgramParser = Bahchi.Parser.Parser;

namespace Bahchi.Parser.UnitTests;

public class ParserTests
{
    public static TheoryData<string> InvalidPrograms()
    {
        return new TheoryData<string>
        {
            "void start() {}",
            "int main() {}",
            "void Main() {}",
            "void main( {}",
            "void main() }",
            "void main() {",
            "void main() {} 42",
            "",
        };
    }

    public static TheoryData<string> ValidPrograms()
    {
        return new TheoryData<string>
        {
            "void main() {}",
            "void main() {} // comment",
            "void main ( ) { }",
        };
    }

    [Theory]
    [MemberData(nameof(ValidPrograms))]
    public void ParseProgramAcceptsValidPrograms(string code)
    {
        ProgramParser parser = new(code);

        Exception? exception = Record.Exception(parser.ParseProgram);

        Assert.Null(exception);
    }

    [Theory]
    [MemberData(nameof(InvalidPrograms))]
    public void ParseProgramRejectsInvalidPrograms(string code)
    {
        ProgramParser parser = new(code);

        Exception? exception = Record.Exception(parser.ParseProgram);

        Assert.IsType<FormatException>(exception);
    }
}