public class Student
{
    public string Name { get; set; } = "";
    public int Grade { get; set; }
    public string Subject { get; set; } = "";

    public override string ToString()
    {
        return $"{Name}: {Grade} in {Subject}";
    }
}
