using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ImageProcessingViolettaLab1
{
    public partial class Form1 : Form
    { // зображення та шлях до нього
        private Bitmap _sourceBitmap;
        private string _sourcePath;
        public Form1()
        {
            InitializeComponent();
            ConfigureUi();
      

        }
        private void ConfigureUi()
        {
            // режим відображення 
            pbOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            pbRedImage.SizeMode = PictureBoxSizeMode.Zoom;
            pbGreenImage.SizeMode = PictureBoxSizeMode.Zoom;
            pbBlueImage.SizeMode = PictureBoxSizeMode.Zoom;

            btnSplit.Enabled = false;// поки не додамо файл буде disabled
        }
        // відкриття зображення з файлу
        private void BtnOpenClicked(object sender, EventArgs e) => LoadImage();

        // розкладання 
        private void BtnSplitClicked(object sender, EventArgs e) => SplitAndSave();

        //завантаження вхідного зображення, також фільтрую файли
        private void LoadImage()
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Select Image";
                dialog.Filter = "Images|*.bmp;*.png;*.jpg;*.jpeg;*.tif;*.tiff";


                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                _sourcePath = dialog.FileName;

                // вивільняємо попередній Bitmap (якщо був), щоб не тримати ресурси
                _sourceBitmap?.Dispose();
                _sourceBitmap = new Bitmap(_sourcePath); // ініціалізація Bitmap з файлу

                // показуємо оригінальне зобр та активуємо кнопку розкладання
                pbOriginal.Image = _sourceBitmap;
                btnSplit.Enabled = true;
            }
        }

        // розкладання каналів і збереження результатів у файли
        private void SplitAndSave()
        {
            if (_sourceBitmap == null) return;

            //отримуємо три окремі зображення каналів
            var (r, g, b) = SplitChannels(_sourceBitmap);

            //відображаємо у PictureBox
            pbRedImage.Image = (Bitmap)r.Clone();
            pbGreenImage.Image = (Bitmap)g.Clone();
            pbBlueImage.Image = (Bitmap)b.Clone();

            // зберігаємо три файли поряд з оригіналом
            SaveChannels(r, g, b, _sourcePath);

            // вивільняємо тимчасові Bitmaps
            r.Dispose();
            g.Dispose();
            b.Dispose();

            MessageBox.Show("Результати збережено!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // піксельна обробка: формується по одному зображенню на кожен канал
        private static (Bitmap r, Bitmap g, Bitmap b) SplitChannels(Bitmap source)
        {
            int w = source.Width;
            int h = source.Height;

            var rBmp = new Bitmap(w, h);
            var gBmp = new Bitmap(w, h);
            var bBmp = new Bitmap(w, h);

            // проходимо всі пікселі, читаємо ARGB та записуємо R/G/B-версії
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    // зчитуємо колір пікселя
                    Color c = source.GetPixel(x, y);
                    int a = c.A, red = c.R, green = c.G, blue = c.B;

                    // для кожного вихідного зображення зберігаємо одну компоненту, інші занулюємо
                    rBmp.SetPixel(x, y, Color.FromArgb(a, red, 0, 0));   // R лишається, G=B=0
                    gBmp.SetPixel(x, y, Color.FromArgb(a, 0, green, 0)); // G лишається, R=B=0
                    bBmp.SetPixel(x, y, Color.FromArgb(a, 0, 0, blue));  // B лишається, R=G=0
                }
            }

            return (rBmp, gBmp, bBmp);
        }

        // збереження результатів у три файли 
        private static void SaveChannels(Bitmap r, Bitmap g, Bitmap b, string sourcePath)
        {
            string dir = Path.GetDirectoryName(sourcePath);
            string name = Path.GetFileNameWithoutExtension(sourcePath);
            const string ext = ".png"; // PNG 

            r.Save(Path.Combine(dir, $"{name}_R{ext}"));
            g.Save(Path.Combine(dir, $"{name}_G{ext}"));
            b.Save(Path.Combine(dir, $"{name}_B{ext}"));
        }

        // звільняємо ресурси при закритті форми
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _sourceBitmap?.Dispose();
        }
    }
}
