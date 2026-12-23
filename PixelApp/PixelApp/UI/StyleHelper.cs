using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace PixelApp.UI
{
    public static class StyleHelper
    {
        public static readonly Color MainBackground = ColorTranslator.FromHtml("#F2F7FA");
        public static readonly Color AccentColor = ColorTranslator.FromHtml("#245C78");
        public static readonly Color DiscountBackground = ColorTranslator.FromHtml("#D9EAD3");
        public static readonly Color OutOfStockBackground = ColorTranslator.FromHtml("#D9D9D9");
        public static readonly Color OldPriceColor = ColorTranslator.FromHtml("#C00000");
        public static readonly Font DefaultFont = new Font("Arial", 12f, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Arial", 12f, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Arial", 14f, FontStyle.Bold);

        public static void ApplyFormStyle(Form form)
        {
            form.BackColor = MainBackground;
            form.Font = DefaultFont;
            form.StartPosition = FormStartPosition.CenterScreen;
            try
            {
                form.Icon = Properties.Resources.icon;
            }
            catch
            {
            }
        }

        public static void StyleButton(Button button, bool primary)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Height = 36;
            button.Cursor = Cursors.Hand;
            if (primary)
            {
                button.BackColor = AccentColor;
                button.ForeColor = Color.White;
            }
            else
            {
                button.BackColor = Color.White;
                button.ForeColor = Color.Black;
                button.FlatAppearance.BorderSize = 1;
                button.FlatAppearance.BorderColor = AccentColor;
            }
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = MainBackground;
            grid.BorderStyle = BorderStyle.None;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = AccentColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = BoldFont;
            grid.DefaultCellStyle.Font = DefaultFont;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 210, 225);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        public static string GetImageFullPath(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return null;
            }
            string clean = relativePath.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string path1 = Path.Combine(baseDir, clean);
            if (File.Exists(path1))
            {
                return path1;
            }
            string path2 = Path.Combine(baseDir, "Resources", clean);
            if (File.Exists(path2))
            {
                return path2;
            }
            string fileName = Path.GetFileName(clean);
            string path3 = Path.Combine(baseDir, "Resources", "images", fileName);
            if (File.Exists(path3))
            {
                return path3;
            }
            return null;
        }

        public static Image LoadProductImage(string relativePath)
        {
            string fullPath = GetImageFullPath(relativePath);
            if (fullPath != null)
            {
                try
                {
                    using (FileStream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                    {
                        using (Image img = Image.FromStream(stream))
                        {
                            return new Bitmap(img);
                        }
                    }
                }
                catch
                {
                }
            }
            return new Bitmap(Properties.Resources.picture);
        }

        public static Image ResizeToFit(Image source, int maxWidth, int maxHeight)
        {
            if (source == null)
            {
                return null;
            }
            double ratioX = (double)maxWidth / source.Width;
            double ratioY = (double)maxHeight / source.Height;
            double ratio = Math.Min(ratioX, ratioY);
            if (ratio > 1)
            {
                ratio = 1;
            }
            int newWidth = (int)(source.Width * ratio);
            int newHeight = (int)(source.Height * ratio);
            Bitmap bitmap = new Bitmap(newWidth, newHeight);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(source, 0, 0, newWidth, newHeight);
            }
            return bitmap;
        }

        public static void SaveResizedImage(string sourcePath, string destinationPath, int maxWidth, int maxHeight)
        {
            using (Image original = Image.FromFile(sourcePath))
            {
                using (Image resized = ResizeToFit(original, maxWidth, maxHeight))
                {
                    string dir = Path.GetDirectoryName(destinationPath);
                    if (!Directory.Exists(dir))
                    {
                        Directory.CreateDirectory(dir);
                    }
                    resized.Save(destinationPath, System.Drawing.Imaging.ImageFormat.Png);
                }
            }
        }

        public static string FormatMoney(decimal value)
        {
            return value.ToString("0.00") + " руб.";
        }
    }
}
