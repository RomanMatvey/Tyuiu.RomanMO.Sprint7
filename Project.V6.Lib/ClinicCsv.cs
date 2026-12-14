namespace Tyuiu.RomanMO.Sprint7.Project.V6.Lib;

public static class ClinicCsv
{
    private const string header = "ФИО пациента;ФИО врача;Диагноз;Специализация;Дней больничного";

    public static List<string[]> Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        if (lines.Length == 0 || lines[0] != header)
            throw new FormatException("Проверьте заголовок файла.");

        List<string[]> visits = new List<string[]>();
        for (int i = 1; i < lines.Length; i++)
        {
            if (lines[i].Trim() == "") continue;
            string[] row = lines[i].Split(';');
            if (!ClinicService.CheckRow(row))
                throw new FormatException("Ошибка в строке " + (i + 1));
            visits.Add(row);
        }
        return visits;
    }

    public static void Save(string path, List<string[]> visits)
    {
        string[] lines = new string[visits.Count + 1];
        lines[0] = header;
        for (int i = 0; i < visits.Count; i++)
            lines[i + 1] = string.Join(";", visits[i]);
        File.WriteAllLines(path, lines);
    }
}
