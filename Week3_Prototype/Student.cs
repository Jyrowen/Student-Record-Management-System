using System;

namespace Week3_Prototype
{
    public class Student
    {
        public int StudentId { get; private set; }
        public string FullName { get; private set; } = string.Empty;
        public string Course { get; private set; } = string.Empty;
        public int YearLevel { get; private set; }

        public Student(int studentId, string fullName,
                       string course, int yearLevel)
        {
            if (studentId < 0)
                throw new ArgumentException("Invalid student ID.");

            StudentId = studentId;
            UpdateDetails(fullName, course, yearLevel);
        }

        public void UpdateDetails(string fullName,
                                  string course,
                                  int yearLevel)
        {
            if (string.IsNullOrWhiteSpace(fullName) ||
                fullName.Trim().Length > 100)
                throw new ArgumentException("Invalid full name.");

            if (string.IsNullOrWhiteSpace(course) ||
                course.Trim().Length > 20)
                throw new ArgumentException("Invalid course.");

            if (yearLevel < 1 || yearLevel > 4)
                throw new ArgumentException("Invalid year level.");

            FullName = fullName.Trim();
            Course = course.Trim();
            YearLevel = yearLevel;
        }
    }
}
