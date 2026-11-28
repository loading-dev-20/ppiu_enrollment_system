using System.Runtime.InteropServices;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal enum AppTheme
{
    Light,
    Dark
}

internal static class ThemeManager
{
    private static readonly Color HeaderColor = Color.FromArgb(128, 0, 0);
    private static readonly Color SidebarColor = Color.FromArgb(32, 32, 36);
    private static readonly Color LightWindow = Color.FromArgb(245, 247, 250);
    private static readonly Color LightSurfaceAlt = Color.FromArgb(250, 250, 252);
    private static readonly Color LightInput = Color.WhiteSmoke;
    private static readonly Color LightPrimaryText = Color.FromArgb(30, 30, 30);
    private static readonly Color LightSecondaryText = Color.FromArgb(110, 110, 110);
    private static readonly Color LightError = Color.Firebrick;
    private static readonly Color LightSuccess = Color.FromArgb(22, 120, 60);
    private static readonly Color LightWarning = Color.FromArgb(190, 110, 20);
    private static readonly Color LightInfo = Color.FromArgb(30, 80, 160);

    private static readonly Color DarkWindow = Color.FromArgb(15, 16, 19);
    private static readonly Color DarkSurface = Color.FromArgb(25, 27, 31);
    private static readonly Color DarkSurfaceAlt = Color.FromArgb(32, 34, 40);
    private static readonly Color DarkInput = Color.FromArgb(29, 31, 36);
    private static readonly Color DarkPrimaryText = Color.FromArgb(242, 243, 245);
    private static readonly Color DarkSecondaryText = Color.FromArgb(174, 180, 191);
    private static readonly Color DarkError = Color.FromArgb(248, 113, 113);
    private static readonly Color DarkSuccess = Color.FromArgb(74, 222, 128);
    private static readonly Color DarkWarning = Color.FromArgb(251, 191, 36);
    private static readonly Color DarkInfo = Color.FromArgb(96, 165, 250);
    private static readonly Color DarkSelection = Color.FromArgb(59, 38, 40);
    private static readonly Color DarkGridHeader = Color.FromArgb(36, 38, 44);
    private static readonly Color DarkBorder = Color.FromArgb(52, 56, 65);
    private static readonly Color DarkAccent = Color.FromArgb(255, 138, 128);

    private static readonly HashSet<Form> AppliedForms = new();
    private static readonly HashSet<TabControl> StyledTabs = new();
    private static bool initialized;

    public static AppTheme Current { get; private set; } = AppTheme.Light;

    public static bool IsDark => Current == AppTheme.Dark;

    public static Color WindowBack => IsDark ? DarkWindow : LightWindow;
    public static Color Surface => IsDark ? DarkSurface : Color.White;
    public static Color SurfaceAlt => IsDark ? DarkSurfaceAlt : LightSurfaceAlt;
    public static Color InputBack => IsDark ? DarkInput : LightInput;
    public static Color TextPrimary => IsDark ? DarkPrimaryText : LightPrimaryText;
    public static Color TextSecondary => IsDark ? DarkSecondaryText : LightSecondaryText;
    public static Color ErrorColor => IsDark ? DarkError : LightError;
    public static Color SuccessColor => IsDark ? DarkSuccess : LightSuccess;
    public static Color WarningColor => IsDark ? DarkWarning : LightWarning;
    public static Color InfoColor => IsDark ? DarkInfo : LightInfo;
    public static Color AccentColor => IsDark ? DarkAccent : HeaderColor;
    public static Color BorderColor => IsDark ? DarkBorder : Color.FromArgb(225, 228, 233);
    public static Color GridBackground => Surface;
    public static Color GridHeaderBack => IsDark ? DarkGridHeader : LightWindow;
    public static Color GridAlternating => IsDark ? DarkSurfaceAlt : LightSurfaceAlt;
    public static Color GridSelection => IsDark ? DarkSelection : Color.FromArgb(255, 235, 235);

