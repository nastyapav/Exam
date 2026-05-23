using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace MyTracker
{
    public partial class AddForm : Form
    {
        //сюда сохраню новую трату
        public Spend NewSpend { get; private set; }
        public AddForm()
        {
            InitializeComponent();
            // ставлю сегодня по умолчанию
            dateDay.Value = DateTime.Now;
        }

        // кнопка Сохранить
        private void btnSave_Click(object sender, EventArgs e)
        {
            // проверяю название
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название траты!");
                return;
            }
            // проверяю сумму
            decimal price = 0;
            if (!decimal.TryParse(txtPrice.Text, out price) || price <= 0)
            {
                MessageBox.Show("Введите правильную сумму (больше 0)!");
                return;
            }
            // проверяю категорию
            if (boxType.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию!");
                return;
            }
            NewSpend = new Spend(
                txtName.Text,
                price,
                boxType.SelectedItem.ToString(),
                dateDay.Value.Date,
                chkMust.Checked
            );

            // закрываю форму с результатом OK
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        // кнопка Отмена
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // закрываю форму с результатом Cancel
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}