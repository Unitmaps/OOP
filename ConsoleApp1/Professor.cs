namespace Assignment;

public class Professor : UniversityMember
{
    public Professor(string name, int memberID) : base(name, memberID) {}
    public override void PerformDuties()
    {
        base.PerformDuties();
        ActionLog.Add("Lecture delivered");
    }
    public void ConductResearch(string topic)
    {
        Console.WriteLine($"Research on topic {topic} was conducted");
    }
}
