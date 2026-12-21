using Microsoft.VisualStudio.TestTools.UnitTesting;
using SchoolManagement;

namespace SchoolManagement.Tests;

[TestClass]
public class SchoolManagementIntegrationTests
{
    [TestMethod]
    public void StudentsCanBeAddedGradedAveragedAndFilteredTogether()
    {
        GradeManager manager = new();
        manager.AddStudent(new Student(1, "Asha", 90));
        manager.AddStudent(new Student(2, "Bikash", 45));
        manager.AddStudent(new Student(3, "Chandra", 70));

        List<Student> students = manager.GetAllStudents();

        Assert.AreEqual(3, students.Count);
        Assert.AreEqual("A", students[0].CalculateGrade());
        Assert.AreEqual(68.333333, manager.CalculateAverageMarks(), 0.0001);
        Assert.AreEqual(2, manager.GetPassedStudents().Count);
        Assert.AreEqual(1, manager.GetFailedStudents().Count);
    }

    [TestMethod]
    public void RemovingStudentUpdatesAllManagerResults()
    {
        GradeManager manager = new();
        manager.AddStudent(new Student(1, "Asha", 90));
        manager.AddStudent(new Student(2, "Bikash", 40));

        bool removed = manager.RemoveStudentById(2);

        Assert.IsTrue(removed);
        Assert.AreEqual(1, manager.GetAllStudents().Count);
        Assert.AreEqual(90, manager.CalculateAverageMarks(), 0.0001);
        Assert.AreEqual(1, manager.GetPassedStudents().Count);
        Assert.AreEqual(0, manager.GetFailedStudents().Count);
    }
}
