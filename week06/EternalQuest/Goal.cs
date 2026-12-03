using System.ComponentModel;
using System.Reflection.Metadata;

public abstract class Goal
{
    private string _shortName;
    private string _description;
    private string _points;
    public Goal(string name, string description, string points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }
    public string GetShortName()
    {
        return _shortName;
    }
    public string GetDescription()
    {
        return _description;
    }
    public string GetPoints()
    {
        return _points;
    }

    public virtual int GetBonus()
    {
        return 0;
    }

    public abstract void RecordEvent();
    public abstract bool IsComplete();
    public virtual string GetDetailsString()
    {
        string check = "";
        string detailedString =  $"{_shortName} ({_description})";
        if (IsComplete() == true)
        {
            check = "[X] ";
        }
        else
        {
            check = "[ ] ";
        }
        return check + detailedString;
    }
    public abstract string GetStringRepresentation();
}
