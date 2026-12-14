namespace Bahchi.Execution;

/// <summary>
/// Абстракция над вводом-выводом для исполнителя.
/// </summary>
public interface IEnvironment
{
    int ReadInt();

    void WriteInt(int value);
}