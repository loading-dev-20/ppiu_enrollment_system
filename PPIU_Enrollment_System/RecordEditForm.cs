using System.Diagnostics;

namespace PPIU_Enrollment_System;

internal enum FormFieldType
{
    Text,
    Multiline,
    Combo,
    CheckBox,
    Date,
    Time,
    Number,
    Password
}

internal sealed record FormChoice(object? Value, string Text)
{
    public override string ToString() => Text;
}

internal sealed record FormField(
    string Key,
    string Label,
    FormFieldType Type,
    bool Required = false,
    int MaxLength = 0,
    IReadOnlyList<FormChoice>? Choices = null,
    decimal Minimum = 0,
    decimal Maximum = 100,
    int DecimalPlaces = 0,
    string? Placeholder = null);

internal sealed partial class RecordEditForm : Form
{
    private readonly IReadOnlyList<FormField> fields;
    private readonly Func<IReadOnlyDictionary<string, object?>, Task<string?>> saveAsync;
    private readonly Dictionary<string, Control> controls = new();

    public RecordEditForm(
        string title,
        string subtitle,
        IReadOnlyList<FormField> fields,
        IReadOnlyDictionary<string, object?> values,
        Func<IReadOnlyDictionary<string, object?>, Task<string?>> saveAsync,
        string saveText = "Save")
    {
        this.fields = fields;
        this.saveAsync = saveAsync;

        InitializeComponent();

        Text = $"PPIU Enrollment System - {title}";
        lblTitle.Text = title;
        lblSubtitle.Text = subtitle;
        btnSave.Text = saveText;

        BuildFields(values);

        btnSave.Click += btnSave_Click;
        AcceptButton = btnSave;
        CancelButton = btnCancel;
    }

    private void BuildFields(IReadOnlyDictionary<string, object?> values)
    {
        var table = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White,
            ColumnCount = 2,
            Dock = DockStyle.Top,
            RowCount = fields.Count
        };

        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        for (var row = 0; row < fields.Count; row++)
        {
            var field = fields[row];
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var label = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.Gray,
                Margin = new Padding(3, 6, 10, 6),
                Text = field.Label,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var control = CreateFieldControl(field, values.TryGetValue(field.Key, out var value) ? value : null);
            controls[field.Key] = control;

            table.Controls.Add(label, 0, row);
            table.Controls.Add(control, 1, row);
        }

