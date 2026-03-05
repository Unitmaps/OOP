namespace Assignment;

class UndergraduateStudent : UniversityMember
{
    public UndergraduateStudent(string name, int memberID) : base(name, memberID) {}
    public override void PerformDuties()
    {
        base.PerformDuties();
        ActionLog.Add("Lab work completed");
    }
}