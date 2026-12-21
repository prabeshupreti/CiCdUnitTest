using SchoolManagement;

GradeManager gradeManager = new();
bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\nSchool Management");
    Console.WriteLine("1. Add student");
    Console.WriteLine("2. Display all students");
    Console.WriteLine("3. Search for a student");
    Console.WriteLine("4. Remove a student");
    Console.WriteLine("5. Display class average");
    Console.WriteLine("6. Display passed students");
    Console.WriteLine("7. Display failed students");
    Console.WriteLine("8. Exit");
    Console.Write("Choose an option: ");

    string choice = Console.ReadLine() ?? string.Empty;

    try
    {
        switch (choice)
        {
            case "1":
                AddStudent(gradeManager);
                break;
            case "2":
                DisplayStudents(gradeManager.GetAllStudents());
                break;
            case "3":
                SearchStudent(gradeManager);
                break;
            case "4":
                RemoveStudent(gradeManager);
                break;
            case "5":
                Console.WriteLine($"Class average: {gradeManager.CalculateAverageMarks():F2}");
                break;
            case "6":
                DisplayStudents(gradeManager.GetPassedStudents());
                break;
            case "7":
                DisplayStudents(gradeManager.GetFailedStudents());
                break;
            case "8":
                isRunning = false;
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }
    catch (FormatException)
    {
        Console.WriteLine("Please enter a valid number.");
    }
    catch (ArgumentException exception)
    {
        Console.WriteLine(exception.Message);
    }
}

static void AddStudent(GradeManager gradeManager)
{
    int studentId = ReadInteger("Student ID: ");
    Console.Write("Student name: ");
    string studentName = Console.ReadLine() ?? string.Empty;
    double marks = ReadDouble("Marks: ");

    gradeManager.AddStudent(new Student(studentId, studentName, marks));
    Console.WriteLine("Student added.");
}

static void SearchStudent(GradeManager gradeManager)
{
    int studentId = ReadInteger("Student ID: ");
    Student? student = gradeManager.FindStudentById(studentId);

    if (student is null)
    {
        Console.WriteLine("Student not found.");
        return;
    }

    DisplayStudent(student);
}

static void RemoveStudent(GradeManager gradeManager)
{
    int studentId = ReadInteger("Student ID: ");
    bool wasRemoved = gradeManager.RemoveStudentById(studentId);
    Console.WriteLine(wasRemoved ? "Student removed." : "Student not found.");
}

static void DisplayStudents(List<Student> students)
{
    if (students.Count == 0)
    {
        Console.WriteLine("No students found.");
        return;
    }

    foreach (Student student in students)
    {
        DisplayStudent(student);
    }
}

static void DisplayStudent(Student student)
{
    Console.WriteLine($"ID: {student.StudentId}, Name: {student.StudentName}, Marks: {student.Marks}, Grade: {student.CalculateGrade()}, Status: {(student.HasPassed() ? "Passed" : "Failed")}");
}

static int ReadInteger(string prompt)
{
    Console.Write(prompt);
    return int.Parse(Console.ReadLine() ?? string.Empty);
}

static double ReadDouble(string prompt)
{
    Console.Write(prompt);
    return double.Parse(Console.ReadLine() ?? string.Empty);
}
