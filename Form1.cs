using System;
using System.Windows.Forms;

namespace DisciplinesSelect
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Додаємо дисципліни у список
            string[] disciplines =
            {
                "Програмування C#",
                "Комп'ютерні мережі",
                "Веб-технології",
                "Бази даних",
                "Операційні системи",
                "Алгоритми та структури даних",
                "Штучний інтелект",
                "Інформаційна безпека",
                "Математичний аналіз",
                "Тестування ПЗ"
            };

            checkedListBoxDisc.Items.AddRange(disciplines);
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            listBoxSelected.Items.Clear();

            foreach (string item in checkedListBoxDisc.CheckedItems)
            {
                listBoxSelected.Items.Add(item);
            }
        }
    }
}