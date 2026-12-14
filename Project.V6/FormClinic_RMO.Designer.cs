using System.ComponentModel;
using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.RomanMO.Sprint7.Project.V6;

partial class FormClinic_RMO
{
    private readonly Container components = new Container();
    private readonly TextBox textBoxSearch_RMO = new TextBox();
    private readonly ComboBox comboBoxSpecialty_RMO = new ComboBox();
    private readonly ComboBox comboBoxSort_RMO = new ComboBox();
    private readonly DataGridView gridVisits_RMO = new DataGridView();
    private readonly Label labelStatistics_RMO = new Label();
    private readonly Chart chartDays_RMO = new Chart();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        Name = "FormClinic_RMO";
        Text = "Поликлиника";
        ClientSize = new Size(1020, 600);
        MinimumSize = new Size(800, 490);
        StartPosition = FormStartPosition.CenterScreen;

        MenuStrip menuClinic_RMO = new MenuStrip { Name = "menuClinic_RMO" };
        ToolStripMenuItem menuFile_RMO = new ToolStripMenuItem("Файл") { Name = "menuFile_RMO" };
        ToolStripMenuItem menuOpenCsv_RMO = new ToolStripMenuItem("Открыть CSV") { Name = "menuOpenCsv_RMO" };
        ToolStripMenuItem menuSaveCsv_RMO = new ToolStripMenuItem("Сохранить") { Name = "menuSaveCsv_RMO" };
        ToolStripMenuItem menuHelp_RMO = new ToolStripMenuItem("Справка") { Name = "menuHelp_RMO" };
        ToolStripMenuItem menuGuide_RMO = new ToolStripMenuItem("Руководство") { Name = "menuGuide_RMO" };
        ToolStripMenuItem menuAbout_RMO = new ToolStripMenuItem("О программе") { Name = "menuAbout_RMO" };
        menuFile_RMO.DropDownItems.Add(menuOpenCsv_RMO);
        menuFile_RMO.DropDownItems.Add(menuSaveCsv_RMO);
        menuHelp_RMO.DropDownItems.Add(menuGuide_RMO);
        menuHelp_RMO.DropDownItems.Add(menuAbout_RMO);
        menuClinic_RMO.Items.Add(menuFile_RMO);
        menuClinic_RMO.Items.Add(menuHelp_RMO);
        MainMenuStrip = menuClinic_RMO;

        Panel panelCommands_RMO = new Panel { Name = "panelCommands_RMO", Dock = DockStyle.Top, Height = 40 };
        Button buttonOpenCsv_RMO = new Button { Name = "buttonOpenCsv_RMO", Text = "Открыть CSV", Location = new Point(8, 8), Width = 105 };
        Button buttonSaveCsv_RMO = new Button { Name = "buttonSaveCsv_RMO", Text = "Сохранить", Location = new Point(120, 8), Width = 105 };
        Button buttonAddVisit_RMO = new Button { Name = "buttonAddVisit_RMO", Text = "Добавить", Location = new Point(232, 8), Width = 105 };
        Button buttonEditVisit_RMO = new Button { Name = "buttonEditVisit_RMO", Text = "Редактировать", Location = new Point(344, 8), Width = 105 };
        panelCommands_RMO.Controls.Add(buttonOpenCsv_RMO);
        panelCommands_RMO.Controls.Add(buttonSaveCsv_RMO);
        panelCommands_RMO.Controls.Add(buttonAddVisit_RMO);
        panelCommands_RMO.Controls.Add(buttonEditVisit_RMO);

        Panel panelFilters_RMO = new Panel { Name = "panelFilters_RMO", Dock = DockStyle.Left, Width = 185 };
        Label labelSearch_RMO = new Label { Name = "labelSearch_RMO", Text = "Поиск", Location = new Point(8, 10), AutoSize = true };
        Label labelSpecialty_RMO = new Label { Name = "labelSpecialty_RMO", Text = "Специализация", Location = new Point(8, 65), AutoSize = true };
        Label labelSort_RMO = new Label { Name = "labelSort_RMO", Text = "Сортировка", Location = new Point(8, 120), AutoSize = true };
        textBoxSearch_RMO.Name = "textBoxSearch_RMO";
        textBoxSearch_RMO.Location = new Point(8, 30);
        textBoxSearch_RMO.Width = 165;
        comboBoxSpecialty_RMO.Name = "comboBoxSpecialty_RMO";
        comboBoxSpecialty_RMO.Location = new Point(8, 85);
        comboBoxSpecialty_RMO.Width = 165;
        comboBoxSpecialty_RMO.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxSort_RMO.Name = "comboBoxSort_RMO";
        comboBoxSort_RMO.Location = new Point(8, 140);
        comboBoxSort_RMO.Width = 165;
        comboBoxSort_RMO.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxSort_RMO.Items.AddRange(new string[] { "По пациенту", "По специализации", "По числу дней ↓" });
        comboBoxSort_RMO.SelectedIndex = 0;
        panelFilters_RMO.Controls.Add(labelSearch_RMO);
        panelFilters_RMO.Controls.Add(textBoxSearch_RMO);
        panelFilters_RMO.Controls.Add(labelSpecialty_RMO);
        panelFilters_RMO.Controls.Add(comboBoxSpecialty_RMO);
        panelFilters_RMO.Controls.Add(labelSort_RMO);
        panelFilters_RMO.Controls.Add(comboBoxSort_RMO);

