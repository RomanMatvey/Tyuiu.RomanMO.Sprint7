using Tyuiu.RomanMO.Sprint7.Project.V6.Lib;

namespace Tyuiu.RomanMO.Sprint7.Project.V6;

internal partial class FormClinic_RMO : Form
{
    private List<string[]> visits = new List<string[]>();
    private List<string[]> shownVisits = new List<string[]>();
    private bool unsaved;

    public FormClinic_RMO()
    {
        InitializeComponent();
        RefreshSpecialties();
    }

    private void OpenCsv_Click(object? sender, EventArgs e)
    {
        using (OpenFileDialog dialog_RMO = new OpenFileDialog())
        {
            dialog_RMO.Filter = "Файлы CSV (*.csv)|*.csv";
            if (dialog_RMO.ShowDialog(this) == DialogResult.OK && ConfirmChanges())
                LoadFile(dialog_RMO.FileName);
        }
    }

    private void LoadFile(string path)
    {
        try
        {
            visits = ClinicCsv.Load(path);
            unsaved = false;
            RefreshSpecialties();
        }
        catch (Exception error)
        {
            MessageBox.Show(this, error.Message, "Ошибка чтения CSV");
        }
    }

    private void SaveCsv_Click(object? sender, EventArgs e)
    {
        SaveFile();
    }

    private bool SaveFile()
    {
        using (SaveFileDialog dialog_RMO = new SaveFileDialog())
        {
            dialog_RMO.Filter = "Файлы CSV (*.csv)|*.csv";
            dialog_RMO.FileName = "Visits.csv";
            if (dialog_RMO.ShowDialog(this) != DialogResult.OK)
                return false;

            try
            {
                ClinicCsv.Save(dialog_RMO.FileName, visits);
                unsaved = false;
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Ошибка сохранения CSV");
                return false;
            }
        }
    }

    private bool ConfirmChanges()
    {
        if (!unsaved)
            return true;

        DialogResult answer = MessageBox.Show(this, "Сохранить изменения?", Text, MessageBoxButtons.YesNoCancel);
        if (answer == DialogResult.Yes)
            return SaveFile();
        return answer == DialogResult.No;
    }

    private void FormClinic_Closing(object? sender, FormClosingEventArgs e)
    {
        e.Cancel = !ConfirmChanges();
    }

    private void AddVisit_Click(object? sender, EventArgs e)
    {
        using (FormEdit_RMO formEdit_RMO = new FormEdit_RMO(new string[5], false))
        {
            if (formEdit_RMO.ShowDialog(this) != DialogResult.OK)
                return;
            visits.Add(formEdit_RMO.Row);
        }
        unsaved = true;
        RefreshSpecialties();
    }

    private void EditVisit_Click(object? sender, EventArgs e)
    {
        if (gridVisits_RMO.CurrentRow == null)
        {
            MessageBox.Show(this, "Выберите запись в таблице.", Text);
            return;
        }

        string[] selected = shownVisits[gridVisits_RMO.CurrentRow.Index];
        using (FormEdit_RMO formEdit_RMO = new FormEdit_RMO(selected, true))
        {
            if (formEdit_RMO.ShowDialog(this) != DialogResult.OK)
                return;
            visits[visits.IndexOf(selected)] = formEdit_RMO.Row;
        }
        unsaved = true;
        RefreshSpecialties();
    }

    private void GridVisits_DoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            EditVisit_Click(sender, e);
    }

    private void RefreshSpecialties()
    {
        string selection = comboBoxSpecialty_RMO.Text;
        comboBoxSpecialty_RMO.Items.Clear();
        comboBoxSpecialty_RMO.Items.Add("Все специальности");
        foreach (string specialty in ClinicService.Specialties(visits))
            comboBoxSpecialty_RMO.Items.Add(specialty);
        comboBoxSpecialty_RMO.SelectedIndex = Math.Max(0, comboBoxSpecialty_RMO.Items.IndexOf(selection));
    }

    private void FiltersChanged(object? sender, EventArgs e)
    {
        string specialty = "";
        if (comboBoxSpecialty_RMO.SelectedIndex > 0)
            specialty = comboBoxSpecialty_RMO.Text;

        shownVisits = ClinicService.Find(visits, textBoxSearch_RMO.Text, specialty);
        ClinicService.Sort(shownVisits, comboBoxSort_RMO.SelectedIndex);
        gridVisits_RMO.Rows.Clear();
        foreach (string[] row in shownVisits)
            gridVisits_RMO.Rows.Add(row[0], row[1], row[2], row[3], ClinicService.Days(row));

        double[] stats = ClinicService.Statistics(shownVisits);
        labelStatistics_RMO.Text = $"Записей: {shownVisits.Count}     Всего дней больничного: {stats[0]}\n"
            + $"Среднее: {stats[1]:N2}     Минимум: {stats[2]}     Максимум: {stats[3]}";

        chartDays_RMO.Series[0].Points.Clear();
        foreach (string name in ClinicService.Specialties(shownVisits))
        {
            List<string[]> group = ClinicService.Find(shownVisits, "", name);
            double total = ClinicService.Statistics(group)[0];
            chartDays_RMO.Series[0].Points.AddXY(name, total);
        }
    }

    private void Guide_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Откройте CSV или добавьте запись. Если больничного нет, укажите 0 дней.\n"
            + "Для редактирования выберите строку и нажмите «Редактировать».\n"
            + "Введите часть имени или диагноза в поле поиска. Выберите специализацию и сортировку.\nСтатистика и диаграмма показывают только найденные записи.\n"
            + "Кнопка «Сохранить» записывает весь список в CSV.", "Краткое руководство");
    }

    private void About_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Поликлиника\nСпринт 7, вариант 6\nРоман Матвей Олегович", "О программе");
    }
}
