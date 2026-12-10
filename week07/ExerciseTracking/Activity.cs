using System.Data;

public abstract class Activity
{
    private string _date;
    private int _minutes;
    public Activity(string date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }
    public int GetMinutes()
    {
        return _minutes;
    }
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();
    public string GetSummary()
    {
        string summary = $"{_date} {GetType().Name} ({GetMinutes()} min): Distance {GetDistance():F2} km, Speed {GetSpeed():F2} km/h, Pace: {GetPace():F2} min/km";
        return summary;
    }
}