    public static void Initialize()
    {
        if (initialized)
            return;

        initialized = true;

        try
        {
            var settings = Database.GetAppSettingsAsync().GetAwaiter().GetResult();
            Current = string.Equals(settings.Theme, "Dark", StringComparison.OrdinalIgnoreCase)
                ? AppTheme.Dark
                : AppTheme.Light;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            Current = AppTheme.Light;
        }

        Application.Idle += (_, _) => ApplyToNewForms();
    }

    public static void SetTheme(AppTheme theme)
    {
        Current = theme;
        ApplyToOpenForms();
    }

    public static void ApplyToOpenForms()
    {
        foreach (Form form in Application.OpenForms.Cast<Form>().ToArray())
        {
            if (!form.IsDisposed)
                Apply(form);
        }
    }

    public static void Apply(Control root)
    {
        if (root.IsDisposed)
            return;

        root.SuspendLayout();

        try
        {
            ApplyRecursive(root);

            if (root is Form form)
                ApplyTitleBar(form);
        }
        finally
        {
            root.ResumeLayout(true);
            root.Invalidate(true);
        }
    }

    private static void ApplyToNewForms()
    {
        foreach (Form form in Application.OpenForms.Cast<Form>().ToArray())
        {
            if (AppliedForms.Contains(form))
                continue;

            AppliedForms.Add(form);
            form.FormClosed += (_, _) => AppliedForms.Remove(form);
            Apply(form);
        }
    }

    private static void ApplyRecursive(Control control)
    {
        var shell = IsShellContext(control);
        var sidebar = IsSidebarContext(control);

        switch (control)
        {
            case Form:
            case UserControl:
                control.BackColor = WindowBack;
                control.ForeColor = TextPrimary;
                break;

            case LinkLabel link:
                link.ForeColor = shell ? Color.White : TextPrimary;
                link.LinkColor = AccentColor;
                link.ActiveLinkColor = AccentColor;
                link.VisitedLinkColor = AccentColor;
                break;

            case Label label:
                ApplyLabel(label, shell, sidebar);
                break;

            case TabPage tabPage:
                tabPage.BackColor = Surface;
                tabPage.ForeColor = TextPrimary;
                tabPage.BorderStyle = BorderStyle.None;
                break;

            case Panel:
                if (!shell)
                    control.BackColor = MapPanelColor(control.BackColor);
                control.ForeColor = shell ? Color.White : TextPrimary;
                break;

            case TabControl tab:
                ApplyTabControl(tab);
                break;

            case DataGridView grid:
                ApplyGrid(grid);
                return;

            case TextBox textBox:
                textBox.BackColor = InputBack;
                textBox.ForeColor = TextPrimary;
                textBox.BorderStyle = BorderStyle.FixedSingle;
                break;

            case ComboBox combo:
                combo.BackColor = InputBack;
                combo.ForeColor = TextPrimary;
                combo.FlatStyle = FlatStyle.Flat;
                break;

            case NumericUpDown number:
                number.BackColor = InputBack;
                number.ForeColor = TextPrimary;
                number.BorderStyle = BorderStyle.FixedSingle;
                break;

            case DateTimePicker date:
                date.BackColor = InputBack;
                date.ForeColor = TextPrimary;
                date.CalendarForeColor = TextPrimary;
                date.CalendarMonthBackground = Surface;
                date.CalendarTitleBackColor = SurfaceAlt;
                date.CalendarTitleForeColor = TextPrimary;
                date.CalendarTrailingForeColor = TextSecondary;
                break;

            case CheckBox checkBox:
                checkBox.ForeColor = shell ? Color.White : TextPrimary;
                checkBox.BackColor = Color.Transparent;
                checkBox.FlatStyle = FlatStyle.Standard;
                checkBox.UseVisualStyleBackColor = true;
                break;

            case RadioButton radio:
                radio.ForeColor = shell ? Color.White : TextPrimary;
                radio.BackColor = Color.Transparent;
                radio.FlatStyle = FlatStyle.Standard;
                radio.UseVisualStyleBackColor = true;
                break;

            case Button button:
                ApplyButton(button, sidebar);
                break;

            case GroupBox group:
                group.BackColor = shell ? control.BackColor : Surface;
                group.ForeColor = shell ? Color.White : TextPrimary;
                break;

            default:
                if (shell)
                    control.ForeColor = Color.White;
                break;
        }

        foreach (Control child in control.Controls)
            ApplyRecursive(child);
    }

