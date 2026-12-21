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
    public partial class AddReviewForm : Form
    {
        private User _currentUser;
        public AddReviewForm()
        {
            InitializeComponent();
        }
        public AddReviewForm(User user) : this()
        {
            _currentUser = user;
        }


        private void AddReviewForm_Load(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            string comment = txtComment.Text.Trim();

            // Комментарий обязателен
            if (string.IsNullOrEmpty(comment))
            {
                lblError.Text = "Введите комментарий";
                return;
            }

            // Создаём отзыв и добавляем в общее хранилище
            var review = new Review
            {
                ClientLogin = _currentUser.Login,
                SpeedRating = (int)numSpeed.Value,
                QualityRating = (int)numQuality.Value,
                Comment = comment
            };

            DataStore.Reviews.Add(review);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
