using Tyuiu.RomanMO.Sprint7.Project.V6.Lib;

namespace Tyuiu.RomanMO.Sprint7.Project.V6.Test;

[TestClass]
public class ClinicTests
{
    [TestMethod]
    public void CheckFile()
    {
        List<string[]> visits = ClinicCsv.Load("Visits.csv");
        string[] wait = { "Орлов И. П.", "Иванова А. В.", "ОРВИ", "Терапевт", "5" };
        CollectionAssert.AreEqual(wait, visits[0]);
    }

    [TestMethod]
    public void CheckSearchAndSort()
    {
        List<string[]> visits = ClinicCsv.Load("Visits.csv");
        List<string[]> result = ClinicService.Find(visits, "ОВ", "Терапевт");
        ClinicService.Sort(result, 2);
        List<string[]> wait = new List<string[]> { visits[2], visits[0] };
        CollectionAssert.AreEqual(wait, result);
    }

    [TestMethod]
    public void CheckStatistics()
    {
        List<string[]> visits = ClinicCsv.Load("Visits.csv");
        double[] result = ClinicService.Statistics(visits);
        double[] wait = { 30, 6, 2, 10 };
        CollectionAssert.AreEqual(wait, result);
    }
}
