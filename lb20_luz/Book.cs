using System.Windows.Forms; 

namespace lb20_luz
{
    public class Book
    {
        public string title = "Неизвестно";
        public string author;
        public int year;

        public void DisplayInfo()
        {
            string info = $"Название: {title}, Автор: {author}, Год: {year}";
            MessageBox.Show(info, "Метод DisplayInfo()");
        }
    }
}
