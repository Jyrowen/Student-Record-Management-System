using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Week3_Prototype
{
    public static class AppFileService
    {
        public static string AppFolder =>
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.ApplicationData),
                "StudentRecordManagementSystem");

        public static string SettingsPath =>
            Path.Combine(AppFolder, "settings.txt");

        public static void SaveLastCourse(string course)
        {
            Directory.CreateDirectory(AppFolder);

            File.WriteAllText(
                SettingsPath,
                course.Trim(),
                Encoding.UTF8);
        }

        public static string LoadLastCourse()
        {
            if (!File.Exists(SettingsPath))
                return string.Empty;

            string course = File.ReadAllText(
                SettingsPath, Encoding.UTF8).Trim();

            return course.Length <= 20
                ? course
                : string.Empty;
        }

        private static string QuoteCsv(string value)
        {
            string safeValue = value;

            // Prevent spreadsheet formula interpretation.
            string trimmed = safeValue.TrimStart();

            if (trimmed.Length > 0 &&
                "=+-@".Contains(trimmed[0]))
            {
                safeValue = "'" + safeValue;
            }

            return "\"" +
                safeValue.Replace("\"", "\"\"") +
                "\"";
        }

        public static void ExportStudents(
            string path,
            IEnumerable<Student> students)
        {
            using var writer = new StreamWriter(
                path, false, new UTF8Encoding(true));

            writer.WriteLine(
                "Student ID,Full Name,Course,Year Level");

            foreach (Student student in students)
            {
                writer.WriteLine(
                    student.StudentId + "," +
                    QuoteCsv(student.FullName) + "," +
                    QuoteCsv(student.Course) + "," +
                    student.YearLevel);
            }
        }
    }
}
