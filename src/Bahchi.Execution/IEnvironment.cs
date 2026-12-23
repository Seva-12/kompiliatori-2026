namespace Bahchi.Execution;

public interface IEnvironment
{
    int ReadInt();

    double ReadDouble();

    void WriteInt(int value);

    void WriteDouble(double value);
}