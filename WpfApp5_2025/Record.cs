

namespace WpfApp5_2025
{
    internal class Record
    {
        public Student SelectedStudent { get; set; }
        public Course SelectedCourse { get; set; }

        public bool Equals(Record record)
        {
            return SelectedStudent.StudentId == record.SelectedStudent.StudentId &&
                SelectedCourse.CourseName == record.SelectedCourse.CourseName;
        }

        public override string ToString()
        {
            return $"{SelectedStudent.StudentName} / {SelectedCourse.CourseName} ({SelectedCourse.Tutor.TeacherName})";
        }
    }
}
