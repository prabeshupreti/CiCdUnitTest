using Microsoft.VisualStudio.TestTools.UnitTesting;
using SchoolManagement;

namespace SchoolManagement.Tests;

[TestClass]
public class GradeManagerTests
{
    [TestMethod]
    public void AddStudentStoresStudent()
    {
        GradeManager manager = new();
        Student student = new(1, "Asha", 80);

        manager.AddStudent(student);

        Assert.AreSame(student, manager.FindStudentById(1));
    }

    [TestMethod]
    public void DuplicateStudentIdThrowsException()
    {
        GradeManager manager = new();
        manager.AddStudent(new Student(1, "Asha", 80));

        Assert.ThrowsExactly<ArgumentException>(() => manager.AddStudent(new Student(1, "Bikash", 70)));
    }

    [TestMethod]
    public void MissingStudentReturnsNull()
    {
        GradeManager manager = new();

        Assert.IsNull(manager.FindStudentById(99));
    }

    [TestMethod]
    public void RemoveStudentReturnsCorrectResult()
    {
        GradeManager manager = new();
        manager.AddStudent(new Student(1, "Asha", 80));

        Assert.IsTrue(manager.RemoveStudentById(1));
        Assert.IsFalse(manager.RemoveStudentById(1));
    }

    [TestMethod]
    public void AverageOfEmptyManagerIsZero()
    {
        GradeManager manager = new();

        Assert.AreEqual(0, manager.CalculateAverageMarks(), 0.0001);
    }

    [TestMethod]
    public void AverageUsesAllStudents()
    {
        GradeManager manager = new();
        manager.AddStudent(new Student(1, "Asha", 80));
        manager.AddStudent(new Student(2, "Bikash", 60));

        Assert.AreEqual(70, manager.CalculateAverageMarks(), 0.0001);
    }

    [TestMethod]
    public void PassedAndFailedListsAreSeparated()
    {
        GradeManager manager = new();
        manager.AddStudent(new Student(1, "Asha", 80));
        manager.AddStudent(new Student(2, "Bikash", 40));

        Assert.AreEqual(1, manager.GetPassedStudents().Count);
        Assert.AreEqual(1, manager.GetFailedStudents().Count);
        Assert.AreEqual(1, manager.GetPassedStudents()[0].StudentId);
        Assert.AreEqual(2, manager.GetFailedStudents()[0].StudentId);
    }
}
