using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PixelApp.Data;
using PixelApp.Models;

namespace PixelApp.UI
{
    public class ProductListForm : Form
    {
        private readonly User _currentUser;
        private List<Product> _allProducts;
        private List<Product> _viewProducts;
        private DataGridView _grid;
        private TextBox _searchTextBox;
        private ComboBox _discountComboBox;
        private ComboBox _sortComboBox;
        private Label _userLabel;
        private Label _countLabel;
        private Button _addButton;
        private Button _editButton;
        private Button _deleteButton;
        private Button _ordersButton;
        private Button _logoutButton;
        private bool _isUpdating;
        private readonly Font _discountFont;

        public ProductListForm(User user)
        {
            _currentUser = user;
            _allProducts = new List<Product>();
            _viewProducts = new List<Product>();
            _discountFont = new Font("Arial", 14f, FontStyle.Bold);
            BuildUi();
            LoadProducts();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ClearGridImages();
            if (_discountFont != null)
            {
                _discountFont.Dispose();
            }
            base.OnFormClosed(e);
        }

        private void ClearGridImages()
        {
            foreach (DataGridViewRow row in _grid.Rows)
            {
                Image oldImage = row.Cells["Photo"].Value as Image;
                if (oldImage != null)
                {
                    oldImage.Dispose();
                    row.Cells["Photo"].Value = null;
                }
            }
        }