    private static void ApplyLabel(Label label, bool shell, bool sidebar)
    {
        if (shell)
        {
            var current = label.ForeColor;

            if (Is(current, Color.FromArgb(255, 220, 220)) ||
                Is(current, Color.FromArgb(230, 200, 200)) ||
                Is(current, Color.FromArgb(255, 235, 235)))
            {
                label.ForeColor = Color.FromArgb(255, 220, 220);
                return;
            }

            if (sidebar && !Is(current, Color.White))
            {
                label.ForeColor = Color.FromArgb(160, 164, 174);
                return;
            }

            label.ForeColor = Is(current, Color.Gray)
                ? Color.FromArgb(200, 190, 190)
                : Color.White;
            return;
        }

        label.ForeColor = MapTextColor(label.ForeColor);

        if (label.BackColor != Color.Transparent)
            label.BackColor = MapPanelColor(label.BackColor);
    }

    private static void ApplyButton(Button button, bool sidebar)
    {
        if (sidebar ||
            button.Name.StartsWith("btnSidebar", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var current = button.BackColor;
        var isPrimary = IsReddish(current) || Is(current, HeaderColor);

        button.FlatStyle = FlatStyle.Flat;
        button.UseVisualStyleBackColor = false;

        if (isPrimary)
        {
            button.BackColor = HeaderColor;
            button.ForeColor = Color.White;
            button.FlatAppearance.BorderColor = HeaderColor;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 0, 0);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(90, 0, 0);
        }
        else
        {
            button.BackColor = SurfaceAlt;
            button.ForeColor = AccentColor;
            button.FlatAppearance.BorderColor = AccentColor;
            button.FlatAppearance.MouseOverBackColor = Surface;
            button.FlatAppearance.MouseDownBackColor = IsDark
                ? Color.FromArgb(45, 47, 54)
                : Color.FromArgb(255, 235, 235);
        }

        button.FlatAppearance.BorderSize = 1;
    }

    private static void ApplyGrid(DataGridView grid)
    {
        grid.BackgroundColor = GridBackground;
        grid.GridColor = BorderColor;
        grid.EnableHeadersVisualStyles = false;

        grid.DefaultCellStyle.BackColor = Surface;
        grid.DefaultCellStyle.ForeColor = TextPrimary;
        grid.DefaultCellStyle.SelectionBackColor = GridSelection;
        grid.DefaultCellStyle.SelectionForeColor = TextPrimary;

        grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderBack;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = TextSecondary;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridHeaderBack;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextSecondary;

        grid.AlternatingRowsDefaultCellStyle.BackColor = GridAlternating;

        foreach (DataGridViewRow row in grid.Rows)
        {
            foreach (DataGridViewCell cell in row.Cells)
            {
                if (!cell.Style.ForeColor.IsEmpty)
                    cell.Style.ForeColor = MapTextColor(cell.Style.ForeColor);
            }
        }

        grid.Invalidate();
    }

    private static void ApplyTabControl(TabControl tab)
    {
        tab.BackColor = Surface;
        tab.ForeColor = TextPrimary;
        tab.Appearance = TabAppearance.FlatButtons;
        tab.DrawMode = TabDrawMode.OwnerDrawFixed;

        if (StyledTabs.Add(tab))
            tab.DrawItem += DrawTab;

        tab.Invalidate();
    }

    private static void DrawTab(object? sender, DrawItemEventArgs e)
    {
        if (sender is not TabControl tab || e.Index < 0 || e.Index >= tab.TabPages.Count)
            return;

        var page = tab.TabPages[e.Index];
        var selected = e.Index == tab.SelectedIndex;
        var backColor = selected ? SurfaceAlt : Surface;
        var foreColor = selected ? TextPrimary : TextSecondary;

        using (var brush = new SolidBrush(backColor))
            e.Graphics.FillRectangle(brush, e.Bounds);

        TextRenderer.DrawText(
            e.Graphics,
            page.Text,
            e.Font ?? tab.Font,
            e.Bounds,
            foreColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }

    private static bool IsShellContext(Control control)
    {
        var current = control;

        while (current is not null)
        {
            if (current.Name is "headerPanel" or "sidebarPanel" or "leftPanel" or "panelHeader")
                return true;

            if (current is Panel &&
                (Is(current.BackColor, HeaderColor) || Is(current.BackColor, SidebarColor)))
            {
                return true;
            }

            current = current.Parent;
        }

        return false;
    }

    private static bool IsSidebarContext(Control control)
    {
        var current = control;

        while (current is not null)
        {
            if (current.Name == "sidebarPanel")
                return true;

            if (current is Panel && Is(current.BackColor, SidebarColor))
                return true;

            current = current.Parent;
        }

        return false;
    }

    private static Color MapPanelColor(Color current)
    {
        if (Is(current, Color.Transparent) ||
            Is(current, HeaderColor) ||
            Is(current, SidebarColor))
        {
            return current;
        }

        if (Is(current, Color.White) || Is(current, DarkSurface))
            return Surface;

        if (Is(current, Color.WhiteSmoke) || Is(current, DarkInput))
            return InputBack;

        if (Is(current, LightWindow) || Is(current, DarkWindow))
            return WindowBack;

        if (Is(current, LightSurfaceAlt) || Is(current, DarkSurfaceAlt))
            return SurfaceAlt;

        if (Is(current, DarkGridHeader) || Is(current, LightWindow))
            return Surface;

        return current.GetBrightness() > 0.82f ? Surface : Surface;
    }

    private static Color MapTextColor(Color current)
    {
        if (Is(current, LightError) || Is(current, DarkError))
            return ErrorColor;

        if (Is(current, LightSuccess) || Is(current, DarkSuccess))
            return SuccessColor;

        if (Is(current, LightWarning) || Is(current, DarkWarning))
            return WarningColor;

        if (Is(current, LightInfo) || Is(current, DarkInfo))
            return InfoColor;

        if (Is(current, HeaderColor) || Is(current, DarkAccent))
            return AccentColor;

        if (Is(current, Color.White) ||
            Is(current, LightPrimaryText) ||
            Is(current, DarkPrimaryText) ||
            Is(current, Color.FromArgb(40, 40, 40)) ||
            Is(current, Color.FromArgb(60, 60, 60)) ||
            Is(current, Color.FromArgb(70, 70, 70)) ||
            Is(current, Color.FromArgb(80, 80, 80)))
        {
            return TextPrimary;
        }

        if (Is(current, Color.Gray) ||
            Is(current, LightSecondaryText) ||
            Is(current, DarkSecondaryText) ||
            Is(current, Color.FromArgb(90, 90, 90)) ||
            Is(current, Color.FromArgb(100, 100, 100)) ||
            Is(current, Color.FromArgb(120, 120, 120)))
        {
            return TextSecondary;
        }

        return current.GetBrightness() < 0.45f ? TextPrimary : TextSecondary;
    }

    private static bool IsReddish(Color color) =>
        color.R >= 120 &&
        color.R > color.G + 55 &&
        color.R > color.B + 55;

    private static bool Is(Color left, Color right) =>
        left.ToArgb() == right.ToArgb();

    private static void ApplyTitleBar(Form form)
    {
        if (!form.IsHandleCreated)
            return;

        try
        {
            var dark = IsDark ? 1 : 0;
            DwmSetWindowAttribute(form.Handle, 20, ref dark, sizeof(int));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(
        IntPtr hwnd,
        int attribute,
        ref int value,
        int size);
}
