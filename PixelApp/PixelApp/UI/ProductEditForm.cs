using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using PixelApp.Data;
using PixelApp.Models;

namespace PixelApp.UI
{
    public class ProductEditForm : Form
    {
        private readonly Product _originalProduct;
        private TextBox _idTextBox;
        private TextBox _articleTextBox;
        private TextBox _nameTextBox;
        private ComboBox _categoryComboBox;
        private TextBox _descriptionTextBox;
        private ComboBox _manufacturerComboBox;
        private ComboBox _supplierComboBox;
        private TextBox _priceTextBox;
        private ComboBox _unitComboBox;
        private TextBox _stockTextBox;
        private TextBox _discountTextBox;
        private PictureBox _photoPictureBox;
        private Button _selectPhotoButton;
        private Button _clearPhotoButton;
        private Button _saveButton;
        private Button _cancelButton;
        private string _selectedPhotoSourcePath;
        private string _currentPhotoRelativePath;
        private bool _photoChanged;

        public ProductEditForm(Product product)
        {
            _originalProduct = product;
            BuildUi();
            LoadLookups();
            LoadProductData();
        }

        private void BuildUi()
        {
            this.Text = _originalProduct == null ? "Добавление товара" : "Редактирование товара";
            this.Width = 860;
            this.Height = 700;
            this.MinimumSize = new Size(820, 650);
            StyleHelper.ApplyFormStyle(this);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 4;
            layout.RowCount = 11;
            layout.Padding = new Padding(15);
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            for (int i = 0; i < 10; i++)
            {
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            }
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.Controls.Add(layout);

            int row = 0;
            AddLabel(layout, "ID", 0, row);
            _idTextBox = AddTextBox(layout, 1, row);
            _idTextBox.ReadOnly = true;
            AddLabel(layout, "Артикул", 2, row);
            _articleTextBox = AddTextBox(layout, 3, row);
            row++;

            AddLabel(layout, "Наименование", 0, row);
            _nameTextBox = AddTextBox(layout, 1, row);
            layout.SetColumnSpan(_nameTextBox, 3);
            row++;

            AddLabel(layout, "Категория", 0, row);
            _categoryComboBox = AddCombo(layout, 1, row);
            AddLabel(layout, "Производитель", 2, row);
            _manufacturerComboBox = AddCombo(layout, 3, row);
            row++;

            AddLabel(layout, "Поставщик", 0, row);
            _supplierComboBox = AddCombo(layout, 1, row);
            AddLabel(layout, "Ед. измерения", 2, row);
            _unitComboBox = AddCombo(layout, 3, row);
            row++;

            AddLabel(layout, "Цена (руб.)", 0, row);
            _priceTextBox = AddTextBox(layout, 1, row);
            AddLabel(layout, "Количество на складе", 2, row);
            _stockTextBox = AddTextBox(layout, 3, row);
            row++;

            AddLabel(layout, "Скидка (%)", 0, row);
            _discountTextBox = AddTextBox(layout, 1, row);
            row++;

            AddLabel(layout, "Описание", 0, row);
            _descriptionTextBox = new TextBox();
            _descriptionTextBox.Multiline = true;
            _descriptionTextBox.ScrollBars = ScrollBars.Vertical;
            _descriptionTextBox.Dock = DockStyle.Fill;
            _descriptionTextBox.Font = StyleHelper.DefaultFont;
            layout.Controls.Add(_descriptionTextBox, 1, row);
            layout.SetColumnSpan(_descriptionTextBox, 3);
            layout.RowStyles[row] = new RowStyle(SizeType.Absolute, 100);
            row++;

            AddLabel(layout, "Фото товара", 0, row);
            Panel photoPanel = new Panel();
            photoPanel.Dock = DockStyle.Fill;
            layout.Controls.Add(photoPanel, 1, row);
            layout.SetColumnSpan(photoPanel, 3);
            layout.RowStyles[row] = new RowStyle(SizeType.Absolute, 260);

            _photoPictureBox = new PictureBox();
            _photoPictureBox.BorderStyle = BorderStyle.FixedSingle;
            _photoPictureBox.Location = new Point(0, 0);
            _photoPictureBox.Size = new Size(320, 220);
            _photoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            _photoPictureBox.BackColor = Color.White;
            photoPanel.Controls.Add(_photoPictureBox);

            _selectPhotoButton = new Button();
            _selectPhotoButton.Text = "Выбрать фото";
            _selectPhotoButton.Location = new Point(340, 10);
            _selectPhotoButton.Width = 170;
            StyleHelper.StyleButton(_selectPhotoButton, false);
            _selectPhotoButton.Click += SelectPhotoButton_Click;
            photoPanel.Controls.Add(_selectPhotoButton);

            _clearPhotoButton = new Button();
            _clearPhotoButton.Text = "Убрать фото";
            _clearPhotoButton.Location = new Point(340, 60);
            _clearPhotoButton.Width = 170;
            StyleHelper.StyleButton(_clearPhotoButton, false);
            _clearPhotoButton.Click += ClearPhotoButton_Click;
            photoPanel.Controls.Add(_clearPhotoButton);

            Label photoHint = new Label();
            photoHint.Text = "Фото будет уменьшено до 300x200 пикселей\nс сохранением пропорций.";
            photoHint.Location = new Point(340, 110);
            photoHint.Size = new Size(360, 60);
            photoPanel.Controls.Add(photoHint);

            row++;

            FlowLayoutPanel buttonsPanel = new FlowLayoutPanel();
            buttonsPanel.Dock = DockStyle.Fill;
            buttonsPanel.FlowDirection = FlowDirection.RightToLeft;
            layout.Controls.Add(buttonsPanel, 0, row);
            layout.SetColumnSpan(buttonsPanel, 4);

            _cancelButton = new Button();
            _cancelButton.Text = "Отмена";
            _cancelButton.Width = 140;
            StyleHelper.StyleButton(_cancelButton, false);
            _cancelButton.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            buttonsPanel.Controls.Add(_cancelButton);

            _saveButton = new Button();
            _saveButton.Text = "Сохранить";
            _saveButton.Width = 160;
            _saveButton.Margin = new Padding(0, 0, 10, 0);
            StyleHelper.StyleButton(_saveButton, true);
            _saveButton.Click += SaveButton_Click;
            buttonsPanel.Controls.Add(_saveButton);
        }

