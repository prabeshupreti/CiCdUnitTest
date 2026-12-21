using Microsoft.VisualStudio.TestTools.UnitTesting;
using SchoolManagement;

namespace SchoolManagement.Tests;

[TestClass]
public class StudentTests
{
    [TestMethod]
    public void MarksOfEightyProduceGradeA()
    {
        Student student = new(1, "Asha", 80);

        Assert.AreEqual("A", student.CalculateGrade());
    }

    [TestMethod]
    public void MarksOfSeventyProduceGradeB()
    {
        Student student = new(1, "Asha", 70);

        Assert.AreEqual("B", student.CalculateGrade());
    }

    [TestMethod]
    public void MarksOfSixtyProduceGradeC()
    {
        Student student = new(1, "Asha", 60);

        Assert.AreEqual("C", student.CalculateGrade());
    }

    [TestMethod]
    public void MarksOfFiftyProduceGradeDAndPass()
    {
        Student student = new(1, "Asha", 50);

        Assert.AreEqual("D", student.CalculateGrade());
        Assert.IsTrue(student.HasPassed());
    }

    [TestMethod]
    public void MarksBelowFiftyProduceGradeFAndFail()
    {
        Student student = new(1, "Asha", 49.99);

        Assert.AreEqual("F", student.CalculateGrade());
        Assert.IsFalse(student.HasPassed());
    }

    [TestMethod]
    public void MarksOutsideValidRangeThrowException()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Student(1, "Asha", -1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Student(1, "Asha", 101));
    }
}
