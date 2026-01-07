namespace WpfApp5_2025
{
    internal class Record
    {
        // 屬性：記錄是「哪位學生」選課
        // 對應 XAML ListView 裡的 Binding: SelectedStudent.StudentId 或 SelectedStudent.StudentName
        public Student SelectedStudent { get; set; }

        // 屬性：記錄是選了「哪門課程」
        // 對應 XAML ListView 裡的 Binding: SelectedCourse.CourseName
        public Course SelectedCourse { get; set; }

        // 方法：自定義的比較功能
        // 用途：檢查這筆紀錄是否跟另一筆紀錄「重複」。
        // 邏輯：如果「同一個學生 (ID相同)」選了「同一門課 (課名相同)」，就視為重複。
        // 這通常在 AddButton_Click 事件中使用，防止學生重複選修同一門課。
        public bool Equals(Record record)
        {
            return SelectedStudent.StudentId == record.SelectedStudent.StudentId &&
                SelectedCourse.CourseName == record.SelectedCourse.CourseName;
        }

        // 方法：覆寫 ToString
        // 用途：當你直接把 Record 物件丟進 ListBox 或者在 Debug 模式下查看變數時，
        // 程式會印出下面定義的格式，而不是顯示看不懂的 "WpfApp5_2025.Record"。
        // 格式範例：王小明 / 視窗程式設計 (陳老師)
        public override string ToString()
        {
            // 使用字串插值 ($) 來組合物件內的資訊
            // 注意：這裡存取了三層資料 -> SelectedCourse.Tutor.TeacherName
            return $"{SelectedStudent.StudentName} / {SelectedCourse.CourseName} ({SelectedCourse.Tutor.TeacherName})";
        }
    }
}