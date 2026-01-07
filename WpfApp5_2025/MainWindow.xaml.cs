using Microsoft.Win32; // 用於 SaveFileDialog
using System.IO;       // 用於檔案讀寫 (File.WriteAllText)
using System.Security.Cryptography.Xml;
using System.Text.Encodings.Web; // 用於 JSON 編碼設定
using System.Text.Json;          // 用於 JSON 序列化
using System.Text.Json.Serialization; // 用於處理 JSON 循環參考
using System.Text.Unicode;       // 用於解決中文亂碼
using System.Windows;

namespace WpfApp5_2025
{
    public partial class MainWindow : Window
    {
        // 定義資料來源 (相當於記憶體中的簡易資料庫)
        List<Student> students = new List<Student>();
        List<Teacher> teachers = new List<Teacher>();
        List<Course> courses = new List<Course>();
        List<Record> records = new List<Record>(); // 儲存選課結果的清單

        // 用來暫存使用者目前在介面上「點選」到的物件
        Student selectedStudent = null;
        Teacher selectedTeacher = null;
        Course selectedCourse = null;
        Record selectedRecord = null;

        public MainWindow()
        {
            InitializeComponent();
            InitializeData(); // 程式啟動時，先載入預設資料
        }

        // 初始化假資料的方法
        private void InitializeData()
        {
            // --- 1. 新增學生資料 ---
            students.Add(new Student() { StudentId = "S001", StudentName = "陳小明" });
            students.Add(new Student() { StudentId = "S002", StudentName = "林小華" });
            students.Add(new Student() { StudentId = "S003", StudentName = "張大同" });

            // 將學生資料綁定到下拉選單
            StudentComboBox.ItemsSource = students;
            StudentComboBox.SelectedIndex = 0; // 預設選取第一位

            // --- 2. 新增教師與課程資料 ---
            // 建立老師 1
            Teacher teacher1 = new Teacher("陳定宏");
            // 直接在老師物件下的 TeachingCourses 清單加入課程
            teacher1.TeachingCourses.Add(new Course() { CourseName = "視窗程式設計", Type = "必修", Point = 3, OpeningClass = "五專資工三甲", Tutor = teacher1 });
            teacher1.TeachingCourses.Add(new Course() { CourseName = "視窗程式設計", Type = "選修", Point = 3, OpeningClass = "四技資工二甲", Tutor = teacher1 });
            teacher1.TeachingCourses.Add(new Course() { CourseName = "資料結構", Type = "必修", Point = 3, OpeningClass = "四技資工二丙", Tutor = teacher1 });
            teachers.Add(teacher1);

            // 建立老師 2
            Teacher teacher2 = new Teacher("林怡君");
            teacher2.TeachingCourses.Add(new Course() { CourseName = "程式設計", Type = "必修", Point = 3, OpeningClass = "五專資工三乙", Tutor = teacher2 });
            teacher2.TeachingCourses.Add(new Course() { CourseName = "計算機程式", Type = "必修", Point = 3, OpeningClass = "四技資工一甲", Tutor = teacher2 });
            teacher2.TeachingCourses.Add(new Course() { CourseName = "數位系統導論", Type = "必修", Point = 3, OpeningClass = "四技資工一乙", Tutor = teacher2 });
            teachers.Add(teacher2);

            // 建立老師 3
            Teacher teacher3 = new Teacher("王美玲");
            teacher3.TeachingCourses.Add(new Course() { CourseName = "資料庫系統", Type = "必修", Point = 3, OpeningClass = "四技資工三甲", Tutor = teacher3 });
            teacher3.TeachingCourses.Add(new Course() { CourseName = "作業系統", Type = "必修", Point = 3, OpeningClass = "四技資工三乙", Tutor = teacher3 });
            teacher3.TeachingCourses.Add(new Course() { CourseName = "網路概論", Type = "選修", Point = 3, OpeningClass = "四技資工三丙", Tutor = teacher3 });
            teachers.Add(teacher3);

            // 將老師清單綁定到 TreeView (因為 TreeView 支援階層顯示)
            TeacherTreeView.ItemsSource = teachers;

            // --- 3. 整理出「所有課程」清單 ---
            // 為了讓 ListBox 顯示所有課程，我們需要把每個老師底下的課程「攤平」放到 courses 清單中
            foreach (Teacher teacher in teachers)
            {
                foreach (Course course in teacher.TeachingCourses)
                {
                    courses.Add(course);
                }
            }
            // 將所有課程綁定到 ListBox
            CourseListBox.ItemsSource = courses;
        }