        private void AddLabel(TableLayoutPanel layout, string text, int column, int row)
        {
            Label label = new Label();
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(label, column, row);
        }

        private TextBox AddTextBox(TableLayoutPanel layout, int column, int row)
        {
            TextBox textBox = new TextBox();
            textBox.Dock = DockStyle.Fill;
            textBox.Font = StyleHelper.DefaultFont;
            layout.Controls.Add(textBox, column, row);
            return textBox;
        }

        private ComboBox AddCombo(TableLayoutPanel layout, int column, int row)
        {
            ComboBox comboBox = new ComboBox();
            comboBox.Dock = DockStyle.Fill;
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox.Font = StyleHelper.DefaultFont;
            layout.Controls.Add(comboBox, column, row);
            return comboBox;
        }

        private void LoadLookups()
        {
            _categoryComboBox.DataSource = Repository.GetLookup("categories", "category_id", "category_name");
            _categoryComboBox.DisplayMember = "Name";
            _categoryComboBox.ValueMember = "Id";

            _manufacturerComboBox.DataSource = Repository.GetLookup("manufacturers", "manufacturer_id", "manufacturer_name");
            _manufacturerComboBox.DisplayMember = "Name";
            _manufacturerComboBox.ValueMember = "Id";

            _supplierComboBox.DataSource = Repository.GetLookup("suppliers", "supplier_id", "supplier_name");
            _supplierComboBox.DisplayMember = "Name";
            _supplierComboBox.ValueMember = "Id";

            _unitComboBox.DataSource = Repository.GetLookup("units", "unit_id", "unit_name");
            _unitComboBox.DisplayMember = "Name";
            _unitComboBox.ValueMember = "Id";
        }

