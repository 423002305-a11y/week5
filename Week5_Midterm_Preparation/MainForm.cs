using Microsoft.Data.SqlClient;
using System.Data;

namespace Week4_StudentRecords;

public sealed class MainForm : Form
{
    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=Week4StudentsDb;Integrated Security=True;TrustServerCertificate=True;";

    private readonly StudentRepository _repository = new(ConnectionString);
    private readonly TextBox txtFullName = new();
    private readonly TextBox txtCourse = new();
    private readonly TextBox txtYearLevel = new();
    private readonly DataGridView dgvStudents = new();
    private readonly Label lblStatus = new();
    private readonly Button btnAdd = new();
    private readonly Button btnUpdate = new();
    private readonly Button btnDelete = new();
    private readonly Button btnClear = new();

    public MainForm()
    {
        Text = "Student Records Management System";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(850, 600);
        MinimumSize = new Size(760, 540);
        Font = new Font("Segoe UI", 10);
        BuildInterface();
        Load += (_, _) => LoadStudents();
    }

    private void BuildInterface()
    {
        var title = new Label
        {
            Text = "Student Records Management",
            Font = new Font("Segoe UI", 19, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(25, 20)
        };
        Controls.Add(title);

        AddLabel("Full name:", 30, 85);
        txtFullName.Name = "txtFullName";
        txtFullName.SetBounds(145, 80, 260, 30);
        txtFullName.MaxLength = 100;
        txtFullName.TabIndex = 0;
        Controls.Add(txtFullName);

        AddLabel("Course:", 435, 85);
        txtCourse.Name = "txtCourse";
        txtCourse.SetBounds(520, 80, 270, 30);
        txtCourse.MaxLength = 20;
        txtCourse.TabIndex = 1;
        Controls.Add(txtCourse);

        AddLabel("Year level (1–4):", 30, 130);
        txtYearLevel.Name = "txtYearLevel";
        txtYearLevel.SetBounds(175, 125, 100, 30);
        txtYearLevel.MaxLength = 2;
        txtYearLevel.TabIndex = 2;
        Controls.Add(txtYearLevel);

        ConfigureButton(btnAdd, "Add", 30, 180, 100, 38, 3, (_, _) => AddStudent());
        ConfigureButton(btnUpdate, "Update", 145, 180, 110, 38, 4, (_, _) => UpdateStudent());
        ConfigureButton(btnDelete, "Delete", 270, 180, 100, 38, 5, (_, _) => DeleteStudent());
        ConfigureButton(btnClear, "Clear", 385, 180, 100, 38, 6, (_, _) => ClearInputs());

        dgvStudents.Name = "dgvStudents";
        dgvStudents.SetBounds(30, 245, 760, 270);
        dgvStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvStudents.ReadOnly = true;
        dgvStudents.AllowUserToAddRows = false;
        dgvStudents.AllowUserToDeleteRows = false;
        dgvStudents.MultiSelect = false;
        dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvStudents.RowHeadersVisible = false;
        dgvStudents.SelectionChanged += (_, _) => CopySelectedStudentToInputs();
        Controls.Add(dgvStudents);

        lblStatus.Name = "lblStatus";
        lblStatus.Text = "Ready.";
        lblStatus.SetBounds(30, 535, 760, 30);
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        Controls.Add(lblStatus);
    }

    private void AddLabel(string text, int x, int y)
    {
        Controls.Add(new Label { Text = text, AutoSize = true, Location = new Point(x, y + 5) });
    }

    private void ConfigureButton(Button button, string text, int x, int y, int width, int height,
        int tabIndex, EventHandler handler)
    {
        button.Name = "btn" + text;
        button.Text = text;
        button.SetBounds(x, y, width, height);
        button.TabIndex = tabIndex;
        button.Click += handler;
        Controls.Add(button);
    }

    private bool TryReadInputs(out Student student)
    {
        student = new Student();
        string fullName = txtFullName.Text.Trim();
        string course = txtCourse.Text.Trim();
        string yearText = txtYearLevel.Text.Trim();

        if (string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(course) ||
            string.IsNullOrWhiteSpace(yearText))
        {
            ShowValidation("Please complete all fields.");
            return false;
        }

        if (fullName.Length > 100 || course.Length > 20)
        {
            ShowValidation("Full name must be 100 characters or fewer and course 20 or fewer.");
            return false;
        }

        if (!int.TryParse(yearText, out int yearLevel))
        {
            ShowValidation("Year level must be a whole number from 1 to 4.");
            return false;
        }

        if (yearLevel < 1 || yearLevel > 4)
        {
            ShowValidation("Year level must be between 1 and 4.");
            return false;
        }

        student.FullName = fullName;
        student.Course = course;
        student.YearLevel = yearLevel;
        return true;
    }

    private int? SelectedStudentId()
    {
        if (dgvStudents.SelectedRows.Count > 0 &&
            dgvStudents.SelectedRows[0].Cells["StudentId"].Value is int id)
            return id;
        return null;
    }

    private void AddStudent()
    {
        if (!TryReadInputs(out Student student)) return;
        try
        {
            int affected = _repository.Add(student);
            if (affected == 1)
            {
                LoadStudents();
                ClearInputs();
                lblStatus.Text = "Student added successfully.";
            }
            else lblStatus.Text = "No record was added.";
        }
        catch (SqlException)
        {
            ShowDatabaseError();
        }
    }

    private void UpdateStudent()
    {
        int? id = SelectedStudentId();
        if (id is null)
        {
            ShowValidation("Select a student record to update.");
            return;
        }
        if (!TryReadInputs(out Student student)) return;
        student.StudentId = id.Value;

        try
        {
            int affected = _repository.Update(student);
            LoadStudents();
            lblStatus.Text = affected == 1 ? "Student updated successfully." : "No matching student was updated.";
        }
        catch (SqlException)
        {
            ShowDatabaseError();
        }
    }

    private void DeleteStudent()
    {
        int? id = SelectedStudentId();
        if (id is null)
        {
            ShowValidation("Select a student record to delete.");
            return;
        }

        DialogResult answer = MessageBox.Show(
            "Delete the selected student record?",
            "Confirm deletion",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (answer != DialogResult.Yes)
        {
            lblStatus.Text = "Deletion cancelled.";
            return;
        }

        try
        {
            int affected = _repository.Delete(id.Value);
            LoadStudents();
            ClearInputs();
            lblStatus.Text = affected == 1 ? "Student deleted successfully." : "No matching student was deleted.";
        }
        catch (SqlException)
        {
            ShowDatabaseError();
        }
    }

    private void LoadStudents()
    {
        try
        {
            dgvStudents.DataSource = _repository.GetAll();
            lblStatus.Text = $"Records loaded: {dgvStudents.Rows.Count}";
        }
        catch (SqlException)
        {
            ShowDatabaseError();
        }
    }

    private void CopySelectedStudentToInputs()
    {
        if (dgvStudents.SelectedRows.Count > 0 &&
            dgvStudents.SelectedRows[0].DataBoundItem is Student student)
        {
            txtFullName.Text = student.FullName;
            txtCourse.Text = student.Course;
            txtYearLevel.Text = student.YearLevel.ToString();
        }
    }

    private void ClearInputs()
    {
        txtFullName.Clear();
        txtCourse.Clear();
        txtYearLevel.Clear();
        dgvStudents.ClearSelection();
        txtFullName.Focus();
    }

    private void ShowValidation(string message)
    {
        MessageBox.Show(message, "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Information);
        lblStatus.Text = message;
    }

    private void ShowDatabaseError()
    {
        MessageBox.Show(
            "The database could not complete the request. Check that SQL Server LocalDB is installed, the database setup script has been run, and the connection is available.",
            "Database error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
        lblStatus.Text = "Database operation failed. Check database setup and connection.";
    }
}
