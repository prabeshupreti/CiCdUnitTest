namespace SchoolManagement;

public class Student
{
    public Student(int studentId, string studentName, double marks)
    {
        if (marks < 0 || marks > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(marks), "Marks must be between 0 and 100.");
        }

        StudentId = studentId;
        StudentName = studentName;
        Marks = marks;
    }

    public int StudentId { get; }

    public string StudentName { get; }

    public double Marks { get; }

    public string CalculateGrade()
    {
        if (Marks >= 80)
        {
            return "A";
        }

        if (Marks >= 70)
        {
            return "B";
        }

        if (Marks >= 60)
        {
            return "C";
        }

        if (Marks >= 50)
        {
            return "D";
        }

        return "F";
    }

    public bool HasPassed()
    {
        return Marks >= 50;
    }
}
