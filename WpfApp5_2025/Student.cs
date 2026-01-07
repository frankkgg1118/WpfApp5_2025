namespace WpfApp5_2025
{
    // internal: 代表這個類別只能在目前的專案中被存取
    internal class Student
    {
        // 屬性：學號 (對應 XAML Binding: {Binding SelectedStudent.StudentId})
        // 使用 { get; set; } 讓外部程式可以讀取與修改這個值
        public string StudentId { get; set; }

        // 屬性：學生姓名 (對應 XAML Binding: {Binding SelectedStudent.StudentName})
        public string StudentName { get; set; }

        // 方法：覆寫 ToString
        // 用途：當這個 Student 物件被放入 ComboBox 時，WPF 預設會呼叫這個方法來決定要顯示什麼文字。
        // 如果不覆寫，選單上會顯示看不懂的 "WpfApp5_2025.Student"。
        // 這裡我們設定顯示格式為：「學號 姓名」 (例如：S001 陳小明)
        public override string ToString()
        {
            //