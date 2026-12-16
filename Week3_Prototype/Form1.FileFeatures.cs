using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public partial class Form1
    {
        private void InitializeFileFeatures()
        {
            var btnExport = new Button
            {
                Name = "btnExportCsv",
                Text = "Export CSV",
                Size = new Size(145, 34),
                Location = new Point(
                    ClientSize.Width - 169, 20),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Right,
                UseVisualStyleBackColor = true,
                TabIndex = 8
            };

            btnExport.Click += ExportCsv_Click;
            Controls.Add(btnExport);
            var lblVersion = new Label
            {
                Text = "Version " + Application.ProductVersion,
                AutoSize = true,
                ForeColor = Color.DimGray,
                Location = new Point(ClientSize.Width - 169, 55),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            Controls.Add(lblVersion);

            Shown += (_, _) => RestoreCourseSetting();
            FormClosing += (_, _) => SaveCourseSetting();
        }

        private void RestoreCourseSetting()
        {
            try
            {
                txtCourse.Text =
                    AppFileService.LoadLastCourse();
            }
            catch (UnauthorizedAccessException)
            {
                ShowWarning(
                    "Unable to read settings. Access denied.");
            }
            catch (IOException)
            {
                ShowWarning(
                    "Unable to read saved course settings.");
            }
        }

        private void SaveCourseSetting()
        {
            if (string.IsNullOrWhiteSpace(txtCourse.Text))
                return;

            SaveCourseValue(txtCourse.Text);
        }

        private void SaveCourseValue(string course)
        {
            try
            {
                AppFileService.SaveLastCourse(course);
                AppLogger.Log("INFO", "Settings saved. Username: " + signedInUsername);
            }
            catch (UnauthorizedAccessException)
            {
                ShowWarning(
                    "Unable to save settings. Access denied.");
                AppLogger.Log("ERROR", "Settings save failed. Access denied. Username: " + signedInUsername);
            }
            catch (IOException)
            {
                ShowWarning(
                    "Unable to save settings. Check file access.");
                AppLogger.Log("ERROR", "Settings save failed. File unavailable. Username: " + signedInUsername);
            }
        }

        private void ExportCsv_Click(
            object? sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Export Student Records",
                Filter = "CSV files (*.csv)|*.csv",
                DefaultExt = "csv",
                AddExtension = true,
                OverwritePrompt = true,
                FileName = "StudentRecords_" +
                    DateTime.Now.ToString("yyyyMMdd") +
                    ".csv",
                InitialDirectory =
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.MyDocuments)
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                ExecuteDatabaseAction(() =>
                {
                    var students = repository.GetAll();

                    AppFileService.ExportStudents(
                        dialog.FileName, students);

                    SetStatus("CSV report exported successfully.");
                    AppLogger.Log("INFO", "CSV report exported. Username: " + signedInUsername);

                    MessageBox.Show(
                        "Student records exported successfully.",
                        "Export complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                });
            }
            catch (UnauthorizedAccessException)
            {
                ShowWarning(
                    "Cannot export the report. Access denied.");
                AppLogger.Log("ERROR", "CSV save failed. Access denied. Username: " + signedInUsername);
            }
            catch (IOException)
            {
                ShowWarning(
                    "Cannot export the report. " +
                    "Check if the file is open in another program.");
                AppLogger.Log("ERROR", "CSV save failed. File unavailable. Username: " + signedInUsername);
            }
        }
    }
}