        gridVisits_RMO.Name = "gridVisits_RMO";
        gridVisits_RMO.Dock = DockStyle.Fill;
        gridVisits_RMO.ReadOnly = true;
        gridVisits_RMO.AllowUserToAddRows = false;
        gridVisits_RMO.AllowUserToDeleteRows = false;
        gridVisits_RMO.MultiSelect = false;
        gridVisits_RMO.RowHeadersVisible = false;
        gridVisits_RMO.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridVisits_RMO.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridVisits_RMO.Columns.Add("columnPatient_RMO", "ФИО пациента");
        gridVisits_RMO.Columns.Add("columnDoctor_RMO", "ФИО врача");
        gridVisits_RMO.Columns.Add("columnDiagnosis_RMO", "Диагноз");
        gridVisits_RMO.Columns.Add("columnSpecialty_RMO", "Специализация");
        gridVisits_RMO.Columns.Add("columnDays_RMO", "Дней больничного");
        foreach (DataGridViewColumn column in gridVisits_RMO.Columns)
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
        gridVisits_RMO.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

        labelStatistics_RMO.Name = "labelStatistics_RMO";
        labelStatistics_RMO.Dock = DockStyle.Bottom;
        labelStatistics_RMO.Height = 45;
        labelStatistics_RMO.TextAlign = ContentAlignment.MiddleLeft;

        chartDays_RMO.Name = "chartDays_RMO";
        chartDays_RMO.Dock = DockStyle.Bottom;
        chartDays_RMO.Height = 190;
        ChartArea chartAreaDays_RMO = new ChartArea("chartAreaDays_RMO");
        chartAreaDays_RMO.AxisX.Interval = 1;
        chartAreaDays_RMO.AxisY.Title = "Дни";
        chartDays_RMO.ChartAreas.Add(chartAreaDays_RMO);
        chartDays_RMO.Titles.Add(new Title("Дни нетрудоспособности по специализациям") { Name = "titleDays_RMO" });
        Series seriesDays_RMO = new Series("seriesDays_RMO");
        seriesDays_RMO.ChartType = SeriesChartType.Column;
        seriesDays_RMO.ChartArea = chartAreaDays_RMO.Name;
        seriesDays_RMO.XValueType = ChartValueType.String;
        seriesDays_RMO.IsXValueIndexed = true;
        chartDays_RMO.Series.Add(seriesDays_RMO);

        Panel panelResults_RMO = new Panel { Name = "panelResults_RMO", Dock = DockStyle.Fill };
        panelResults_RMO.Controls.Add(gridVisits_RMO);
        panelResults_RMO.Controls.Add(labelStatistics_RMO);
        panelResults_RMO.Controls.Add(chartDays_RMO);
        Panel panelMain_RMO = new Panel { Name = "panelMain_RMO", Dock = DockStyle.Fill };
        panelMain_RMO.Controls.Add(panelResults_RMO);
        panelMain_RMO.Controls.Add(panelFilters_RMO);
        Controls.Add(panelMain_RMO);
        Controls.Add(panelCommands_RMO);
        Controls.Add(menuClinic_RMO);

        ToolTip toolTipActions_RMO = new ToolTip(components);
        toolTipActions_RMO.SetToolTip(buttonOpenCsv_RMO, "Открыть файл с записями приёмов");
        toolTipActions_RMO.SetToolTip(buttonSaveCsv_RMO, "Сохранить все записи в CSV");
        toolTipActions_RMO.SetToolTip(buttonAddVisit_RMO, "Добавить запись");
        toolTipActions_RMO.SetToolTip(buttonEditVisit_RMO, "Изменить выбранную строку");
        toolTipActions_RMO.SetToolTip(textBoxSearch_RMO, "Поиск по части ФИО, диагноза или специализации");
        toolTipActions_RMO.SetToolTip(comboBoxSpecialty_RMO, "Показать записи по специализации врача");
        toolTipActions_RMO.SetToolTip(gridVisits_RMO, "Дважды щёлкните строку для редактирования");
        toolTipActions_RMO.SetToolTip(comboBoxSort_RMO, "Изменить порядок строк");

        menuOpenCsv_RMO.Click += OpenCsv_Click;
        menuSaveCsv_RMO.Click += SaveCsv_Click;
        menuGuide_RMO.Click += Guide_Click;
        menuAbout_RMO.Click += About_Click;
        buttonOpenCsv_RMO.Click += OpenCsv_Click;
        buttonSaveCsv_RMO.Click += SaveCsv_Click;
        buttonAddVisit_RMO.Click += AddVisit_Click;
        buttonEditVisit_RMO.Click += EditVisit_Click;
        textBoxSearch_RMO.TextChanged += FiltersChanged;
        comboBoxSpecialty_RMO.SelectedIndexChanged += FiltersChanged;
        comboBoxSort_RMO.SelectedIndexChanged += FiltersChanged;
        gridVisits_RMO.CellDoubleClick += GridVisits_DoubleClick;
        FormClosing += FormClinic_Closing;
    }
}
