namespace Assignment;

class GraduateStudent : UndergraduateStudent
{
    public GraduateStudent(string name, int memberID) : base(name, memberID) { }
    public override void PerformDuties()
    {
        base.PerformDuties();
        ActionLog.Add("Thesis research update");
    }
}