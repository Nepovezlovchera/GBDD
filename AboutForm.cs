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
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
            this.Load += AboutForm_Load;
        }

        private void AboutForm_Load(object sender, EventArgs e)
        {
            // Заполняем информацию о программе
            lblTitle.Text = "ГИБДД - Система управления данными";
            lblVersion.Text = "Версия: 1.0";
            lblDeveloper.Text = "Разработчик: Сухаревский Александр";
            lblDescription.Text =
                "Программа предназначена для автоматизации учёта и управления данными\n" +
                "Государственной инспекции безопасности дорожного движения.\n\n" +
                "Основные функции:\n" +
                "• Учёт сотрудников, должностей и званий\n" +
                "• Учёт водителей и автомобилей\n" +
                "• Учёт угонов транспортных средств\n" +
                "• Формирование отчётов и гистограмм\n" +
                "• Поиск, фильтрация и сортировка данных\n\n" +
                "Разработано в рамках курсового проекта по дисциплине\n" +
                "Технологическая (проектно-технологическая) практика";
        }

        // Кнопка "OK" - закрывает форму
        private void btnOK_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblDescription_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblDeveloper_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblVersion_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblDate_Click(object sender, EventArgs e)
        {
            // Не используется
        }
    }
}