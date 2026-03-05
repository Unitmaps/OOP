namespace Assignment;
public class UniversityMember
{

    public string Name {get; private set;}
    public int MemberID {get; init;}
    public UniversityMember(string name, int memberID)
    {
        Name = name;
        MemberID = memberID;
    }
    public List<string> ActionLog {get; protected set;} = new ();

    public virtual void PerformDuties()
    {
        if (ActionLog.Count >= 5)
        {
            throw new Exception("Member has already reached a daily limit of 5 actions");
        }
    }
}