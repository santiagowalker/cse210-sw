using System.Runtime;
using System.Threading.Channels;

public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;
    public ChecklistGoal(string name, string description, string points, int target, int bonus) : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
    }
    public override void RecordEvent()
    {
        if (IsComplete() == false)
        {
            _amountCompleted += 1;
        }
    }
    public override bool IsComplete()
    {
        if (_target > _amountCompleted)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    public override string GetDetailsString()
    {
        return base.GetDetailsString() + $"-- Currently completed: {_amountCompleted}/{_target}";
    }
    public override string GetStringRepresentation()
    {
        string representation = $"ChecklistGoal:{GetShortName()},{GetDescription()},{GetPoints()},{_bonus},{_target},{_amountCompleted}";
        return representation;
    }
    public override int GetBonus()
    {
        return _bonus;
    }
}