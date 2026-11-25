using System.ComponentModel;

public class ReflectingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;
    public ReflectingActivity() : base("Reflecting Activity", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
    {
        _prompts = new List<string>();
        _prompts.Add("Think of a time when you helped someone in need.");
        _prompts.Add("Think of a time when you overcame a difficult challenge.");
        _prompts.Add("Think of a time when you showed courage.");
        _prompts.Add("Think of a time when you accomplished something you were proud of.");
        _prompts.Add("Think of a time when you stepped outside your comfort zone.");
        _questions = new List<string>();
        _questions.Add("Why was this experience meaningful to you?");
        _questions.Add("How did you feel during this experience?");
        _questions.Add("What did you learn about yourself?");
        _questions.Add("What was the most challenging part of this experience?");
        _questions.Add("How did this experience help you grow?");
        _questions.Add("What would you do differently next time?");
        _questions.Add("How can you apply what you learned to your daily life?");
        _questions.Add("What strengths did you discover in yourself?");
    }
    public string GetRandomPrompt()
    {
        Random random = new Random();
        int index = random.Next(0, _prompts.Count);
        return _prompts[index];
    }
    public string GetRandomQuestion()
    {

        Random random = new Random();
        int index = random.Next(0, _questions.Count);
        return _questions[index];
    }
    public void DisplayPrompt()
    {
        Console.WriteLine(GetRandomPrompt());
        Console.WriteLine("When you have something in mind, press Enter to continue");
        Console.ReadLine();
    }
    public void DisplayQuestions()
    {
        int duration = GetDuration();
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(duration);
        while (DateTime.Now < endTime)
        {
        Console.WriteLine(GetRandomQuestion());
        ShowSpinner(10);
        }
    }
    public void Run()
    {
        DisplayStartingMessage();
        DisplayPrompt();
        DisplayQuestions();
        DisplayEndingMessage();
    }
}