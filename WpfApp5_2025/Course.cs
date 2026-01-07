namespace WpfApp5_2025
{
    // internal 代表這個類別只能在這個專案 (Assembly) 內被存取
    internal class Course
    {
        // 自動實作屬性 (Auto-implemented Properties) { get; set; }
        // 這些屬性名稱必須跟 XAML 中的 Binding 路徑一模一樣

        // 課程名稱 (對應 XAML: {Binding CourseName})
        public String CourseName { get; set; }

        // 修課別：必修/選修 (對應 XAML: {Binding Type})
        public String Type { get; set; }

        // 學分 (對應 XAML: {Binding Point})
        public int Point { get; set; }

        // 開課班級 (對應 XAML: {Binding OpeningClass})
        public String OpeningClass { get; set; }

        // 授課教師
        // 注意：這裡的型別是 'Teacher' 物件，而不是單純的字串
        // 這讓我們可以在 XAML 中使用 {Binding Tutor.TeacherName} 來抓取老師的名字
        public Teacher Tutor { get; set; }

        // 覆寫 ToString 方法 (選擇性)
        // 這樣在某些只顯示物件名稱的 ListBox 中，會直接顯示課程名稱，而不是類別名稱
        public override string ToString()
        {
            return this.CourseName;
        }
    }
}