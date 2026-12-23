using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PixelApp.Data;
using PixelApp.Models;

namespace PixelApp.UI
{
    public class OrdersListForm : Form
    {
        private readonly User _currentUser;
        private DataGridView _grid;
        private Button _addButton;
        private Button _editButton;
        private Button _deleteButton;
        private Button _closeButton;
        private List<Order> _orders;

        public OrdersListForm(User user)
        {
            _currentUser = user;
            _orders = new List<Order>();
            BuildUi();
            LoadOrders();
        }

        private void BuildUi()
        {
            this.Text = "Список заказов — ООО «Пиксель»";
            this.Width = 1100;
            this.Height = 600;
            this.MinimumSize = new Size(900, 500);
            StyleHelper.ApplyFormStyle(this);

            Panel topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 70;
            topPanel.Padding = new Padding(10);
            this.Controls.Add(topPanel);

            Label titleLabel = new Label();
            titleLabel.Text = "Заказы";
            titleLabel.Font = StyleHelper.TitleFont;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(10, 20);
            topPanel.Controls.Add(titleLabel);

            Label userLabel = new Label();
            userLabel.Text = _currentUser.FullName;
            userLabel.Font = StyleHelper.BoldFont;
            userLabel.AutoSize = false;
            userLabel.Dock = DockStyle.Right;
            userLabel.TextAlign = ContentAlignment.MiddleRight;
            userLabel.Width = 400;
            topPanel.Controls.Add(userLabel);

            Panel bottomPanel = new Panel();
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Height = 60;
            bottomPanel.Padding = new Padding(10);
            this.Controls.Add(bottomPanel);

            _addButton = new Button();
            _addButton.Text = "Добавить заказ";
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

            _closeButton = new Button();
            _closeButton.Text = "Закрыть";
            _closeButton.Width = 130;
            _closeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _closeButton.Location = new Point(bottomPanel.ClientSize.Width - 140, 12);
            StyleHelper.StyleButton(_closeButton, false);
            _closeButton.Click += (s, e) => this.Close();
            bottomPanel.Controls.Add(_closeButton);
            bottomPanel.Resize += (s, e) => { _closeButton.Left = bottomPanel.ClientSize.Width - 140; };

            _grid = new DataGridView();
            _grid.Dock = DockStyle.Fill;
            StyleHelper.StyleGrid(_grid);
            _grid.CellDoubleClick += Grid_CellDoubleClick;
            _grid.SelectionChanged += (s, e) => UpdateButtons();
            this.Controls.Add(_grid);
            this.Controls.SetChildIndex(_grid, 0);

            BuildColumns();
            ApplyRoleRules();
        }

        private void BuildColumns()
        {
            _grid.Columns.Clear();
            _grid.Columns.Add("Article", "Артикул заказа");
            _grid.Columns.Add("Status", "Статус заказа");
            _grid.Columns.Add("Pickup", "Адрес пункта выдачи");
            _grid.Columns.Add("OrderDate", "Дата заказа");
            _grid.Columns.Add("DeliveryDate", "Дата выдачи");

            _grid.Columns["Article"].FillWeight = 18;
            _grid.Columns["Status"].FillWeight = 18;
            _grid.Columns["Pickup"].FillWeight = 34;
            _grid.Columns["OrderDate"].FillWeight = 15;
            _grid.Columns["DeliveryDate"].FillWeight = 15;
        }

        private void ApplyRoleRules()
        {
            bool isAdmin = _currentUser.IsAdmin;
            _addButton.Visible = isAdmin;
            _editButton.Visible = isAdmin;
            _deleteButton.Visible = isAdmin;
        }

        private void LoadOrders()
        {
            try
            {
                int selectedId = GetSelectedOrderId();
                _orders = Repository.GetOrders();
                _grid.Rows.Clear();
                foreach (Order order in _orders)
                {
                    int rowIndex = _grid.Rows.Add();
                    DataGridViewRow row = _grid.Rows[rowIndex];
                    row.Tag = order;
                    row.Cells["Article"].Value = order.OrderArticle;
                    row.Cells["Status"].Value = order.StatusName;
                    row.Cells["Pickup"].Value = order.PickupAddress;
                    row.Cells["OrderDate"].Value = order.OrderDate.ToString("dd.MM.yyyy");
                    row.Cells["DeliveryDate"].Value = order.DeliveryDate.ToString("dd.MM.yyyy");
                    if (order.OrderId == selectedId)
                    {
                        row.Selected = true;
                    }
                }
                if (_grid.SelectedRows.Count == 0 && _grid.Rows.Count > 0)
                {
                    _grid.Rows[0].Selected = true;
                }
                UpdateButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить заказы.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateButtons()
        {
            bool hasSelection = _grid.SelectedRows.Count > 0;
            _editButton.Enabled = _currentUser.IsAdmin && hasSelection;
            _deleteButton.Enabled = _currentUser.IsAdmin && hasSelection;
        }

        private int GetSelectedOrderId()
        {
            if (_grid.SelectedRows.Count == 0)
            {
                return 0;
            }
            Order order = _grid.SelectedRows[0].Tag as Order;
            if (order == null)
            {
                return 0;
            }
            return order.OrderId;
        }

        private Order GetSelectedOrder()
        {
            if (_grid.SelectedRows.Count == 0)
            {
                return null;
            }
            return _grid.SelectedRows[0].Tag as Order;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            OpenEditForm(null);
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            Order order = GetSelectedOrder();
            if (order == null)
            {
                MessageBox.Show("Выберите заказ для редактирования.", "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            OpenEditForm(order);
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
            OpenEditForm(GetSelectedOrder());
        }

        private void OpenEditForm(Order order)
        {
            if (!_currentUser.IsAdmin)
            {
                return;
            }
            try
            {
                OrderEditForm form = new OrderEditForm(order);
                DialogResult result = form.ShowDialog(this);
                if (result == DialogResult.OK)
                {
                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть форму заказа.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            Order order = GetSelectedOrder();
            if (order == null)
            {
                MessageBox.Show("Выберите заказ для удаления.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult confirm = MessageBox.Show("Удалить заказ «" + order.OrderArticle + "»?\nСостав заказа также будет удалён, товары останутся в каталоге.", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                return;
            }
            try
            {
                Repository.DeleteOrder(order.OrderId);
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить заказ.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
