public class WritingAssignment : Assignment
{
    private string _title;
    public WritingAssignment(string studentName, string topic, string title) : base(studentName, topic)
    {
        _title = title;
    } 
    public string GetWritingInformation()
    {
        string name = GetStudentName();
        string writingInfo = $"{_title} by {name}";
        return writingInfo;
    }
}