using Microsoft.Win32;
using System.IO;
using System.Security.Cryptography.Xml;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using System.Windows;

namespace WpfApp5_2025
{
    public partial class MainWindow : Window
    {
        List<Student> students = new List<Student>();
        List<Teacher> teachers = new List<Teacher>();
        List<Course> courses = new List<Course>();
        List<Record> records = new List<Record>();

        Student selectedStudent = null;
        Teacher selectedTeacher = null;
        Course selectedCourse = null;
        Record selectedRecord = null;

        public MainWindow()
        {
            InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            //新增學生資料
            students.Add(new Student() { StudentId = "S001", StudentName = "陳小明" });
            students.Add(new Student() { StudentId = "S002", StudentName = "林小華" });
            students.Add(new Student() { StudentId = "S003", StudentName = "張大同" });
            StudentComboBox.ItemsSource = students;
            StudentComboBox.SelectedIndex = 0;

            //新增教師資料
            Teacher teacher1 = new Teacher("陳定宏");
            teacher1.TeachingCourses.Add(new Course() { CourseName = "視窗程式設計", Type = "必修", Point = 3, OpeningClass = "五專資工三甲", Tutor = teacher1 });
            teacher1.TeachingCourses.Add(new Course() { CourseName = "視窗程式設計", Type = "選修", Point = 3, OpeningClass = "四技資工二甲", Tutor = teacher1 });
            teacher1.TeachingCourses.Add(new Course() { CourseName = "資料結構", Type = "必修", Point = 3, OpeningClass = "四技資工二丙", Tutor = teacher1 });
            teachers.Add(teacher1);

            Teacher teacher2 = new Teacher("林怡君");
            teacher2.TeachingCourses.Add(new Course() { CourseName = "程式設計", Type = "必修", Point = 3, OpeningClass = "五專資工三乙", Tutor = teacher2 });
            teacher2.TeachingCourses.Add(new Course() { CourseName = "計算機程式", Type = "必修", Point = 3, OpeningClass = "四技資工一甲", Tutor = teacher2 });
            teacher2.TeachingCourses.Add(new Course() { CourseName = "數位系統導論", Type = "必修", Point = 3, OpeningClass = "四技資工一乙", Tutor = teacher2 });
            teachers.Add(teacher2);

            Teacher teacher3 = new Teacher("王美玲");
            teacher3.TeachingCourses.Add(new Course() { CourseName = "資料庫系統", Type = "必修", Point = 3, OpeningClass = "四技資工三甲", Tutor = teacher3 });
            teacher3.TeachingCourses.Add(new Course() { CourseName = "作業系統", Type = "必修", Point = 3, OpeningClass = "四技資工三乙", Tutor = teacher3 });
            teacher3.TeachingCourses.Add(new Course() { CourseName = "網路概論", Type = "選修", Point = 3, OpeningClass = "四技資工三丙", Tutor = teacher3 });
            teachers.Add(teacher3);

            TeacherTreeView.ItemsSource = teachers;

            //所有課程
            foreach (Teacher teacher in teachers)
            {
                foreach (Course course in teacher.TeachingCourses)
                {
                    courses.Add(course);
                }
            }
            CourseListBox.ItemsSource = courses;

        }

        private void StudentComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            selectedStudent = (Student)StudentComboBox.SelectedItem;
            StatusTextBlock.Text = $"已選擇學生：{selectedStudent.StudentName}";
        }

        private void TeacherTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (TeacherTreeView.SelectedItem is Teacher)
            {
                selectedTeacher = (Teacher)TeacherTreeView.SelectedItem;
                StatusTextBlock.Text = $"已選擇教師：{selectedTeacher.TeacherName}";
            }
            if (TeacherTreeView.SelectedItem is Course)
            {
                selectedCourse = (Course)TeacherTreeView.SelectedItem;
                StatusTextBlock.Text = $"已選擇課程：{selectedCourse.CourseName}（{selectedCourse.OpeningClass}）";
            }
        }

        private void CourseListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            selectedCourse = (Course)CourseListBox.SelectedItem;
            StatusTextBlock.Text = $"已選擇課程：{selectedCourse.CourseName}（{selectedCourse.OpeningClass}）";
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedStudent == null || selectedCourse == null)
            {
                MessageBox.Show("請先選擇學生與課程！", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                Record newRecord = new Record()
                {
                    SelectedStudent = selectedStudent,
                    SelectedCourse = selectedCourse
                };

                foreach (Record r in records)
                {
                    if (r.Equals(newRecord))
                    {
                        MessageBox.Show("此學生已選過該課程！", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }
                records.Add(newRecord);
                RecordListView.ItemsSource = records;
                RecordListView.Items.Refresh();
            }
        }

        private void RecordListView_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            selectedRecord = (Record)RecordListView.SelectedItem;
            StatusTextBlock.Text = $"已選擇紀錄：{selectedRecord}";
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedRecord != null)
            {
                records.Remove(selectedRecord);
                RecordListView.ItemsSource = records;
                RecordListView.Items.Refresh();
            }
            else
            {
                MessageBox.Show("請先選擇要刪除的紀錄！", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Json檔案(*.json)|*.json|所有檔案|*.*",
                Title = "儲存選課紀錄",
                DefaultExt = ".json",
                AddExtension = true
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
                    WriteIndented = true,
                    ReferenceHandler = ReferenceHandler.IgnoreCycles
                };

                string jsonString = JsonSerializer.Serialize(records, options);
                File.WriteAllText(saveFileDialog.FileName, jsonString);
            }
        }
    }
}