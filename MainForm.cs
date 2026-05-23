using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyTracker
{
    public partial class MainForm : Form
    {
        // конструктор формы — запускается при открытии
        public MainForm()
        {
            InitializeComponent();

            // настраиваю таблицу: нельзя добавлять строки вручную, только через кнопки
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // запускаю логику приложения (загрузка данных из файла)
            AppData.Start();

            // ставлю начальные значения полей
            txtLimit.Text = AppData.limit.ToString(); // лимит из файла
            dateMonth.Value = DateTime.Now;           // текущий месяц
            if (boxCategory.Items.Count > 0)
                boxCategory.SelectedIndex = 0;        // выбираем "Все" категории

            RefreshUI(); // обновляю всё на экране

            // запускаю таймер автосохранения каждые 30 сек
            timer.Interval = 30000;
            timer.Start();
        }
        private void RefreshUI()
        {
            ShowList();     // показываю траты в таблице
            UpdateBudget(); // пересчитываю остаток и статус
        }

        // показываю траты в таблице с учётом фильтров
        private void ShowList()
        {
            grid.Rows.Clear(); // очищаю таблицу перед заполнением

            DateTime month = dateMonth.Value;          // выбранный месяц
            string typeFilter = boxCategory.SelectedItem.ToString(); // выбранная категория

            foreach (Spend s in AppData.list) // перебираю все траты
            {
                // проверяю, относится ли трата к выбранному месяцу
                bool isMonth = (s.Day.Year == month.Year && s.Day.Month == month.Month);
                bool isType = (typeFilter == "Все" || s.Type == typeFilter);

                if (isMonth && isType) // если совпадает — добавляю в таблицу
                {
                    grid.Rows.Add(s.Name, s.Price, s.Type, s.Day.ToShortDateString(), s.MustPay);
                }
            }
        }
        //считаю бюджет: сколько потрачено, сколько осталось, меняю цвет статуса
        private void UpdateBudget()
        {
            decimal limit = 0;
            decimal.TryParse(txtLimit.Text, out limit); //читаю лимит из текстового поля

            AppData.limit = limit; // сохраняю новый лимит в общую память

            decimal spent = AppData.GetSum(dateMonth.Value); // сумма трат за месяц
            decimal rest = limit - spent;                    //остаток

            lblRest.Text = rest + " руб."; 
        }
        // пока заглушка — потом сделаю форму добавления
        // открываю форму добавления новой траты
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new AddForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    AppData.Add(form.NewSpend); // добавляю в список и файл
                    RefreshUI(); // обновляю таблицу и бюджет
                }
            }
        }
        // пока заглушка — потом сделаю форму редактирования
        private void btnEdit_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Сейчас тут будет форма редактирования!");
        }
        // удаляю выбранную трату из списка и из файла
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count > 0) 
            {
                string name = grid.SelectedRows[0].Cells["colName"].Value.ToString();
                decimal price = Convert.ToDecimal(grid.SelectedRows[0].Cells["colPrice"].Value);

                // ищу эту трату в общем списке по имени и цене
                int index = -1;
                for (int i = 0; i < AppData.list.Count; i++)
                {
                    if (AppData.list[i].Name == name && AppData.list[i].Price == price)
                    {
                        index = i;
                        break;
                    }
                }
                if (index >= 0) // если нашли — спрашиваю подтверждение и удаляю
                {
                    if (MessageBox.Show("Удалить эту трату?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        AppData.Delete(index);
                        RefreshUI(); // обновляю экран
                    }
                }
            }
        }
        // очищаю все траты за выбранный месяц
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Удалить ВСЕ траты за этот месяц?", "Внимание!", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                AppData.ClearMonth(dateMonth.Value);
                RefreshUI();
            }
        }
        // пока заглушка — потом сделаю форму статистики
        private void btnStats_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Сейчас тут будет окно со статистикой по категориям!");
        }
        //когда меняют лимит в поле — пересчитываю бюджет
        private void txtLimit_TextChanged(object sender, EventArgs e)
        {
            UpdateBudget();
        }
        // когда меняют месяц — обновляю список и бюджет
        private void dateMonth_ValueChanged(object sender, EventArgs e)
        {
            RefreshUI();
        }
        //когда меняют категорию — обновляю список
        private void boxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshUI();
        }
        // таймер каждые 30 секунд пишет лог 
        private void timer_Tick(object sender, EventArgs e)
        {
            AppData.WriteLog("Автосохранение состояния (каждые 30 сек)");
        }
        // при закрытии программы — сохраняю всё и пишу лог
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            AppData.Stop();
        }
    }
}