        private void LoadProductData()
        {
            if (_originalProduct == null)
            {
                _idTextBox.Text = "(авто)";
                _priceTextBox.Text = "0.00";
                _stockTextBox.Text = "0";
                _discountTextBox.Text = "0";
                _currentPhotoRelativePath = string.Empty;
                _photoPictureBox.Image = new Bitmap(Properties.Resources.picture);
                return;
            }

            _idTextBox.Text = _originalProduct.ProductId.ToString();
            _articleTextBox.Text = _originalProduct.ProductArticle;
            _articleTextBox.ReadOnly = true;
            _nameTextBox.Text = _originalProduct.ProductName;
            _descriptionTextBox.Text = _originalProduct.Description;
            _priceTextBox.Text = _originalProduct.Price.ToString("0.00", CultureInfo.InvariantCulture);
            _stockTextBox.Text = _originalProduct.StockQuantity.ToString();
            _discountTextBox.Text = _originalProduct.DiscountPercent.ToString("0.##", CultureInfo.InvariantCulture);
            _currentPhotoRelativePath = _originalProduct.PhotoPath;

            SelectComboValue(_categoryComboBox, _originalProduct.CategoryId);
            SelectComboValue(_manufacturerComboBox, _originalProduct.ManufacturerId);
            SelectComboValue(_supplierComboBox, _originalProduct.SupplierId);
            SelectComboValue(_unitComboBox, _originalProduct.UnitId);

            _photoPictureBox.Image = StyleHelper.LoadProductImage(_originalProduct.PhotoPath);
        }

        private void SelectComboValue(ComboBox comboBox, int value)
        {
            for (int i = 0; i < comboBox.Items.Count; i++)
            {
                LookupItem item = comboBox.Items[i] as LookupItem;
                if (item != null && item.Id == value)
                {
                    comboBox.SelectedIndex = i;
                    return;
                }
            }
        }