        private void BuildUi()
        {
            this.Text = "Каталог товаров — ООО «Пиксель»";
            this.Width = 1280;
            this.Height = 760;
            this.MinimumSize = new Size(1100, 650);
            StyleHelper.ApplyFormStyle(this);

            Panel topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 90;
            topPanel.Padding = new Padding(10);
            this.Controls.Add(topPanel);

            PictureBox logoBox = new PictureBox();
            logoBox.Image = Properties.Resources.logo;
            logoBox.SizeMode = PictureBoxSizeMode.Zoom;
            logoBox.Location = new Point(10, 10);
            logoBox.Size = new Size(120, 70);
            topPanel.Controls.Add(logoBox);

            Label titleLabel = new Label();
            titleLabel.Text = "Список товаров";
            titleLabel.Font = StyleHelper.TitleFont;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(150, 30);
            topPanel.Controls.Add(titleLabel);

            _userLabel = new Label();
            _userLabel.Text = _currentUser.FullName;
            _userLabel.Font = StyleHelper.BoldFont;
            _userLabel.AutoSize = false;
            _userLabel.TextAlign = ContentAlignment.MiddleRight;
            _userLabel.Dock = DockStyle.Right;
            _userLabel.Width = 420;
            topPanel.Controls.Add(_userLabel);

            Panel filterPanel = new Panel();
            filterPanel.Dock = DockStyle.Top;
            filterPanel.Height = 80;
            filterPanel.Padding = new Padding(10, 5, 10, 5);
            this.Controls.Add(filterPanel);

            Label searchLabel = new Label();
            searchLabel.Text = "Поиск";
            searchLabel.Location = new Point(10, 8);
            searchLabel.AutoSize = true;
            filterPanel.Controls.Add(searchLabel);

            _searchTextBox = new TextBox();
            _searchTextBox.Location = new Point(10, 35);
            _searchTextBox.Width = 340;
            _searchTextBox.TextChanged += FilterControlChanged;
            filterPanel.Controls.Add(_searchTextBox);

            Label sortLabel = new Label();
            sortLabel.Text = "Сортировка";
            sortLabel.Location = new Point(370, 8);
            sortLabel.AutoSize = true;
            filterPanel.Controls.Add(sortLabel);

            _sortComboBox = new ComboBox();
            _sortComboBox.Location = new Point(370, 35);
            _sortComboBox.Width = 260;
            _sortComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            _sortComboBox.Items.Add("Без сортировки");
            _sortComboBox.Items.Add("Цена по возрастанию");
            _sortComboBox.Items.Add("Цена по убыванию");
            _sortComboBox.Items.Add("Количество на складе по возрастанию");
            _sortComboBox.Items.Add("Количество на складе по убыванию");
            _sortComboBox.SelectedIndex = 0;
            _sortComboBox.SelectedIndexChanged += FilterControlChanged;
            filterPanel.Controls.Add(_sortComboBox);

            Label discountLabel = new Label();
            discountLabel.Text = "Скидка";
            discountLabel.Location = new Point(650, 8);
            discountLabel.AutoSize = true;
            filterPanel.Controls.Add(discountLabel);

            _discountComboBox = new ComboBox();
            _discountComboBox.Location = new Point(650, 35);
            _discountComboBox.Width = 200;
            _discountComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            _discountComboBox.Items.Add("Все диапазоны");
            _discountComboBox.Items.Add("0-9,99%");
            _discountComboBox.Items.Add("10-19,99%");
            _discountComboBox.Items.Add("20% и более");
            _discountComboBox.SelectedIndex = 0;
            _discountComboBox.SelectedIndexChanged += FilterControlChanged;
            filterPanel.Controls.Add(_discountComboBox);

            _countLabel = new Label();
            _countLabel.Location = new Point(880, 38);
            _countLabel.AutoSize = true;
            _countLabel.Font = StyleHelper.BoldFont;
            filterPanel.Controls.Add(_countLabel);

            Panel bottomPanel = new Panel();
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Height = 60;
            bottomPanel.Padding = new Padding(10);
            this.Controls.Add(bottomPanel);

            _addButton = new Button();
            _addButton.Text = "Добавить товар";
            _addButton.Width = 170;
            _addButton.Location = new Point(10, 12);
            StyleHelper.StyleButton(_addButton, true);
            _addButton.Click += AddButton_Click;
            bottomPanel.Controls.Add(_addButton);

            _editButton = new Button();
            _editButton.Text = "Редактировать";
            _editButton.Width = 160;
            _editButton.Location = new Point(190, 12);
            StyleHelper.StyleButton(_editButton, false);
            _editButton.Click += EditButton_Click;
            bottomPanel.Controls.Add(_editButton);

            _deleteButton = new Button();
            _deleteButton.Text = "Удалить";
            _deleteButton.Width = 130;
            _deleteButton.Location = new Point(360, 12);
            StyleHelper.StyleButton(_deleteButton, false);
            _deleteButton.Click += DeleteButton_Click;
            bottomPanel.Controls.Add(_deleteButton);

            _ordersButton = new Button();
            _ordersButton.Text = "Заказы";
            _ordersButton.Width = 130;
            _ordersButton.Location = new Point(500, 12);
            StyleHelper.StyleButton(_ordersButton, false);
            _ordersButton.Click += OrdersButton_Click;
            bottomPanel.Controls.Add(_ordersButton);

            _logoutButton = new Button();
            _logoutButton.Text = "Выйти";
            _logoutButton.Width = 130;
            _logoutButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _logoutButton.Location = new Point(bottomPanel.ClientSize.Width - 140, 12);
            StyleHelper.StyleButton(_logoutButton, false);
            _logoutButton.Click += LogoutButton_Click;
            bottomPanel.Controls.Add(_logoutButton);
            bottomPanel.Resize += (s, e) => { _logoutButton.Left = bottomPanel.ClientSize.Width - 140; };

            _grid = new DataGridView();
            _grid.Dock = DockStyle.Fill;
            StyleHelper.StyleGrid(_grid);
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.RowTemplate.Height = 110;
            _grid.CellFormatting += Grid_CellFormatting;
            _grid.CellPainting += Grid_CellPainting;
            _grid.CellDoubleClick += Grid_CellDoubleClick;
            _grid.SelectionChanged += Grid_SelectionChanged;
            this.Controls.Add(_grid);
            this.Controls.SetChildIndex(_grid, 0);

            BuildGridColumns();
            ApplyRoleRules();
        }