        panelFields.Controls.Add(table);
    }

    private static Control CreateFieldControl(FormField field, object? value)
    {
        switch (field.Type)
        {
            case FormFieldType.Multiline:
            {
                var textBox = new TextBox
                {
                    Anchor = AnchorStyles.Left | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 9F),
                    Margin = new Padding(3, 6, 10, 8),
                    MaxLength = field.MaxLength > 0 ? field.MaxLength : 32767,
                    Multiline = true,
                    Name = field.Key,
                    PlaceholderText = field.Placeholder ?? string.Empty,
                    ScrollBars = ScrollBars.Vertical,
                    Size = new Size(320, 70),
                    Text = value?.ToString() ?? string.Empty
                };
                return textBox;
            }
            case FormFieldType.Combo:
            {
                var combo = new ComboBox
                {
                    Anchor = AnchorStyles.Left | AnchorStyles.Right,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 9F),
                    FormattingEnabled = true,
                    Margin = new Padding(3, 6, 10, 6),
                    Name = field.Key,
                    Size = new Size(320, 28)
                };

                if (field.Choices is not null)
                {
                    foreach (var choice in field.Choices)
                        combo.Items.Add(choice);

                    var selected = field.Choices.FirstOrDefault(choice =>
                        Equals(choice.Value, value));

                    combo.SelectedItem = selected;
                    if (combo.SelectedItem is null && field.Choices.Count > 0)
                        combo.SelectedIndex = -1;
                }

                return combo;
            }
            case FormFieldType.CheckBox:
            {
                return new CheckBox
                {
                    AutoSize = true,
                    Checked = value is true,
                    Font = new Font("Segoe UI", 9F),
                    Margin = new Padding(3, 10, 10, 6),
                    Name = field.Key
                };
            }
            case FormFieldType.Date:
            {
                return new DateTimePicker
                {
                    Anchor = AnchorStyles.Left | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 9F),
                    Format = DateTimePickerFormat.Short,
                    Margin = new Padding(3, 6, 10, 6),
                    Name = field.Key,
                    Size = new Size(320, 28),
                    Value = value is DateTime date ? date : DateTime.Today
                };
            }
            case FormFieldType.Time:
            {
                return new DateTimePicker
                {
                    Anchor = AnchorStyles.Left | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 9F),
                    Format = DateTimePickerFormat.Time,
                    Margin = new Padding(3, 6, 10, 6),
                    Name = field.Key,
                    ShowUpDown = true,
                    Size = new Size(320, 28),
                    Value = value switch
                    {
                        DateTime time => time,
                        TimeSpan span => DateTime.Today.Add(span),
                        _ => DateTime.Today
                    }
                };
            }
            case FormFieldType.Number:
            {
                var initialValue = value switch
                {
                    decimal number => number,
                    int number => number,
                    long number => number,
                    double number => (decimal)number,
                    float number => (decimal)number,
                    _ => field.Minimum
                };

                return new NumericUpDown
                {
                    Anchor = AnchorStyles.Left | AnchorStyles.Right,
                    DecimalPlaces = field.DecimalPlaces,
                    Font = new Font("Segoe UI", 9F),
                    Margin = new Padding(3, 6, 10, 6),
                    Maximum = field.Maximum,
                    Minimum = field.Minimum,
                    Name = field.Key,
                    Size = new Size(320, 28),
                    Value = Math.Clamp(initialValue, field.Minimum, field.Maximum)
                };
            }
            case FormFieldType.Password:
            {
                return new TextBox
                {
                    Anchor = AnchorStyles.Left | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 9F),
                    Margin = new Padding(3, 6, 10, 6),
                    MaxLength = field.MaxLength > 0 ? field.MaxLength : 100,
                    Name = field.Key,
                    PlaceholderText = field.Placeholder ?? string.Empty,
                    Size = new Size(320, 27),
                    UseSystemPasswordChar = true
                };
            }
            default:
            {
                return new TextBox
                {
                    Anchor = AnchorStyles.Left | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 9F),
                    Margin = new Padding(3, 6, 10, 6),
                    MaxLength = field.MaxLength > 0 ? field.MaxLength : 32767,
                    Name = field.Key,
                    PlaceholderText = field.Placeholder ?? string.Empty,
                    Size = new Size(320, 27),
                    Text = value?.ToString() ?? string.Empty
                };
            }
        }
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        lblFormError.Visible = false;

        var result = new Dictionary<string, object?>();

        foreach (var field in fields)
        {
            var value = ReadControlValue(field);

            if (field.Required && IsEmpty(value))
            {
                ShowError($"{field.Label} is required.");
                controls[field.Key].Focus();
                return;
            }

            result[field.Key] = value;
        }

        SetBusy(true);

        try
        {
            var error = await saveAsync(result);

            if (!string.IsNullOrWhiteSpace(error))
            {
                ShowError(error);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowError("Unable to save the record. Please try again.");
        }
        finally
        {
            if (!IsDisposed)
                SetBusy(false);
        }
    }

    private object? ReadControlValue(FormField field)
    {
        var control = controls[field.Key];

        return field.Type switch
        {
            FormFieldType.Text => ((TextBox)control).Text.Trim(),
            FormFieldType.Multiline => ((TextBox)control).Text.Trim(),
            FormFieldType.Password => ((TextBox)control).Text,
            FormFieldType.Combo => (control as ComboBox)?.SelectedItem is FormChoice choice
                ? choice.Value
                : null,
            FormFieldType.CheckBox => ((CheckBox)control).Checked,
            FormFieldType.Date => ((DateTimePicker)control).Value.Date,
            FormFieldType.Time => ((DateTimePicker)control).Value,
            FormFieldType.Number => ((NumericUpDown)control).Value,
            _ => null
        };
    }

    private static bool IsEmpty(object? value)
    {
        return value switch
        {
            null => true,
            string text => string.IsNullOrWhiteSpace(text),
            _ => false
        };
    }

    private void ShowError(string message)
    {
        lblFormError.Text = message;
        lblFormError.Visible = true;
    }

    private void SetBusy(bool busy)
    {
        btnSave.Enabled = !busy;
        btnCancel.Enabled = !busy;
        btnSave.Text = busy ? "Saving..." : "Save";
        UseWaitCursor = busy;
    }
}
