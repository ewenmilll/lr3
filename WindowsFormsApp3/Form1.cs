using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp3.FolderForModel;


namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        ModelDB db; // контекст базы данных
        List<Table_Motorbike > motorbikes; // список всех мотоциклов
        int currentIndex = 0; // текущая позиция (для первой плитки)
        int tilesCount = 2; // сколько плиток на форме (у вас может быть 2 или 3)

        public Form1()
        {
            InitializeComponent();
        }

        private void motorbikeTile1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            db = new ModelDB();
            // Важно: сортировка по ID, чтобы порядок был предсказуем
            motorbikes = db.Table_Motorbike.OrderBy(m => m.ID).ToList();
            currentIndex = 0; // обязательно начинаем с нуля
            ShowData();
        }

        private void ShowData()
        {
            if (motorbikes.Count == 0) return;

            // Заполняем первую плитку
            if (currentIndex < motorbikes.Count)
                tile1.Fill(motorbikes[currentIndex]);
            else
                tile1.Visible = false;

            // Заполняем вторую плитку
            if (currentIndex + 1 < motorbikes.Count)
                tile2.Fill(motorbikes[currentIndex + 1]);
            else
                tile2.Visible = false;

            // Управляем кнопками
            btnPrev.Enabled = (currentIndex > 0);
            btnNext.Enabled = (currentIndex + tilesCount < motorbikes.Count);
        }

        private void btnPrev_Click_1(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                ShowData();
            }
        }

        private void btnNext_Click_1(object sender, EventArgs e)
        {
            if (currentIndex + 2 < motorbikes.Count) // если 2 плитки
            {
                currentIndex++;
                ShowData();
            }
        }

        private void textBoxBrand_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonFilter_Click(object sender, EventArgs e)
        {
            var query = db.Table_Motorbike.AsQueryable();

            // Фильтр по бренду
            string brand = textBoxBrand.Text.Trim();
            if (!string.IsNullOrEmpty(brand))
            {
                query = query.Where(m => m.Brand.Contains(brand));
            }

            // Фильтр по цене (диапазон)
            int priceMin, priceMax;
            if (int.TryParse(textBoxPriceMin.Text, out priceMin))
            {
                query = query.Where(m => m.Price >= priceMin);
            }
            if (int.TryParse(textBoxPriceMax.Text, out priceMax))
            {
                query = query.Where(m => m.Price <= priceMax);
            }

            // Фильтр по пробегу
            int mileageMin, mileageMax;
            if (int.TryParse(textBoxMileageMin.Text, out mileageMin))
            {
                query = query.Where(m => m.Mileage >= mileageMin);
            }
            if (int.TryParse(textBoxMileageMax.Text, out mileageMax))
            {
                query = query.Where(m => m.Mileage <= mileageMax);
            }

            // Выполняем запрос и получаем список
            motorbikes = query.OrderBy(m => m.ID).ToList();
            currentIndex = 0;
            ShowData();
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            // Очищаем все текстовые поля
            textBoxBrand.Clear();
            textBoxPriceMin.Clear();
            textBoxPriceMax.Clear();
            textBoxMileageMin.Clear();
            textBoxMileageMax.Clear();

            // Восстанавливаем полный список
            motorbikes = db.Table_Motorbike.OrderBy(m => m.ID).ToList();
            currentIndex = 0;
            ShowData();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBoxPriceMin_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPriceMax_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxMileageMin_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxMileageMax_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
