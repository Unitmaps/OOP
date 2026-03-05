namespace Assignment;

class UniversityRegistry
{
    private List<UniversityMember> _members = new();
    public void AddMember(UniversityMember m)
    {
        _members.Add(m);
    }
    public void ExecuteAllDuties()
    {
        foreach (UniversityMember m in _members)
        {
            m.PerformDuties();
        }
    }
    public void GetMemberStatistics()
    {
        foreach (UniversityMember m in _members)
        {
            Console.WriteLine(m.Name);
            foreach (string log in m.ActionLog)
            {
                Console.WriteLine(log);
            }
            Console.WriteLine("");
        }
    }
}