        // 事件：當下拉選單選取不同學生時
        private void StudentComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            selectedStudent = (Student)StudentComboBox.SelectedItem;
            StatusTextBlock.Text = $"已選擇學生：{selectedStudent.StudentName}";
        }

        // 事件：當 TreeView 選取項目改變時 (重要邏輯)
        private void TeacherTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            // TreeView 裡混合了 Teacher 和 Course 兩種物件
            // 我們必須用 'is' 關鍵字來判斷使用者到底點了什麼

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

        // 事件：當 ListBox 選取不同課程時
        private void CourseListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            selectedCourse = (Course)CourseListBox.SelectedItem;
            StatusTextBlock.Text = $"已選擇課程：{selectedCourse.CourseName}（{selectedCourse.OpeningClass}）";
        }

        // 按鈕事件：選課 (新增紀錄)
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // 1. 防呆檢查：確認都有選到人跟課
            if (selectedStudent == null || selectedCourse == null)
            {
                MessageBox.Show("請先選擇學生與課程！", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                // 2. 建立一個暫時的新紀錄物件
                Record newRecord = new Record()
                {
                    SelectedStudent = selectedStudent,
                    SelectedCourse = selectedCourse
                };

                // 3. 檢查重複選課
                // 遍歷目前的紀錄清單，看是否已經有相同的選課紀錄
                foreach (Record r in records)
                {
                    // 這裡呼叫了我們在 Record 類別裡寫的 Equals 方法
                    if (r.Equals(newRecord))
                    {
                        MessageBox.Show("此學生已選過該課程！", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        return; // 如果重複就直接結束函式，不執行下面的新增動作
                    }
                }

                // 4. 新增成功：加入清單並更新介面
                records.Add(newRecord);
                RecordListView.ItemsSource = records; // 更新資料來源
                RecordListView.Items.Refresh();       // 強制重新繪製 ListView
            }
        }

        // 事件：當 ListView 選取選課紀錄時
        private void RecordListView_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            selectedRecord = (Record)RecordListView.SelectedItem;
            // 這裡會自動呼叫 Record.ToString() 來顯示資訊
            StatusTextBlock.Text = $"已選擇紀錄：{selectedRecord}";
        }

        // 按鈕事件：退選 (刪除紀錄)
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedRecord != null)
            {
                records.Remove(selectedRecord);
                RecordListView.ItemsSource = records;
                RecordListView.Items.Refresh(); // 刪除後也要重新整理介面
            }
            else
            {
                MessageBox.Show("請先選擇要刪除的紀錄！", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // 按鈕事件：存檔 (JSON 序列化)
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // 1. 設定存檔對話框
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Json檔案(*.json)|*.json|所有檔案|*.*",
                Title = "儲存選課紀錄",
                DefaultExt = ".json",
                AddExtension = true
            };

            // 如果使用者按下「確定」
            if (saveFileDialog.ShowDialog() == true)
            {
                // 2. 設定 JSON 序列化選項 (這是高階設定)
                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    // 設定 A: 解決中文變成亂碼 (如 \u6797) 的問題，設定為允許所有 Unicode 字元
                    Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),

                    // 設定 B: 讓輸出的 JSON 有縮排，比較好閱讀
                    WriteIndented = true,

                    // 設定 C: 忽略循環參考 (最重要的設定！)
                    // 因為 Teacher 裡面有 Course，Course 裡面又有 Teacher (Tutor)
                    // 如果不加這行，程式會陷入無限迴圈報錯 (System.Text.Json.JsonException)
                    ReferenceHandler = ReferenceHandler.IgnoreCycles
                };

                // 3. 將物件轉換成 JSON 字串
                string jsonString = JsonSerializer.Serialize(records, options);

                // 4. 寫入檔案
                File.WriteAllText(saveFileDialog.FileName, jsonString);
            }
        }
    }
}