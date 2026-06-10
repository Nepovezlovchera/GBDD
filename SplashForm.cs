using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GBDD
{
    public partial class SplashForm : Form
    {
        public SplashForm()
        {
            InitializeComponent();
            this.Load += SplashForm_Load;
        }

        private void SplashForm_Load(object sender, EventArgs e)
        {
            // Настройка формы
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Настройка PictureBox (если есть)
            if (pictureBox1 != null)
            {
                pictureBox1.Dock = DockStyle.Fill;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                // Делаем label дочерними элементами PictureBox для прозрачности
                label1.Parent = pictureBox1;
                label2.Parent = pictureBox1;
                button1.Parent = pictureBox1;
            }

            // Настройка заголовка "ГИБДД" (label1)
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Times New Roman", 28, FontStyle.Bold);
            label1.TextAlign = ContentAlignment.MiddleCenter;

            // Настройка описания (label2)
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Times New Roman", 12);
            label2.TextAlign = ContentAlignment.MiddleCenter;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenMainForm();
        }

        private void OpenMainForm()
        {
            Main_form main_Form = new Main_form();
            main_Form.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Не используется
        }
        private void label2_Click(object sender, EventArgs e)
        {
            // Не используется
        }
    }
}