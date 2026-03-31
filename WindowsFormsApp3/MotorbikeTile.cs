using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp3.FolderForModel; // если проект называется MotorbikeViewer

namespace WindowsFormsApp3
{
    public partial class MotorbikeTile : UserControl
    {
        public void Fill(Table_Motorbike moto)
{
    lblID.Text = moto.ID.ToString();
    lblModel.Text = moto.Model;
    lblBrand.Text = moto.Brand;
    lblPrice.Text = moto.Price.ToString() + " ₽";
    lblHorsepower.Text = moto.Horsepower.ToString() + " л.с.";
    lblMileage.Text = moto.Mileage.ToString() + " км";

    // Загрузка изображения из папки Pictures (добавим позже)
    string imagePath = System.IO.Path.Combine(Application.StartupPath, "Pictures", moto.Picture);
    if (System.IO.File.Exists(imagePath))
        picBox.Image = Image.FromFile(imagePath);
    else
        picBox.Image = null; // или заглушка
}
        public MotorbikeTile()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
