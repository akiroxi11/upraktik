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
    public partial class UserForm : Form
    {
        private User _currentUser;
        public UserForm()
        {
            InitializeComponent();
        }
        public UserForm(User user) : this()
        {
            _currentUser = user;
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Добро пожаловать, {_currentUser.Login}";
            LoadMyReviews();
        }
        private void LoadMyReviews()
        {
            var myReviews = DataStore.Reviews
                .Where(r => r.ClientLogin == _currentUser.Login)
                .Select(r => new
                {
                    Скорость = r.SpeedRating,
                    Качество = r.QualityRating,
                    Комментарий = r.Comment
                })
                .ToList();

            dgvReviews.DataSource = myReviews;
        }

        

        private void btnAddReview_Click_1(object sender, EventArgs e)
        {
            using (var addForm = new AddReviewForm(_currentUser))
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    LoadMyReviews(); // обновляем таблицу после добавления
                }
            }
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            this.Close(); 
        }
    }
}
