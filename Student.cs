namespace StudentManagementSystem;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Department { get; set; } = string.Empty;
    public int MathMarks { get; set; }
    public int ScienceMarks { get; set; }
    public int EnglishMarks { get; set; }
    public decimal TotalFees { get; set; }
    public decimal PaidFees { get; set; }
    public string AttendanceStatus { get; set; } = "Present";

    public int TotalMarks => MathMarks + ScienceMarks + EnglishMarks;
    public double Percentage => TotalMarks / 3.0;
    public string Grade => CalculateGrade(Percentage);
    public string Result => MathMarks >= 35 && ScienceMarks >= 35 && EnglishMarks >= 35 ? "Pass" : "Fail";
    public decimal DueFees => Math.Max(0, TotalFees - PaidFees);

    private static string CalculateGrade(double percentage)
    {
        if (percentage >= 90) return "A+";
        if (percentage >= 80) return "A";
        if (percentage >= 70) return "B";
        if (percentage >= 60) return "C";
        if (percentage >= 50) return "D";
        return "F";
    }
}