        private void SelectPhotoButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Выберите фото товара";
                dialog.Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        _selectedPhotoSourcePath = dialog.FileName;
                        using (Image source = Image.FromFile(_selectedPhotoSourcePath))
                        {
                            Image preview = StyleHelper.ResizeToFit(source, 300, 200);
                            Image old = _photoPictureBox.Image;
                            _photoPictureBox.Image = preview;
                            if (old != null)
                            {
                                old.Dispose();
                            }
                        }
                        _photoChanged = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Не удалось загрузить изображение.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ClearPhotoButton_Click(object sender, EventArgs e)
        {
            _selectedPhotoSourcePath = null;
            _currentPhotoRelativePath = string.Empty;
            _photoChanged = true;
            Image old = _photoPictureBox.Image;
            _photoPictureBox.Image = new Bitmap(Properties.Resources.picture);
            if (old != null)
            {
                old.Dispose();
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                Product product = BuildProductFromForm();
                if (product == null)
                {
                    return;
                }

                string oldPhoto = _originalProduct == null ? string.Empty : _originalProduct.PhotoPath;
                string newPhoto = SavePhotoIfNeeded(product.ProductArticle);
                if (newPhoto != null)
                {
                    product.PhotoPath = newPhoto;
                }
                else
                {
                    product.PhotoPath = _currentPhotoRelativePath;
                }

                if (_originalProduct == null)
                {
                    product.ProductId = Repository.GetNextProductId();
                    Repository.InsertProduct(product);
                }
                else
                {
                    product.ProductId = _originalProduct.ProductId;
                    Repository.UpdateProduct(product);
                }

                if (_photoChanged && !string.IsNullOrWhiteSpace(oldPhoto) && !string.Equals(oldPhoto, product.PhotoPath, StringComparison.OrdinalIgnoreCase))
                {
                    TryDeleteOldPhoto(oldPhoto, product.ProductId);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить товар.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Product BuildProductFromForm()
        {
            string article = _articleTextBox.Text.Trim();
            string name = _nameTextBox.Text.Trim();
            string description = _descriptionTextBox.Text.Trim();
            string priceText = _priceTextBox.Text.Trim().Replace(',', '.');
            string stockText = _stockTextBox.Text.Trim();
            string discountText = _discountTextBox.Text.Trim().Replace(',', '.');

            if (string.IsNullOrWhiteSpace(article))
            {
                MessageBox.Show("Введите артикул товара.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _articleTextBox.Focus();
                return null;
            }
            if (article.Length > 20)
            {
                MessageBox.Show("Артикул товара не должен превышать 20 символов.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _articleTextBox.Focus();
                return null;
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите наименование товара.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _nameTextBox.Focus();
                return null;
            }
            if (name.Length > 150)
            {
                MessageBox.Show("Наименование товара не должно превышать 150 символов.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _nameTextBox.Focus();
                return null;
            }
            if (description.Length > 500)
            {
                MessageBox.Show("Описание товара не должно превышать 500 символов.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _descriptionTextBox.Focus();
                return null;
            }
            if (_categoryComboBox.SelectedItem == null || _manufacturerComboBox.SelectedItem == null || _supplierComboBox.SelectedItem == null || _unitComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию, производителя, поставщика и единицу измерения.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            decimal price;
            if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out price) || price < 0)
            {
                MessageBox.Show("Цена должна быть числом не меньше 0.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _priceTextBox.Focus();
                return null;
            }

            int stock;
            if (!int.TryParse(stockText, out stock) || stock < 0)
            {
                MessageBox.Show("Количество на складе должно быть целым числом не меньше 0.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _stockTextBox.Focus();
                return null;
            }

            decimal discount;
            if (!decimal.TryParse(discountText, NumberStyles.Number, CultureInfo.InvariantCulture, out discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть числом от 0 до 100.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _discountTextBox.Focus();
                return null;
            }

            int excludeId = _originalProduct == null ? 0 : _originalProduct.ProductId;
            if (Repository.ProductArticleExists(article, excludeId))
            {
                MessageBox.Show("Товар с таким артикулом уже существует.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _articleTextBox.Focus();
                return null;
            }

            Product product = new Product();
            product.ProductArticle = article;
            product.ProductName = name;
            product.Description = description;
            product.CategoryId = ((LookupItem)_categoryComboBox.SelectedItem).Id;
            product.ManufacturerId = ((LookupItem)_manufacturerComboBox.SelectedItem).Id;
            product.SupplierId = ((LookupItem)_supplierComboBox.SelectedItem).Id;
            product.UnitId = ((LookupItem)_unitComboBox.SelectedItem).Id;
            product.Price = Math.Round(price, 2);
            product.StockQuantity = stock;
            product.DiscountPercent = Math.Round(discount, 2);
            return product;
        }

        private string SavePhotoIfNeeded(string article)
        {
            if (!_photoChanged)
            {
                return null;
            }
            if (string.IsNullOrWhiteSpace(_selectedPhotoSourcePath))
            {
                return string.Empty;
            }

            string safeArticle = MakeSafeFileName(article);
            string fileName = safeArticle + ".png";
            string relativePath = "images/" + fileName;
            string destDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "images");
            string destPath = Path.Combine(destDir, fileName);

            string sourcePath = _selectedPhotoSourcePath;
            string sourceFull = Path.GetFullPath(sourcePath);
            string destFull = Path.GetFullPath(destPath);
            if (string.Equals(sourceFull, destFull, StringComparison.OrdinalIgnoreCase))
            {
                string tempPath = Path.Combine(Path.GetTempPath(), "pixel_" + Guid.NewGuid().ToString("N") + ".png");
                File.Copy(sourceFull, tempPath, true);
                sourcePath = tempPath;
            }

            StyleHelper.SaveResizedImage(sourcePath, destPath, 300, 200);

            if (sourcePath.StartsWith(Path.GetTempPath(), StringComparison.OrdinalIgnoreCase) && File.Exists(sourcePath))
            {
                try
                {
                    File.Delete(sourcePath);
                }
                catch
                {
                }
            }

            return relativePath;
        }

        private string MakeSafeFileName(string name)
        {
            char[] invalid = Path.GetInvalidFileNameChars();
            string safe = name;
            foreach (char c in invalid)
            {
                safe = safe.Replace(c, '_');
            }
            safe = safe.Replace(' ', '_');
            if (string.IsNullOrWhiteSpace(safe))
            {
                safe = "product";
            }
            return safe;
        }

        private void TryDeleteOldPhoto(string oldPhotoPath, int productId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(oldPhotoPath))
                {
                    return;
                }
                string fileName = Path.GetFileName(oldPhotoPath);
                if (string.Equals(fileName, "picture.png", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
                if (Repository.IsPhotoUsedByOtherProduct(oldPhotoPath, productId))
                {
                    return;
                }
                string fullPath = StyleHelper.GetImageFullPath(oldPhotoPath);
                if (fullPath == null)
                {
                    return;
                }
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string full = Path.GetFullPath(fullPath);
                string baseFull = Path.GetFullPath(baseDir);
                if (full.StartsWith(baseFull, StringComparison.OrdinalIgnoreCase) && File.Exists(full))
                {
                    File.Delete(full);
                }
            }
            catch
            {
            }
        }
    }
}