        private void BuildGridColumns()
        {
            _grid.Columns.Clear();

            DataGridViewImageColumn photoColumn = new DataGridViewImageColumn();
            photoColumn.Name = "Photo";
            photoColumn.HeaderText = "Фото";
            photoColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            photoColumn.FillWeight = 12;
            photoColumn.MinimumWidth = 120;
            _grid.Columns.Add(photoColumn);

            DataGridViewTextBoxColumn infoColumn = new DataGridViewTextBoxColumn();
            infoColumn.Name = "Info";
            infoColumn.HeaderText = "Описание товара";
            infoColumn.FillWeight = 48;
            infoColumn.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            _grid.Columns.Add(infoColumn);

            DataGridViewTextBoxColumn priceColumn = new DataGridViewTextBoxColumn();
            priceColumn.Name = "Price";
            priceColumn.HeaderText = "Цена";
            priceColumn.FillWeight = 16;
            _grid.Columns.Add(priceColumn);

            DataGridViewTextBoxColumn unitColumn = new DataGridViewTextBoxColumn();
            unitColumn.Name = "Unit";
            unitColumn.HeaderText = "Ед. изм.";
            unitColumn.FillWeight = 8;
            _grid.Columns.Add(unitColumn);

            DataGridViewTextBoxColumn stockColumn = new DataGridViewTextBoxColumn();
            stockColumn.Name = "Stock";
            stockColumn.HeaderText = "На складе";
            stockColumn.FillWeight = 8;
            _grid.Columns.Add(stockColumn);

            DataGridViewTextBoxColumn discountColumn = new DataGridViewTextBoxColumn();
            discountColumn.Name = "Discount";
            discountColumn.HeaderText = "Скидка";
            discountColumn.FillWeight = 10;
            discountColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            discountColumn.DefaultCellStyle.Font = _discountFont;
            _grid.Columns.Add(discountColumn);
        }

        private void ApplyRoleRules()
        {
            bool canManage = _currentUser.CanManageCatalog;
            bool isAdmin = _currentUser.IsAdmin;

            _searchTextBox.Visible = canManage;
            _sortComboBox.Visible = canManage;
            _discountComboBox.Visible = canManage;
            foreach (Control control in _searchTextBox.Parent.Controls)
            {
                if (control is Label)
                {
                    Label label = (Label)control;
                    if (label.Text == "Поиск" || label.Text == "Сортировка" || label.Text == "Скидка")
                    {
                        label.Visible = canManage;
                    }
                }
            }

            _addButton.Visible = isAdmin;
            _editButton.Visible = isAdmin;
            _deleteButton.Visible = isAdmin;
            _ordersButton.Visible = canManage;
        }

