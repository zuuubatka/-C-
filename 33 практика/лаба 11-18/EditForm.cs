using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace лаба_11_18
{
    public partial class EditForm : Form
    {
        public EditForm()
        {
            InitializeComponent();
        }

        private void EditForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Ценная_бумага_2". При необходимости она может быть перемещена или удалена.
            this.ценная_бумага_2TableAdapter.Fill(this.инвестированиеDataSet.Ценная_бумага_2);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Инвестиция_3". При необходимости она может быть перемещена или удалена.
            this.инвестиция_3TableAdapter.Fill(this.инвестированиеDataSet.Инвестиция_3);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Компания_клиент_1". При необходимости она может быть перемещена или удалена.
            this.компания_клиент_1TableAdapter.Fill(this.инвестированиеDataSet.Компания_клиент_1);
            // Отключаем видимость кнопки отмены
            toolStripButton2.Visible = false;
            toolStripButton4.Visible = false;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainForm WWD = new MainForm();
            WWD.ShowDialog();
        }

        private void EditForm_Shown(object sender, EventArgs e)
        {
            summa();
        }
        private void summa()
        {
            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                double ab = Convert.ToDouble(dataGridView1.Rows[i].Cells[2].Value);
                double sm = Convert.ToDouble(dataGridView1.Rows[i].Cells[3].Value);
                //double kl = Convert.ToDouble(dataGridView3.Rows[i].Cells[4].Value);
                double summa = 0;
                summa = ab * sm;
                dataGridView1.Rows[i].Cells[7].Value = summa;
            }
        }

       

        private void bindingNavigatorMoveNextItem_Click(object sender, EventArgs e)
        {
            summa();
        }

        private void bindingNavigatorMoveLastItem_Click(object sender, EventArgs e)
        {
            summa();
        }

        private void bindingNavigatorMovePreviousItem_Click(object sender, EventArgs e)
        {
            summa();
        }

        private void bindingNavigatorMoveFirstItem_Click(object sender, EventArgs e)
        {
            summa();
        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            //кнопка добавить 
            // Блокируем кнопки навигации
            bindingNavigatorMovePreviousItem.Enabled = false;
            bindingNavigatorMoveFirstItem.Enabled = false;
            bindingNavigatorMoveNextItem.Enabled = false;
            bindingNavigatorMoveLastItem.Enabled = false;
            // Блокируем кнопки добавления и удаления
            bindingNavigatorAddNewItem.Enabled = false;
            bindingNavigatorDeleteItem.Enabled = false;
            // Блокируем второй BindingNavigator
            bindingNavigator2.Enabled = false;
            // Включаем видимость кнопки отмены
            toolStripButton2.Visible = true;
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            // Кнопка применить изменения
            try
            {
                // Проверяем введенные в поля данные на соответствие типам данных полей
                Validate();
                // Закрываем подключение с сервером
                компанияклиент1BindingSource.EndEdit();
                // Обновляем данные на сервере
                компания_клиент_1TableAdapter.Update(инвестированиеDataSet);
                // Делаем активными кнопки навигации
                bindingNavigatorMovePreviousItem.Enabled = true;
                bindingNavigatorMoveFirstItem.Enabled = true;
                bindingNavigatorMoveNextItem.Enabled = true;
                bindingNavigatorMoveLastItem.Enabled = true;
                // Делаем кнопку добавления активной
                bindingNavigatorAddNewItem.Enabled = true;
                // Делаем кнопку удаления активной
                bindingNavigatorDeleteItem.Enabled = true;
                // Делаем активным второй bindingNavigator
                bindingNavigator2.Enabled = true;
                // Отключаем видимость кнопки отмены
                toolStripButton2.Visible = false;
            }
            catch (System.Data.NoNullAllowedException)
            {
                MessageBox.Show("Не все обязательные поля заполнены !!!", "Ошибка",
                 MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
            //кнопка удаления
            // Вызываем форму подтверждения удаления
            Del f = new Del();
            f.ShowDialog();
            try
            {
                // Проверка, если нажата кнопка да, то удаляется выделенная запись
                bool DeleteBool = Del.DeleteBool;
                if (DeleteBool == true)
                {
                    компанияклиент1BindingSource.RemoveCurrent();
                    Validate();
                    компанияклиент1BindingSource.EndEdit();
                    // !!!!!!
                    //Если у вас нет AdapterManeger,
                    //то заменить его на TableAdapter и измените .UpdateAll на .Update
                    компания_клиент_1TableAdapter.Update(инвестированиеDataSet);


                }
            }
            catch (System.Data.SqlClient.SqlException)
            {
                this.ценная_бумага_2TableAdapter.Fill(this.инвестированиеDataSet.Ценная_бумага_2);
                MessageBox.Show("Товар не можен быть удалён, так как он используется !!!",
               "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            //кнопка отменить
            // Отменяем текущую операцию
            компанияклиент1BindingSource.CancelEdit();
            // Делаем активными кнопки навигации
            bindingNavigatorMovePreviousItem.Enabled = true;
            bindingNavigatorMoveFirstItem.Enabled = true;
            bindingNavigatorMoveNextItem.Enabled = true;
            bindingNavigatorMoveLastItem.Enabled = true;
            // Делаем кнопку добавления активной

            bindingNavigatorAddNewItem.Enabled = true;
            // Делаем кнопку удаления активной
            bindingNavigatorDeleteItem.Enabled = true;
            // Делаем активным второй bindingNavigator
            bindingNavigator2.Enabled = true;
        }

        private void bindingNavigatorAddNewItem1_Click(object sender, EventArgs e)
        {
            //кнопка добавить 2
            // Блокируем кнопки навигации
            bindingNavigatorMovePreviousItem.Enabled = false;
            bindingNavigatorMoveFirstItem.Enabled = false;
            bindingNavigatorMoveNextItem.Enabled = false;
            bindingNavigatorMoveLastItem.Enabled = false;
            // Блокируем кнопки добавления и удаления
            bindingNavigatorAddNewItem.Enabled = false;
            bindingNavigatorDeleteItem.Enabled = false;
            // Блокируем второй BindingNavigator
            bindingNavigator1.Enabled = false;
            // Включаем видимость кнопки отмены
            toolStripButton4.Visible = true;
        }

        private void bindingNavigatorDeleteItem1_Click(object sender, EventArgs e)
        {
            //кнопка удаления 2
            // Вызываем форму подтверждения удаления
            Del f = new Del();
            f.ShowDialog();
            try
            {
                // Проверка, если нажата кнопка да, то удаляется выделенная запись
                bool DeleteBool = Del.DeleteBool;
                if (DeleteBool == true)
                {
                    компанияклиент1BindingSource.RemoveCurrent();
                    Validate();
                    компанияклиент1BindingSource.EndEdit();
                    // !!!!!!
                    //Если у вас нет AdapterManeger,
                    //то заменить его на TableAdapter и измените .UpdateAll на .Update
                    инвестиция_3TableAdapter.Update(инвестированиеDataSet);


                }
            }
            catch (System.Data.SqlClient.SqlException)
            {
                this.ценная_бумага_2TableAdapter.Fill(this.инвестированиеDataSet.Ценная_бумага_2);
                MessageBox.Show("Товар не можен быть удалён, так как он используется !!!",
               "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            // Кнопка применить изменения
            try
            {
                // Проверяем введенные в поля данные на соответствие типам данных полей
                Validate();
                // Закрываем подключение с сервером
                компанияклиент1BindingSource.EndEdit();
                // Обновляем данные на сервере
                инвестиция_3TableAdapter.Update(инвестированиеDataSet);
                // Делаем активными кнопки навигации
                bindingNavigatorMovePreviousItem.Enabled = true;
                bindingNavigatorMoveFirstItem.Enabled = true;
                bindingNavigatorMoveNextItem.Enabled = true;
                bindingNavigatorMoveLastItem.Enabled = true;
                // Делаем кнопку добавления активной
                bindingNavigatorAddNewItem.Enabled = true;
                // Делаем кнопку удаления активной
                bindingNavigatorDeleteItem.Enabled = true;
                // Делаем активным второй bindingNavigator
                bindingNavigator2.Enabled = true;
                // Отключаем видимость кнопки отмены
                toolStripButton2.Visible = false;
            }
            catch (System.Data.NoNullAllowedException)
            {
                MessageBox.Show("Не все обязательные поля заполнены !!!", "Ошибка",
                 MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            //кнопка отменить 2
            // Отменяем текущую операцию
            компанияклиент1BindingSource.CancelEdit();
            

            // Делаем активными кнопки навигации
            bindingNavigatorMovePreviousItem.Enabled = true;
            bindingNavigatorMoveFirstItem.Enabled = true;
            bindingNavigatorMoveNextItem.Enabled = true;
            bindingNavigatorMoveLastItem.Enabled = true;
            // Делаем кнопку добавления активной

            bindingNavigatorAddNewItem.Enabled = true;
            // Делаем кнопку удаления активной
            bindingNavigatorDeleteItem.Enabled = true;
            // Делаем активным второй bindingNavigator
            bindingNavigator1.Enabled = true;
            toolStripButton4.Visible = false;
        }
    }
}
