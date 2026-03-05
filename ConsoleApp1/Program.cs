namespace Assignment;

class Program
{
    static void Main(string[] args)
    {
        UniversityMember a = new ("Ivan", 1);
        Professor b = new ("Poul", 2);
        UndergraduateStudent c = new ("Izya", 3);
        GraduateStudent d = new ("Fima", 4);
        UniversityRegistry registry = new ();

        registry.AddMember(a);
        registry.AddMember(b);
        registry.AddMember(c);
        registry.AddMember(d);
        registry.ExecuteAllDuties();
        registry.GetMemberStatistics();
    }
}    



