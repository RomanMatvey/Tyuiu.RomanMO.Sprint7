namespace Tyuiu.RomanMO.Sprint7.Project.V6.Lib;

public static class ClinicService
{
    public static bool CheckRow(string[] row)
    {
        if (row.Length != 5) return false;
        foreach (string field in row)
        {
            if (field.Trim() == "" || field.Contains(';')) return false;
        }
        int days;
        return int.TryParse(row[4], out days) && days >= 0;
    }

    public static int Days(string[] row)
    {
        return Convert.ToInt32(row[4]);
    }

    public static List<string[]> Find(List<string[]> visits, string search, string specialty)
    {
        List<string[]> rows = new List<string[]>();
        search = search.Trim().ToLower();
        specialty = specialty.ToLower();

        foreach (string[] row in visits)
        {
            string text = string.Join(" ", row);
            if ((specialty == "" || row[3].ToLower() == specialty) && text.ToLower().Contains(search))
                rows.Add(row);
        }

        return rows;
    }

    public static void Sort(List<string[]> rows, int sort)
    {
        for (int i = 0; i < rows.Count - 1; i++)
        {
            for (int j = 0; j < rows.Count - 1 - i; j++)
            {
                if (ComesAfter(rows[j], rows[j + 1], sort))
                {
                    string[] row = rows[j];
                    rows[j] = rows[j + 1];
                    rows[j + 1] = row;
                }
            }
        }
    }

    private static bool ComesAfter(string[] first, string[] second, int sort)
    {
        if (sort == 1)
        {
            int specialtyOrder = string.Compare(first[3].ToLower(), second[3].ToLower());
            if (specialtyOrder != 0)
                return specialtyOrder > 0;
        }

        if (sort == 2)
        {
            double firstDays = Days(first);
            double secondDays = Days(second);
            if (firstDays != secondDays)
                return firstDays < secondDays;
        }

        return string.Compare(first[0], second[0], true) > 0;
    }

    public static List<string> Specialties(List<string[]> visits)
    {
        List<string> specialties = new List<string>();
        foreach (string[] row in visits)
        {
            string specialty = row[3];
            bool exists = false;
            foreach (string name in specialties)
            {
                if (name.ToLower() == specialty.ToLower())
                    exists = true;
            }
            if (!exists)
                specialties.Add(specialty);
        }
        return specialties;
    }

    public static double[] Statistics(List<string[]> visits)
    {
        if (visits.Count == 0)
            return new double[4];

        double sum = 0;
        double min = Days(visits[0]);
        double max = min;
        foreach (string[] row in visits)
        {
            double days = Days(row);
            sum += days;
            if (days < min)
                min = days;
            if (days > max)
                max = days;
        }
        return new double[] { sum, sum / visits.Count, min, max };
    }
}
