namespace Tyuiu.RomanMO.Sprint7.Project.V6;

internal class FormEdit_RMO : Form
{
    private readonly TextBox textBoxPatient_RMO = new TextBox() { Name = "textBoxPatient_RMO" };
    private readonly TextBox textBoxDoctor_RMO = new TextBox() { Name = "textBoxDoctor_RMO" };
    private readonly TextBox textBoxDiagnosis_RMO = new TextBox() { Name = "textBoxDiagnosis_RMO" };
    private readonly TextBox textBoxSpecialty_RMO = new TextBox() { Name = "textBoxSpecialty_RMO" };
    private readonly TextBox textBoxDays_RMO = new TextBox() { Name = "textBoxDays_RMO" };

    public string[] Row = new string[5];

    public FormEdit_RMO(string[] row, bool edit)
    {
        Name = "FormEdit_RMO";
        Text = "Новая запись";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(460, 225);
        MinimumSize = Size;
        string[] names = { "Patient", "Doctor", "Diagnosis", "Specialty", "Days" };
        string[] captions = { "ФИО пациента", "ФИО врача", "Диагноз", "Специализация", "Дней больничного" };
        TextBox[] fields = { textBoxPatient_RMO, textBoxDoctor_RMO, textBoxDiagnosis_RMO, textBoxSpecialty_RMO, textBoxDays_RMO };
        for (int i = 0; i < fields.Length; i++)
        {
            int y = 12 + i * 33;
            Label labelField_RMO = new Label
            {
                Name = "label" + names[i] + "_RMO", Text = captions[i], Location = new Point(14, y + 4), AutoSize = true
            };
            TextBox field = fields[i];
            field.Location = new Point(150, y);
            field.Width = 296;
            field.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(labelField_RMO);
            Controls.Add(field);
        }

        Button buttonSaveVisit_RMO = new Button
        {
            Name = "buttonSaveVisit_RMO", Text = "Сохранить", Location = new Point(259, 186), Size = new Size(90, 27),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right
        };
        Button buttonCancelVisit_RMO = new Button
        {
            Name = "buttonCancelVisit_RMO", Text = "Отмена", Location = new Point(356, 186), Size = new Size(90, 27),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right, DialogResult = DialogResult.Cancel
        };
        buttonSaveVisit_RMO.Click += ButtonSaveVisit_Click;
        Controls.Add(buttonSaveVisit_RMO);
        Controls.Add(buttonCancelVisit_RMO);
        AcceptButton = buttonSaveVisit_RMO;
        CancelButton = buttonCancelVisit_RMO;

        if (edit)
        {
            Text = "Редактирование записи";
            for (int i = 0; i < fields.Length; i++)
                fields[i].Text = row[i];
        }
    }

    private void ButtonSaveVisit_Click(object? sender, EventArgs e)
    {
        Row[0] = textBoxPatient_RMO.Text.Trim();
        Row[1] = textBoxDoctor_RMO.Text.Trim();
        Row[2] = textBoxDiagnosis_RMO.Text.Trim();
        Row[3] = textBoxSpecialty_RMO.Text.Trim();
        Row[4] = textBoxDays_RMO.Text.Trim();

        if (!Lib.ClinicService.CheckRow(Row))
        {
            MessageBox.Show(this, "Заполните все поля без точки с запятой. Число дней должно быть целым и неотрицательным.", Text);
            return;
        }
        DialogResult = DialogResult.OK;
    }
}
