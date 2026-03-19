using lb20_luz;
using System;
using System.Windows.Forms;

namespace lb20_luz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            // 1. создание объект класса Book
            Book myBook = new Book();

            // 2. берем данные из TextBox-ов и записываем в поля объекта
            if (!string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                myBook.title = txtTitle.Text;
            }

            myBook.author = txtAuthor.Text;

            // преобразование текста года в число
            int.TryParse(txtYear.Text, out myBook.year);

            // 3. вызов метод DisplayInfo()
            myBook.DisplayInfo();

            // 4. вывод значения каждого поля отдельно
            lblDirectOutput.Text = "Название: " + myBook.title + "\n" +
                                   "Автор: " + myBook.author + "\n" +
                                   "Год: " + myBook.year;
        }
    }
}
