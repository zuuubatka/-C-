using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using лаба_11_18.ИнвестированиеDataSetTableAdapters;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace лаба_11_18
{
    public partial class Cen : Form
    {
        string connectionString = "Server=DESKTOP-JMIMQ44;Database=Инвестирование;Integrated Security=True;";

        public Cen()
        {
            InitializeComponent();
        }

        private void Cen_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Инвестиционная_компания_5". При необходимости она может быть перемещена или удалена.
            this.инвестиционная_компания_5TableAdapter.Fill(this.инвестированиеDataSet.Инвестиционная_компания_5);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Тип_ценной_бумаги_4". При необходимости она может быть перемещена или удалена.
            this.тип_ценной_бумаги_4TableAdapter.Fill(this.инвестированиеDataSet.Тип_ценной_бумаги_4);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Ценная_бумага_2". При необходимости она может быть перемещена или удалена.
            this.ценная_бумага_2TableAdapter.Fill(this.инвестированиеDataSet.Ценная_бумага_2);
            // Делаем надписи невидимыми
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;

            // Делаем поля ввода невидимыми
            Namek.Visible = false;
            yr.Visible = false;
            textBox1.Visible = false;
            comboBox1.Visible = false;
            comboBox2.Visible = false;
            // Делаем кнопки «Применить» и «Отменить» невидимыми
            button4.Visible = false;
            button5.Visible = false;

        }

        private void button5_Click(object sender, EventArgs e)
        {
            MainForm WWD = new MainForm();
            WWD.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //кнопка добавить
            // Делаем неактивными кнопки «Добавить», «Изменить» и «Удалить»
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            // Включаем видимость кнопки «Отменить» и «Применить»
            button4.Visible = true;
            button5.Visible = true;
            // Включаем видимость полей ввода и надписей
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            label5.Visible = true;

            Namek.Visible = true;
            yr.Visible = true;
            textBox1.Visible = true;
            comboBox1.Visible = true;
            comboBox2.Visible = true;

            Namek.Enabled = true;
            yr.Enabled = true;
            textBox1.Enabled = true;
            comboBox1.Enabled = true;
            comboBox2.Enabled = true;



            // Добавляем новую запись в DataGrid
            ценнаябумага2BindingSource.AddNew();
            // Делаем неактивным DataGrid
            dataGridView1.Enabled = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //кнопка применить
            try
            {
                if (textBox1.Text == string.Empty || Namek.Text == string.Empty || yr.Text
                == string.Empty || comboBox1.Text == string.Empty || comboBox2.Text == string.Empty)
                {
                    MessageBox.Show("Не все обязательные поля заполнены !!!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {

                    /* 1. Проверяем введенные в поля данные на соответствие типам данных полей
                    2. Закрываем подключение с сервером
                    3. Обновляем данные на сервере
                    4. Заново заполняем dataGridView данными
                    */
                    Validate();
                    ценнаябумага2BindingSource.EndEdit();

                    ценная_бумага_2TableAdapter.Update(инвестированиеDataSet);
                    this.ценная_бумага_2TableAdapter.Fill(this.инвестированиеDataSet.Ценная_бумага_2);

                    // Делаем невидимыми поля ввода и надписи
                    label1.Visible = false;
                    label2.Visible = false;
                    label3.Visible = false;
                    label4.Visible = false;
                    label5.Visible = false;

                    // Делаем поля ввода невидимыми
                    Namek.Visible = false;
                    yr.Visible = false;
                    textBox1.Visible = false;
                    comboBox1.Visible = false;
                    comboBox2.Visible = false;

                    // Делаем видимой кнопку «Удалить»
                    button3.Visible = true;
                    button1.Visible = true;
                    button2.Visible = true;
                    button3.Enabled = true;
                    button1.Enabled = true;
                    button2.Enabled = true;
                    // Отключаем видимость кноп
                    // ок «Отменить» и «Применить»
                    button5.Visible = false;
                    button4.Visible = false;
                    // Делаем активным DataGrid
                    dataGridView1.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            //кнопка изменить
            // Делаем неактивными кнопки «Добавить», «Изменить» и «Удалить»
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            // Включаем видимость кнопки «Отменить» и «Применить»
            button4.Visible = true;
            button5.Visible = true;
            // Включаем видимость полей ввода и надписей
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            label5.Visible = true;

            Namek.Visible = true;
            yr.Visible = true;
            textBox1.Visible = true;
            comboBox1.Visible = true;
            comboBox2.Visible = true;

            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                Namek.Text = Convert.ToString(selectedRow.Cells[1].Value); // Название
                yr.Text = Convert.ToString(selectedRow.Cells[2].Value);       // Уровень риска
                textBox1.Text = Convert.ToString(selectedRow.Cells[3].Value);   // Цена

                comboBox1.SelectedItem = Convert.ToInt32(selectedRow.Cells[4].Value); // ID типа
                comboBox2.SelectedItem = Convert.ToInt32(selectedRow.Cells[5].Value); // ID компании

            }
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            //кнопка отменить
            // Делаем невидимыми поля ввода и надписи
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;

            // Делаем поля ввода невидимыми
            Namek.Visible = false;
            yr.Visible = false;
            textBox1.Visible = false;
            comboBox1.Visible = false;
            comboBox2.Visible = false;

            // Делаем активными кнопки «Добавить», «Изменить» и «Удалить»
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            // Отключаем видимость кнопки «Отменить» и «Применить»
            button4.Visible = false;
            button5.Visible = false;
            // Делаем активным DataGrid
            dataGridView1.Enabled = true;
            // Отменяем текущую операцию
            ценнаябумага2BindingSource.CancelEdit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //кнопка удалить
            // Вызываем форму подтверждения удаления
            Del f = new Del();
            f.ShowDialog();
            try
            {
                // Проверка, если нажата кнопка да, то удаляется выделенная запись
                bool DeleteBool = Del.DeleteBool;
                if (DeleteBool == true)
                {
                    ценнаябумага2BindingSource.RemoveCurrent();
                    Validate();
                    ценнаябумага2BindingSource.EndEdit();
                    // !!!!!!
                    //Если у вас нет AdapterManeger,
                    //то заменить его на TableAdapter и измените .UpdateAll на .Update
                    ценная_бумага_2TableAdapter.Update(инвестированиеDataSet);
                    

                }
            }
            catch (System.Data.SqlClient.SqlException)
            {
                this.ценная_бумага_2TableAdapter.Fill(this.инвестированиеDataSet.Ценная_бумага_2);
                MessageBox.Show("Товар не можен быть удалён, так как он используется !!!",
               "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    }

