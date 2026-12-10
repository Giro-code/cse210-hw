using System;

public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    protected Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    public string GetName() => _shortName;
    protected int GetPoints() => _points;
    public abstract int RecordEvent();
    public abstract bool IsComplete();

    public virtual string GetDetailsString()
    {
        return $"[{(IsComplete() ? "X" : " ")}] {_shortName} ({_description})";
    }

    protected string GetBaseData()
    {
        return $"{Uri.EscapeDataString(_shortName)}|{Uri.EscapeDataString(_description)}|{_points}";
    }

    public abstract string GetStringRepresentation();
}
