using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;
using BindingNavigatorLab.DataModel;


namespace BindingNavigatorLab
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private ModelEF db = new ModelEF();

        private void StartLoadData()
        {
            // Загружаем данные
            var users = db.Users.Include(u => u.Roles).ToList();
            var roles = db.Roles.ToList();

            // Привязываем
            rolesBindingSource.DataSource = roles;
            usersBindingSource.DataSource = users;
        }

        private void SaveData()
        {
            try
            {
                db.SaveChanges();
                MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void first_NameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void first_NameLabel_Click(object sender, EventArgs e)
        {

        }

        private void loginLabel_Click(object sender, EventArgs e)
        {

        }

        private void loginTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void passwordLabel_Click(object sender, EventArgs e)
        {

        }

        private void passwordTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void role_NameLabel_Click(object sender, EventArgs e)
        {

        }

        private void role_NameComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StartLoadData();
        }

        private void usersBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Удалить запись?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Удаление происходит автоматически через BindingSource
                // Но нужно сохранить изменения
                SaveData();
            }
            else
            {
                // Отмена удаления
                usersBindingSource.CancelEdit();
            }
        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            if (rolesBindingSource.Count > 0)
            {
                role_NameComboBox.SelectedIndex = 0; // выбираем первую роль
            }
        }

        private void bindingNavigatorMoveLastItem_Click(object sender, EventArgs e)
        {

        }

        private void bindingNavigatorMoveNextItem_Click(object sender, EventArgs e)
        {

        }

        private void bindingNavigatorCountItem_Click(object sender, EventArgs e)
        {

        }

        private void bindingNavigatorPositionItem_Click(object sender, EventArgs e)
        {

        }

        private void bindingNavigatorMovePreviousItem_Click(object sender, EventArgs e)
        {

        }

        private void bindingNavigatorMoveFirstItem_Click(object sender, EventArgs e)
        {

        }

        private void usersBindingNavigator_RefreshItems(object sender, EventArgs e)
        {

        }
    }
}
