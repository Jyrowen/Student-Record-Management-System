using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        private readonly StudentRepository repository =
            new StudentRepository();

        private int selectedId = -1;

        private string signedInUsername = string.Empty;

        public Form1(string username) : this()
        {
            signedInUsername = username;

            Text = "Student Record Management System"
                + " | Signed in: " + signedInUsername;
        }

        public Form1()
        {
            InitializeComponent();

            dgvStudents.SelectionChanged +=
                dgvStudents_SelectionChanged;

            Shown += (sender, e) =>
            {
                ExecuteDatabaseAction(() =>
                {
                    repository.TestConnection();
                    RefreshRecords();
                    SetStatus("Database connected successfully.");
                });
            };

            InitializeFileFeatures();
        }

        private bool ValidateInput(out int year)
        {
            year = 0;

            string name = txtName.Text.Trim();
            string course = txtCourse.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowWarning("Please enter the full name.");
                txtName.Focus();
                return false;
            }

            if (name.Length > 100)
            {
                ShowWarning(
                    "Full name must not exceed 100 characters.");
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(course))
            {
                ShowWarning("Please enter the course.");
                txtCourse.Focus();
                return false;
            }

            if (course.Length > 20)
            {
                ShowWarning(
                    "Course must not exceed 20 characters.");
                txtCourse.Focus();
                return false;
            }

            if (!int.TryParse(txtYear.Text.Trim(), out year)
                || year < 1 || year > 4)
            {
                ShowWarning(
                    "Please enter a valid year level from 1 to 4.");
                txtYear.Focus();
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out int year))
                return;

            ExecuteDatabaseAction(() =>
            {
                var student = new Student(
                    0,
                    txtName.Text.Trim(),
                    txtCourse.Text.Trim(),
                    year
                );

                int affected = repository.Add(student);
                if (affected == 1)
                    SaveCourseValue(student.Course);

                RefreshRecords();
                ClearInputs();

                if (affected == 1)
                    SetStatus("Student added successfully.");
                else
                    ShowWarning("Student could not be added.");
            });
        }

        private void btnRead_Click(object? sender, EventArgs e)
        {
            ExecuteDatabaseAction(() =>
            {
                RefreshRecords();
                ClearInputs();
                SetStatus("Student records loaded successfully.");
            });
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                ShowWarning("Please select a student to update.");
                return;
            }

            if (!ValidateInput(out int year))
                return;

            ExecuteDatabaseAction(() =>
            {
                var student = new Student(
                    selectedId,
                    txtName.Text.Trim(),
                    txtCourse.Text.Trim(),
                    year
                );

                int affected = repository.Update(student);
                if (affected == 1)
                    SaveCourseValue(student.Course);

                RefreshRecords();
                ClearInputs();

                if (affected == 1)
                    SetStatus("Student updated successfully.");
                else
                    ShowWarning("Student record was not found.");
            });
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                ShowWarning("Please select a student to delete.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2
            );

            if (answer != DialogResult.Yes)
            {
                SetStatus("Deletion canceled.");
                return;
            }

            ExecuteDatabaseAction(() =>
            {
                int affected = repository.Delete(selectedId);

                RefreshRecords();
                ClearInputs();

                if (affected == 1)
                    SetStatus("Student deleted successfully.");
                else
                    ShowWarning("Student record was not found.");
            });
        }

        private void dgvStudents_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            LoadSelectedStudent();
        }

        private void dgvStudents_SelectionChanged(
            object? sender, EventArgs e)
        {
            LoadSelectedStudent();
        }

        private void LoadSelectedStudent()
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                selectedId = -1;
                return;
            }

            if (dgvStudents.SelectedRows[0].DataBoundItem
                is Student student)
            {
                selectedId = student.StudentId;
                txtName.Text = student.FullName;
                txtCourse.Text = student.Course;
                txtYear.Text = student.YearLevel.ToString();

                SetStatus("Student selected.");
            }
            else
            {
                selectedId = -1;
            }
        }

        private void RefreshRecords()
        {
            dgvStudents.DataSource = repository.GetAll();

            dgvStudents.Columns["StudentId"]!.HeaderText =
                "ID";

            dgvStudents.Columns["FullName"]!.HeaderText =
                "Full Name";

            dgvStudents.Columns["Course"]!.HeaderText =
                "Course";

            dgvStudents.Columns["YearLevel"]!.HeaderText =
                "Year Level";

            dgvStudents.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvStudents.Columns["StudentId"]!.FillWeight = 15;
            dgvStudents.Columns["FullName"]!.FillWeight = 45;
            dgvStudents.Columns["Course"]!.FillWeight = 25;
            dgvStudents.Columns["YearLevel"]!.FillWeight = 15;

            ClearInputs();
        }

        private void ClearInputs()
        {
            dgvStudents.ClearSelection();
            selectedId = -1;

            txtName.Clear();
            txtCourse.Clear();
            txtYear.Clear();

            txtName.Focus();
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = Color.DarkGreen;
        }

        private void ShowWarning(string message)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = Color.Firebrick;

            MessageBox.Show(
                message,
                "Student Record Management System",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        private void ExecuteDatabaseAction(Action action)
        {
            try
            {
                action();
            }
            catch (SqlException)
            {
                AppLogger.Log("ERROR", "Database operation failed. Username: " + signedInUsername);
                ShowWarning(
                    "Database operation failed. " +
                    "Please check the database connection " +
                    "and try again.");
            }
            catch (InvalidOperationException)
            {
                AppLogger.Log("ERROR", "Invalid database operation. Username: " + signedInUsername);
                ShowWarning(
                    "Unable to complete the database operation. " +
                    "Please check the database configuration.");
            }
            catch (ArgumentException)
            {
                ShowWarning(
                    "Invalid student information. " +
                    "Please check your input.");
            }
        }
    }
}



