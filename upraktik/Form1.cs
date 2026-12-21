using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace upraktik
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Введите логин и пароль!";
                return;
            }

            User user = Auth.TryLogin(login, password);
            if (user == null)
            {
                lblMessage.Text = "Неверный логин или пароль";
                return;
            }

            // 🔑 Выбор формы по роли
            Form nextForm;
            if (user.Role == "admin")
                nextForm = new AdminForm(user);
            else
                nextForm = new UserForm(user);

            this.Hide();                 // прячем Form1
            nextForm.ShowDialog(this);   // открываем дочернюю модально
            this.Show();
        }
    }
}
