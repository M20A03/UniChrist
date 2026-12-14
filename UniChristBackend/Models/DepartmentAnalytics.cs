namespace UniChristBackend.Models;
public sealed record DepartmentStudent(string RegisterNumber,string Name,string Department,string Section,int Semester,bool Active);
public sealed record DepartmentAttendance(string Course,int Total,int Present);
public sealed record DepartmentScore(string Course,string Term,int Count,decimal Earned,decimal Maximum);
public sealed record DepartmentAnalytics(IReadOnlyList<DepartmentStudent> Students,IReadOnlyList<DepartmentAttendance> Attendance,IReadOnlyList<DepartmentScore> Scores,IReadOnlyList<LeaveRequestRow> Leave);
