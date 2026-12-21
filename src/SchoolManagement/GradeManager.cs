namespace SchoolManagement;

public class GradeManager
{
    private readonly List<Student> students = new();

    public void AddStudent(Student student)
    {
        if (FindStudentById(student.StudentId) is not null)
        {
            throw new ArgumentException("A student with this ID already exists.", nameof(student));
        }

        students.Add(student);
    }

    public Student? FindStudentById(int studentId)
    {
        foreach (Student student in students)
        {
            if (student.StudentId == studentId)
            {
                return student;
            }
        }

        return null;
    }

    public bool RemoveStudentById(int studentId)
    {
        Student? student = FindStudentById(studentId);

        if (student is null)
        {
            return false;
        }

        students.Remove(student);
        return true;
    }

    public List<Student> GetAllStudents()
    {
        return new List<Student>(students);
    }

    public double CalculateAverageMarks()
    {
        if (students.Count == 0)
        {
            return 0;
        }

        double totalMarks = 0;

        foreach (Student student in students)
        {
            totalMarks += student.Marks;
        }

        return totalMarks / students.Count;
    }

    public List<Student> GetPassedStudents()
    {
        List<Student> passedStudents = new();

        foreach (Student student in students)
        {
            if (student.HasPassed())
            {
                passedStudents.Add(student);
            }
        }

        return passedStudents;
    }

    public List<Student> GetFailedStudents()
    {
        List<Student> failedStudents = new();

        foreach (Student student in students)
        {
            if (!student.HasPassed())
            {
                failedStudents.Add(student);
            }
        }

        return failedStudents;
    }
}
