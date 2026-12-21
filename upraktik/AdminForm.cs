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
    public partial class AdminForm : Form
    {
        private User _currentUser;
        public AdminForm()
        {
            InitializeComponent();
        }
        public AdminForm(User user) : this()
        {
            _currentUser = user;
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Админ-панель — {_currentUser.Login}";
            InitFilterCombos();
            LoadAllReviews();
        }
        private void LoadAllReviews()
        {
            var reviews = DataStore.Reviews
                .Select(r => new
                {
                    Клиент = r.ClientLogin,
                    Скорость = r.SpeedRating,
                    Качество = r.QualityRating,
                    Комментарий = r.Comment
                })
                .ToList();

            dgvReviews.DataSource = reviews;
        }

        private void InitFilterCombos()
        {
            cmbClient.Items.Clear();
            cmbClient.Items.Add("(Все)");
            foreach (var u in DataStore.Users)
                cmbClient.Items.Add(u.Login);
            cmbClient.SelectedIndex = 0;

            cmbSpeed.Items.Clear();
            cmbSpeed.Items.Add("(Все)");
            for (int i = 5; i >= 1; i--)
                cmbSpeed.Items.Add(i.ToString());
            cmbSpeed.SelectedIndex = 0;

            cmbQuality.Items.Clear();
            cmbQuality.Items.Add("(Все)");
            for (int i = 5; i >= 1; i--)
                cmbQuality.Items.Add(i.ToString());
            cmbQuality.SelectedIndex = 0;
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            IEnumerable<Review> query = DataStore.Reviews;

            string client = cmbClient.SelectedItem?.ToString();
            if (client != "(Все)" && !string.IsNullOrEmpty(client))
                query = query.Where(r => r.ClientLogin == client);

            string speedStr = cmbSpeed.SelectedItem?.ToString();
            if (speedStr != "(Все)" && int.TryParse(speedStr, out int speed))
                query = query.Where(r => r.SpeedRating == speed);

            string qualityStr = cmbQuality.SelectedItem?.ToString();
            if (qualityStr != "(Все)" && int.TryParse(qualityStr, out int quality))
                query = query.Where(r => r.QualityRating == quality);

            var result = query
                .Select(r => new
                {
                    Клиент = r.ClientLogin,
                    Скорость = r.SpeedRating,
                    Качество = r.QualityRating,
                    Комментарий = r.Comment
                })
                .ToList();

            dgvReviews.DataSource = result;

            if (result.Count == 0)
                MessageBox.Show("По выбранным фильтрам отзывов нет.",
                    "Фильтр", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }





        private void btnApplyFilter_Click_1(object sender, EventArgs e)
        {
            IEnumerable<Review> query = DataStore.Reviews;

            string client = cmbClient.SelectedItem?.ToString();
            if (client != "(Все)" && !string.IsNullOrEmpty(client))
                query = query.Where(r => r.ClientLogin == client);

            string speedStr = cmbSpeed.SelectedItem?.ToString();
            if (speedStr != "(Все)" && int.TryParse(speedStr, out int speed))
                query = query.Where(r => r.SpeedRating == speed);

            string qualityStr = cmbQuality.SelectedItem?.ToString();
            if (qualityStr != "(Все)" && int.TryParse(qualityStr, out int quality))
                query = query.Where(r => r.QualityRating == quality);

            var result = query
                .Select(r => new
                {
                    Клиент = r.ClientLogin,
                    Скорость = r.SpeedRating,
                    Качество = r.QualityRating,
                    Комментарий = r.Comment
                })
                .ToList();

            dgvReviews.DataSource = result;

            if (result.Count == 0)
                MessageBox.Show("По выбранным фильтрам отзывов нет.",
                    "Фильтр", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            cmbClient.SelectedIndex = 0;
            cmbSpeed.SelectedIndex = 0;
            cmbQuality.SelectedIndex = 0;
            LoadAllReviews();
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}    
