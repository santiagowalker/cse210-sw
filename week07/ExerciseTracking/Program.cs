using System;
using System.Runtime.InteropServices;

class Program
{
    static void Main(string[] args)
    {
        Running r = new Running("10 Dec 2026", 30, 5);
        Cycling c = new Cycling("10 Dec 2026", 45, 20);
        Swimming s = new Swimming("10 Dec 2026", 30, 30);
        List<Activity> activities = new List<Activity>();
        activities.Add(r);
        activities.Add(c);
        activities.Add(s);
        foreach(Activity a in activities)
        {
            Console.WriteLine(a.GetSummary());
        }
    }
}