using Bahchi.Execution;

namespace Bahchi.Execution.UnitTests;

/// <summary>
/// Подставное окружение: читает из очереди, пишет в список.
/// </summary>
public sealed class FakeEnvironment : IEnvironment
{
    private readonly Queue<int> _inputs = new();

    public FakeEnvironment(params int[] inputs)
    {
        foreach (int value in inputs)
        {
            _inputs.Enqueue(value);
        }
    }

    public List<int> Outputs { get; } = [];

    public List<double> DoubleOutputs { get; } = [];

    public Queue<double> DoubleInputs { get; } = new();

    public int ReadInt()
    {
        if (_inputs.Count == 0)
        {
            throw new InvalidOperationException("No more input.");
        }

        return _inputs.Dequeue();
    }

    public void WriteInt(int value) => Outputs.Add(value);

    public void WriteDouble(double value) => DoubleOutputs.Add(value);

    public double ReadDouble() => DoubleInputs.Dequeue();
}