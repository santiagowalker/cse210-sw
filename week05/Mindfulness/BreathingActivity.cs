using System.Runtime.CompilerServices;

public class BreathingActivity : Activity
{
    public BreathingActivity() : base("Breathin Activity", "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }
    
    public void Run()
    {
        DisplayStartingMessage();
        int duration = GetDuration();
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(duration);
        while(DateTime.Now < endTime)
        {
        Console.WriteLine($"Breath in...");
        ShowCountDown(3);
        Console.WriteLine($"Breath Out...");
        ShowCountDown(3);   
        }
        DisplayEndingMessage();
    }
}