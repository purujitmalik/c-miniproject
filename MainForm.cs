using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace StudentManagementSystem;

public class MainForm : Form
{
    private readonly BindingList<Student> students = new();

    private readonly DataGridView studentsGrid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoGenerateColumns = true,
        AllowUserToAddRows = false
    };

    private readonly TextBox idTextBox = new();
    private readonly TextBox nameTextBox = new();
    private readonly TextBox ageTextBox = new();
    private readonly TextBox departmentTextBox = new();
    private readonly TextBox mathTextBox = new();
    private readonly TextBox scienceTextBox = new();
    private readonly TextBox englishTextBox = new();
    private readonly TextBox totalFeesTextBox = new();
    private readonly TextBox paidFeesTextBox = new();
    private readonly ComboBox attendanceComboBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox searchTextBox = new();

    private readonly TextBox reportCardTextBox = new()
    {
        Multiline = true,
        ReadOnly = true,
        Dock = DockStyle.Fill,
        ScrollBars = ScrollBars.Vertical,
        Font = new Font("Consolas", 10)
    };

    public MainForm()
    {
        Text = "Student Management System";
        Width = 1100;
        Height = 680;
        StartPosition = FormStartPosition.CenterScreen;

        BuildLayout();
        attendanceComboBox.Items.AddRange(new object[] { "Present", "Absent" });
        attendanceComboBox.SelectedIndex = 0;
        studentsGrid.DataSource = students;
        studentsGrid.SelectionChanged += StudentsGrid_SelectionChanged;

        SeedSampleData();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1,
            Padding = new Padding(10)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));
        root.RowStyles[0] = new RowStyle(SizeType.Absolute, 280);
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Controls.Add(root);

        root.Controls.Add(BuildFormPanel(), 0, 0);
        root.Controls.Add(BuildActionPanel(), 0, 1);
        root.Controls.Add(BuildDataPanel(), 0, 2);
    }

    private Control BuildFormPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 8,
            Padding = new Padding(0, 0, 0, 10)
        };

        for (int i = 0; i < 4; i++)
        {
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        }

        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));

        panel.Controls.Add(new Label { Text = "Student ID", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 0);
        panel.Controls.Add(new Label { Text = "Name", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 1, 0);
        panel.Controls.Add(new Label { Text = "Age", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 2, 0);
        panel.Controls.Add(new Label { Text = "Department", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 3, 0);

        panel.Controls.Add(idTextBox, 0, 1);
        panel.Controls.Add(nameTextBox, 1, 1);
        panel.Controls.Add(ageTextBox, 2, 1);
        panel.Controls.Add(departmentTextBox, 3, 1);

        panel.Controls.Add(new Label { Text = "Math Marks", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 2);
        panel.Controls.Add(new Label { Text = "Science Marks", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 1, 2);
        panel.Controls.Add(new Label { Text = "English Marks", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 2, 2);

        panel.Controls.Add(mathTextBox, 0, 3);
        panel.Controls.Add(scienceTextBox, 1, 3);
        panel.Controls.Add(englishTextBox, 2, 3);

        panel.Controls.Add(new Label { Text = "Total Fees", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 4);
        panel.Controls.Add(new Label { Text = "Paid Fees", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 1, 4);
        panel.Controls.Add(new Label { Text = "Attendance", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 2, 4);

        panel.Controls.Add(totalFeesTextBox, 0, 5);
        panel.Controls.Add(paidFeesTextBox, 1, 5);
        panel.Controls.Add(attendanceComboBox, 2, 5);

        panel.Controls.Add(new Label { Text = "Search by Name", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 6);
        panel.Controls.Add(searchTextBox, 0, 7);
        panel.SetColumnSpan(searchTextBox, 4);

        searchTextBox.TextChanged += (_, _) => ApplySearchFilter();

        return panel;
    }

    private Control BuildActionPanel()
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = true
        };

        var addButton = new Button { Text = "Add", Width = 100 };
        var updateButton = new Button { Text = "Update", Width = 100 };
        var deleteButton = new Button { Text = "Delete", Width = 100 };
        var reportButton = new Button { Text = "Generate Report", Width = 140 };
        var exportTxtButton = new Button { Text = "Export TXT", Width = 110 };
        var exportPdfButton = new Button { Text = "Export PDF", Width = 110 };
        var clearButton = new Button { Text = "Clear", Width = 100 };

        addButton.Click += (_, _) => AddStudent();
        updateButton.Click += (_, _) => UpdateStudent();
        deleteButton.Click += (_, _) => DeleteStudent();
        reportButton.Click += (_, _) => GenerateReportCard();
        exportTxtButton.Click += (_, _) => ExportReportAsText();
        exportPdfButton.Click += (_, _) => ExportReportAsPdf();
        clearButton.Click += (_, _) => ClearInputs();

        panel.Controls.Add(addButton);
        panel.Controls.Add(updateButton);
        panel.Controls.Add(deleteButton);
        panel.Controls.Add(reportButton);
        panel.Controls.Add(exportTxtButton);
        panel.Controls.Add(exportPdfButton);
        panel.Controls.Add(clearButton);

        return panel;
    }

    private Control BuildDataPanel()
    {
        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 720
        };

        split.Panel1.Controls.Add(studentsGrid);

        var reportPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            Padding = new Padding(10, 0, 0, 0)
        };
        reportPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        reportPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        reportPanel.Controls.Add(new Label
        {
            Text = "Report Card",
            Dock = DockStyle.Fill,
            Font = new Font(Font, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        reportPanel.Controls.Add(reportCardTextBox, 0, 1);

        split.Panel2.Controls.Add(reportPanel);
        return split;
    }

    private void AddStudent()
    {
        if (!TryGetStudentFromInputs(out var newStudent))
        {
            return;
        }

        if (students.Any(s => s.Id == newStudent.Id))
        {
            ShowError("A student with this ID already exists.");
            return;
        }

        students.Add(newStudent);
        ApplySearchFilter();
        ClearInputs();
    }

    private void UpdateStudent()
    {
        if (!TryGetStudentFromInputs(out var editedStudent))
        {
            return;
        }

        var existingStudent = students.FirstOrDefault(s => s.Id == editedStudent.Id);
        if (existingStudent is null)
        {
            ShowError("Student ID not found. Select a row or enter a valid ID.");
            return;
        }

        existingStudent.Name = editedStudent.Name;
        existingStudent.Age = editedStudent.Age;
        existingStudent.Department = editedStudent.Department;
        existingStudent.MathMarks = editedStudent.MathMarks;
        existingStudent.ScienceMarks = editedStudent.ScienceMarks;
        existingStudent.EnglishMarks = editedStudent.EnglishMarks;
        existingStudent.TotalFees = editedStudent.TotalFees;
        existingStudent.PaidFees = editedStudent.PaidFees;
        existingStudent.AttendanceStatus = editedStudent.AttendanceStatus;

        ApplySearchFilter();
        studentsGrid.Refresh();
        DisplayReportCard(existingStudent);
    }

    private void DeleteStudent()
    {
        if (!int.TryParse(idTextBox.Text.Trim(), out var studentId))
        {
            ShowError("Enter a valid numeric Student ID to delete.");
            return;
        }

        var existingStudent = students.FirstOrDefault(s => s.Id == studentId);
        if (existingStudent is null)
        {
            ShowError("Student ID not found.");
            return;
        }

        students.Remove(existingStudent);
        ApplySearchFilter();
        ClearInputs();
    }

    private void GenerateReportCard()
    {
        var student = GetTargetStudent();
        if (student is null)
        {
            return;
        }

        DisplayReportCard(student);
    }

    private void ExportReportAsText()
    {
        var student = GetTargetStudent();
        if (student is null)
        {
            return;
        }

        using var saveDialog = new SaveFileDialog
        {
            Filter = "Text File (*.txt)|*.txt",
            FileName = $"{GetSafeFileName(student.Name)}_ReportCard.txt",
            Title = "Save Report Card as TXT"
        };

        if (saveDialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        File.WriteAllText(saveDialog.FileName, BuildReportCardText(student), Encoding.UTF8);
        MessageBox.Show("Report card exported as TXT successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ExportReportAsPdf()
    {
        var student = GetTargetStudent();
        if (student is null)
        {
            return;
        }

        using var saveDialog = new SaveFileDialog
        {
            Filter = "PDF File (*.pdf)|*.pdf",
            FileName = $"{GetSafeFileName(student.Name)}_ReportCard.pdf",
            Title = "Save Report Card as PDF"
        };

        if (saveDialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        var lines = BuildReportCardLines(student);
        WriteSimplePdf(saveDialog.FileName, lines);
        MessageBox.Show("Report card exported as PDF successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private bool TryGetStudentFromInputs(out Student student)
    {
        student = new Student();

        if (!int.TryParse(idTextBox.Text.Trim(), out var id))
        {
            ShowError("Student ID must be a number.");
            return false;
        }

        if (!int.TryParse(ageTextBox.Text.Trim(), out var age))
        {
            ShowError("Age must be a number.");
            return false;
        }

        if (!TryParseMarks(mathTextBox.Text, "Math", out var mathMarks) ||
            !TryParseMarks(scienceTextBox.Text, "Science", out var scienceMarks) ||
            !TryParseMarks(englishTextBox.Text, "English", out var englishMarks))
        {
            return false;
        }

        if (!TryParseAmount(totalFeesTextBox.Text, "Total fees", out var totalFees) ||
            !TryParseAmount(paidFeesTextBox.Text, "Paid fees", out var paidFees))
        {
            return false;
        }

        if (paidFees > totalFees)
        {
            ShowError("Paid fees cannot be greater than total fees.");
            return false;
        }

        var attendanceStatus = attendanceComboBox.SelectedItem?.ToString();
        if (attendanceStatus is not "Present" and not "Absent")
        {
            ShowError("Select attendance as Present or Absent.");
            return false;
        }

        var name = nameTextBox.Text.Trim();
        var department = departmentTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(department))
        {
            ShowError("Name and Department are required.");
            return false;
        }

        student = new Student
        {
            Id = id,
            Name = name,
            Age = age,
            Department = department,
            MathMarks = mathMarks,
            ScienceMarks = scienceMarks,
            EnglishMarks = englishMarks,
            TotalFees = totalFees,
            PaidFees = paidFees,
            AttendanceStatus = attendanceStatus
        };

        return true;
    }

    private bool TryParseAmount(string value, string fieldName, out decimal amount)
    {
        amount = 0;
        if (!decimal.TryParse(value.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out amount) &&
            !decimal.TryParse(value.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out amount))
        {
            ShowError($"{fieldName} must be a valid number.");
            return false;
        }

        if (amount < 0)
        {
            ShowError($"{fieldName} cannot be negative.");
            return false;
        }

        return true;
    }

    private bool TryParseMarks(string value, string subject, out int marks)
    {
        marks = 0;

        if (!int.TryParse(value.Trim(), out marks))
        {
            ShowError($"{subject} marks must be a number.");
            return false;
        }

        if (marks < 0 || marks > 100)
        {
            ShowError($"{subject} marks must be between 0 and 100.");
            return false;
        }

        return true;
    }

    private void StudentsGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (studentsGrid.CurrentRow?.DataBoundItem is not Student selected)
        {
            return;
        }

        idTextBox.Text = selected.Id.ToString();
        nameTextBox.Text = selected.Name;
        ageTextBox.Text = selected.Age.ToString();
        departmentTextBox.Text = selected.Department;
        mathTextBox.Text = selected.MathMarks.ToString();
        scienceTextBox.Text = selected.ScienceMarks.ToString();
        englishTextBox.Text = selected.EnglishMarks.ToString();
        totalFeesTextBox.Text = selected.TotalFees.ToString("0.##", CultureInfo.CurrentCulture);
        paidFeesTextBox.Text = selected.PaidFees.ToString("0.##", CultureInfo.CurrentCulture);
        attendanceComboBox.SelectedItem = selected.AttendanceStatus;

        DisplayReportCard(selected);
    }

    private void DisplayReportCard(Student student)
    {
        reportCardTextBox.Text = BuildReportCardText(student);
    }

    private string BuildReportCardText(Student student)
    {
        var lines = BuildReportCardLines(student);
        return string.Join(Environment.NewLine, lines);
    }

    private static List<string> BuildReportCardLines(Student student)
    {
        var lines = new List<string>
        {
            "----- Student Report Card -----",
            $"ID         : {student.Id}",
            $"Name       : {student.Name}",
            $"Age        : {student.Age}",
            $"Department : {student.Department}",
            string.Empty,
            $"Math       : {student.MathMarks}",
            $"Science    : {student.ScienceMarks}",
            $"English    : {student.EnglishMarks}",
            string.Empty,
            "----- Fees & Attendance -----",
            $"Total Fees : {student.TotalFees:0.##}",
            $"Paid Fees  : {student.PaidFees:0.##}",
            $"Due Fees   : {student.DueFees:0.##}",
            $"Attendance : {student.AttendanceStatus}",
            string.Empty,
            $"Total      : {student.TotalMarks}/300",
            $"Average    : {student.Percentage:F2}%",
            $"Grade      : {student.Grade}",
            $"Result     : {student.Result}"
        };

        return lines;
    }

    private Student? GetTargetStudent()
    {
        if (studentsGrid.CurrentRow?.DataBoundItem is Student selected)
        {
            return selected;
        }

        if (!int.TryParse(idTextBox.Text.Trim(), out var id))
        {
            ShowError("Select a student or enter a valid Student ID.");
            return null;
        }

        var student = students.FirstOrDefault(s => s.Id == id);
        if (student is null)
        {
            ShowError("Student ID not found.");
            return null;
        }

        return student;
    }

    private static string GetSafeFileName(string input)
    {
        var cleaned = Regex.Replace(input, "[^a-zA-Z0-9_-]+", "_").Trim('_');
        return string.IsNullOrWhiteSpace(cleaned) ? "Student" : cleaned;
    }

    private static void WriteSimplePdf(string filePath, List<string> lines)
    {
        var streamBuilder = new StringBuilder();
        streamBuilder.AppendLine("BT");
        streamBuilder.AppendLine("/F1 12 Tf");
        streamBuilder.AppendLine("50 800 Td");
        streamBuilder.AppendLine("16 TL");

        foreach (var line in lines)
        {
            streamBuilder.AppendLine($"({EscapePdfText(line)}) Tj");
            streamBuilder.AppendLine("T*");
        }

        streamBuilder.AppendLine("ET");
        var streamContent = streamBuilder.ToString();
        var streamLength = Encoding.ASCII.GetByteCount(streamContent);

        var pdfBuilder = new StringBuilder();
        var offsets = new List<int> { 0 };

        pdfBuilder.AppendLine("%PDF-1.4");

        AppendPdfObject(pdfBuilder, offsets, 1, "<< /Type /Catalog /Pages 2 0 R >>");
        AppendPdfObject(pdfBuilder, offsets, 2, "<< /Type /Pages /Kids [3 0 R] /Count 1 >>");
        AppendPdfObject(pdfBuilder, offsets, 3, "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>");
        AppendPdfObject(pdfBuilder, offsets, 4, "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>");
        AppendPdfObject(pdfBuilder, offsets, 5, $"<< /Length {streamLength} >>\nstream\n{streamContent}endstream");

        var xrefPosition = Encoding.ASCII.GetByteCount(pdfBuilder.ToString());
        pdfBuilder.AppendLine("xref");
        pdfBuilder.AppendLine("0 6");
        pdfBuilder.AppendLine("0000000000 65535 f ");

        for (int i = 1; i <= 5; i++)
        {
            pdfBuilder.AppendLine($"{offsets[i]:D10} 00000 n ");
        }

        pdfBuilder.AppendLine("trailer");
        pdfBuilder.AppendLine("<< /Size 6 /Root 1 0 R >>");
        pdfBuilder.AppendLine("startxref");
        pdfBuilder.AppendLine(xrefPosition.ToString());
        pdfBuilder.Append("%%EOF");

        File.WriteAllBytes(filePath, Encoding.ASCII.GetBytes(pdfBuilder.ToString()));
    }

    private static void AppendPdfObject(StringBuilder builder, List<int> offsets, int objectNumber, string body)
    {
        offsets.Add(Encoding.ASCII.GetByteCount(builder.ToString()));
        builder.AppendLine($"{objectNumber} 0 obj");
        builder.AppendLine(body);
        builder.AppendLine("endobj");
    }

    private static string EscapePdfText(string input)
    {
        return input
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("(", "\\(", StringComparison.Ordinal)
            .Replace(")", "\\)", StringComparison.Ordinal);
    }

    private void ApplySearchFilter()
    {
        var query = searchTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(query))
        {
            studentsGrid.DataSource = students;
            return;
        }

        var filtered = students
            .Where(s => s.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();

        studentsGrid.DataSource = new BindingList<Student>(filtered);
    }

    private void ClearInputs()
    {
        idTextBox.Clear();
        nameTextBox.Clear();
        ageTextBox.Clear();
        departmentTextBox.Clear();
        mathTextBox.Clear();
        scienceTextBox.Clear();
        englishTextBox.Clear();
        totalFeesTextBox.Clear();
        paidFeesTextBox.Clear();
        attendanceComboBox.SelectedIndex = 0;
        reportCardTextBox.Clear();
        studentsGrid.ClearSelection();
    }

    private void ShowError(string message)
    {
        MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void SeedSampleData()
    {
        students.Add(new Student
        {
            Id = 1,
            Name = "Aarav",
            Age = 20,
            Department = "Computer Science",
            MathMarks = 88,
            ScienceMarks = 91,
            EnglishMarks = 84,
            TotalFees = 50000,
            PaidFees = 35000,
            AttendanceStatus = "Present"
        });

        students.Add(new Student
        {
            Id = 2,
            Name = "Ananya",
            Age = 21,
            Department = "Mathematics",
            MathMarks = 95,
            ScienceMarks = 87,
            EnglishMarks = 90,
            TotalFees = 52000,
            PaidFees = 52000,
            AttendanceStatus = "Absent"
        });

        students.Add(new Student
        {
            Id = 3,
            Name = "Vihaan",
            Age = 19,
            Department = "Physics",
            MathMarks = 72,
            ScienceMarks = 78,
            EnglishMarks = 68,
            TotalFees = 49000,
            PaidFees = 26000,
            AttendanceStatus = "Present"
        });
    }
}