        private void LoadProducts()
        {
            try
            {
                _allProducts = Repository.GetProducts();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить товары.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterControlChanged(object sender, EventArgs e)
        {
            if (_isUpdating)
            {
                return;
            }
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            IEnumerable<Product> query = _allProducts;

            if (_currentUser.CanManageCatalog)
            {
                string search = _searchTextBox.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(search))
                {
                    string[] parts = search.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    query = query.Where(p => MatchAllParts(p, parts));
                }

                string discount = _discountComboBox.SelectedItem == null ? "Все диапазоны" : _discountComboBox.SelectedItem.ToString();
                if (discount == "0-9,99%")
                {
                    query = query.Where(p => p.DiscountPercent >= 0 && p.DiscountPercent < 10m);
                }
                else if (discount == "10-19,99%")
                {
                    query = query.Where(p => p.DiscountPercent >= 10m && p.DiscountPercent < 20m);
                }
                else if (discount == "20% и более")
                {
                    query = query.Where(p => p.DiscountPercent >= 20m);
                }

                string sort = _sortComboBox.SelectedItem == null ? "Без сортировки" : _sortComboBox.SelectedItem.ToString();
                if (sort == "Цена по возрастанию")
                {
                    query = query.OrderBy(p => p.FinalPrice);
                }
                else if (sort == "Цена по убыванию")
                {
                    query = query.OrderByDescending(p => p.FinalPrice);
                }
                else if (sort == "Количество на складе по возрастанию")
                {
                    query = query.OrderBy(p => p.StockQuantity);
                }
                else if (sort == "Количество на складе по убыванию")
                {
                    query = query.OrderByDescending(p => p.StockQuantity);
                }
            }

            _viewProducts = query.ToList();
            ShowProducts();
        }

        private bool MatchAllParts(Product product, string[] parts)
        {
            string haystack = (product.ProductArticle + " " + product.ProductName + " " + product.CategoryName + " " + product.Description + " " + product.ManufacturerName + " " + product.SupplierName + " " + product.UnitName).ToLower();
            foreach (string part in parts)
            {
                if (!haystack.Contains(part))
                {
                    return false;
                }
            }
            return true;
        }

        private void ShowProducts()
        {
            _isUpdating = true;
            int selectedId = GetSelectedProductId();
            ClearGridImages();
            _grid.Rows.Clear();
            foreach (Product product in _viewProducts)
            {
                int rowIndex = _grid.Rows.Add();
                DataGridViewRow row = _grid.Rows[rowIndex];
                row.Tag = product;
                row.Cells["Photo"].Value = StyleHelper.LoadProductImage(product.PhotoPath);
                row.Cells["Info"].Value = BuildInfoText(product);
                row.Cells["Price"].Value = product.Price;
                row.Cells["Unit"].Value = product.UnitName;
                row.Cells["Stock"].Value = product.StockQuantity;
                row.Cells["Discount"].Value = product.DiscountPercent > 0 ? product.DiscountPercent.ToString("0.##") + "%" : "0%";

                ApplyRowStyle(row, product);

                if (product.ProductId == selectedId)
                {
                    row.Selected = true;
                }
            }
            if (_grid.SelectedRows.Count == 0 && _grid.Rows.Count > 0)
            {
                _grid.ClearSelection();
            }
            _countLabel.Text = "Показано: " + _viewProducts.Count + " из " + _allProducts.Count;
            _isUpdating = false;
        }

        private string BuildInfoText(Product product)
        {
            string text = product.CategoryName + " | " + product.ProductName;
            text += Environment.NewLine + "Описание товара: " + (string.IsNullOrWhiteSpace(product.Description) ? "нет" : product.Description);
            text += Environment.NewLine + "Производитель: " + product.ManufacturerName;
            text += Environment.NewLine + "Поставщик: " + product.SupplierName;
            text += Environment.NewLine + "Цена: " + StyleHelper.FormatMoney(product.Price);
            return text;
        }

        private void ApplyRowStyle(DataGridViewRow row, Product product)
        {
            Color backColor = Color.White;
            if (product.StockQuantity == 0)
            {
                backColor = StyleHelper.OutOfStockBackground;
            }
            else if (product.DiscountPercent > 20m)
            {
                backColor = StyleHelper.DiscountBackground;
            }

            row.DefaultCellStyle.BackColor = backColor;
            row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 210, 225);

            // скидка выделяем цветом блока
            if (product.DiscountPercent > 20m)
            {
                row.Cells["Discount"].Style.BackColor = StyleHelper.DiscountBackground;
            }
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            DataGridViewRow row = _grid.Rows[e.RowIndex];
            Product product = row.Tag as Product;
            if (product == null)
            {
                return;
            }
            if (_grid.Columns[e.ColumnIndex].Name == "Price")
            {
                e.Value = StyleHelper.FormatMoney(product.FinalPrice);
                e.FormattingApplied = true;
            }
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            if (_grid.Columns[e.ColumnIndex].Name != "Price")
            {
                return;
            }
            DataGridViewRow row = _grid.Rows[e.RowIndex];
            Product product = row.Tag as Product;
            if (product == null)
            {
                return;
            }

            e.PaintBackground(e.CellBounds, true);

            if (product.HasDiscount)
            {
                string oldPrice = StyleHelper.FormatMoney(product.Price);
                string newPrice = StyleHelper.FormatMoney(product.FinalPrice);

                Rectangle oldRect = new Rectangle(e.CellBounds.Left + 5, e.CellBounds.Top + 20, e.CellBounds.Width - 10, 25);
                Rectangle newRect = new Rectangle(e.CellBounds.Left + 5, e.CellBounds.Top + 48, e.CellBounds.Width - 10, 25);

                TextRenderer.DrawText(e.Graphics, oldPrice, StyleHelper.DefaultFont, oldRect, StyleHelper.OldPriceColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                Size oldSize = TextRenderer.MeasureText(oldPrice, StyleHelper.DefaultFont);
                int lineY = oldRect.Top + oldRect.Height / 2;
                using (Pen strikePen = new Pen(StyleHelper.OldPriceColor, 2))
                {
                    e.Graphics.DrawLine(strikePen, oldRect.Left, lineY, oldRect.Left + Math.Min(oldSize.Width, oldRect.Width), lineY);
                }

                TextRenderer.DrawText(e.Graphics, newPrice, StyleHelper.DefaultFont, newRect, Color.Black, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
            else
            {
                string price = StyleHelper.FormatMoney(product.Price);
                TextRenderer.DrawText(e.Graphics, price, StyleHelper.DefaultFont, e.CellBounds, Color.Black, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }

            e.Handled = true;
        }

        private int GetSelectedProductId()
        {
            if (_grid.SelectedRows.Count == 0)
            {
                return 0;
            }
            Product product = _grid.SelectedRows[0].Tag as Product;
            if (product == null)
            {
                return 0;
            }
            return product.ProductId;
        }

        private Product GetSelectedProduct()
        {
            if (_grid.SelectedRows.Count == 0)
            {
                return null;
            }
            return _grid.SelectedRows[0].Tag as Product;
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = _grid.SelectedRows.Count > 0;
            _editButton.Enabled = _currentUser.IsAdmin && hasSelection;
            _deleteButton.Enabled = _currentUser.IsAdmin && hasSelection;
        }

        private void Grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            if (!_currentUser.IsAdmin)
            {
                return;
            }
            OpenEditForm(GetSelectedProduct());
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            OpenEditForm(null);
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            Product product = GetSelectedProduct();
            if (product == null)
            {
                MessageBox.Show("Выберите товар для редактирования.", "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            OpenEditForm(product);
        }

        private void OpenEditForm(Product product)
        {
            if (!_currentUser.IsAdmin)
            {
                return;
            }
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is ProductEditForm)
                {
                    openForm.Activate();
                    MessageBox.Show("Окно редактирования товара уже открыто.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            try
            {
                ProductEditForm form = new ProductEditForm(product);
                DialogResult result = form.ShowDialog(this);
                if (result == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть форму товара.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            Product product = GetSelectedProduct();
            if (product == null)
            {
                MessageBox.Show("Выберите товар для удаления.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult confirm = MessageBox.Show("Удалить товар «" + product.ProductName + "»?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                return;
            }
            try
            {
                if (Repository.ProductUsedInOrders(product.ProductId))
                {
                    MessageBox.Show("Нельзя удалить товар, который присутствует в заказе.", "Удаление запрещено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string photoPath = product.PhotoPath;
                Repository.DeleteProduct(product.ProductId);
                TryDeletePhotoFile(photoPath, 0);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить товар.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TryDeletePhotoFile(string photoPath, int excludeProductId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(photoPath))
                {
                    return;
                }
                string fileName = System.IO.Path.GetFileName(photoPath);
                if (string.Equals(fileName, "picture.png", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
                if (Repository.IsPhotoUsedByOtherProduct(photoPath, excludeProductId))
                {
                    return;
                }
                string fullPath = StyleHelper.GetImageFullPath(photoPath);
                if (fullPath != null && System.IO.File.Exists(fullPath))
                {
                    // удаляем только из папки приложения (Resources\images)
                    string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                    if (fullPath.StartsWith(baseDir, StringComparison.OrdinalIgnoreCase))
                    {
                        System.IO.File.Delete(fullPath);
                    }
                }
            }
            catch
            {
                // не критично для работы приложения
            }
        }

        private void OrdersButton_Click(object sender, EventArgs e)
        {
            try
            {
                OrdersListForm form = new OrdersListForm(_currentUser);
                form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть список заказов.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}





