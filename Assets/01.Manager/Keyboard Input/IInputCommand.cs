using System;


public interface IInputCommand
{
    void Execute();
}

public interface IInputCommand<T>
{
    void Execute(T value);
}

public class CActionCommand : IInputCommand
{
    private readonly Action _action;

    public CActionCommand(Action action)
    {
        _action = action;
    }

    public void Execute()
    {
        _action?.Invoke();
    }
}

public class CValueCommand<T> : IInputCommand<T>
{
    private readonly Action<T> _action;

    public CValueCommand(Action<T> action)
    {
        _action = action;
    }

    public void Execute(T value)
    {
        _action?.Invoke(value);
    }
}