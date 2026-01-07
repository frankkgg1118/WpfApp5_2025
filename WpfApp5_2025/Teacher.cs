using System.Collections.ObjectModel; // 這是為了使用 ObservableCollection 必須引入的命名空間

namespace WpfApp5_2025
{
    internal class Teacher
    {
        // 屬性：教師姓名
        public String TeacherName { get; set; }

        // 屬性：該教師教授的課程列表
        // ★ 重點觀念：為什麼這裡用 ObservableCollection<Course> 而不是 List<Course>？
        // 1. List<T>: 只是單純的資料清單。如果你在程式執行中新增一門課，介面(UI)「不會」自動知道要更新。
        // 2. ObservableCollection<T>: 當你新增(Add)或刪除(Remove)項目時，它會發出通知給介面。
        //    這對於你的 TreeView 來說很重要，這樣新增課程時，樹狀圖才會馬上長出新節點。
        public ObservableCollection<Course> TeachingCourses { get; set; }

        // 建構函式：建立老師物件時同時執行
        public Teacher(String teacherName)
        {
            // 設定老師名字
            TeacherName = teacherName;

            // ★ 重要：一定要在這裡初始化集合！
            // 如果只有宣告屬性卻沒有 new ObservableCollection<Course>()，
            // 這個屬性預設會是 null。
            // 之後你在 MainWindow 呼叫 teacher.TeachingCourses.Add(...) 時程式就會崩潰 (NullReferenceException)。
            TeachingCourses = new ObservableCollection<Course>();
        }

    }
}