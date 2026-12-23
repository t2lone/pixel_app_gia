using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PixelApp.Data;
using PixelApp.Models;

namespace PixelApp.UI
{
    public class OrderEditForm : Form
    {
        private readonly Order _originalOrder;
        private TextBox _idTextBox;
        private TextBox _articleTextBox;
        private ComboBox _statusComboBox;
        private ComboBox _pickupComboBox;
        private DateTimePicker _orderDatePicker;
        private DateTimePicker _deliveryDatePicker;
        private Button _saveButton;
        private Button _cancelButton;

        public OrderEditForm(Order order)
        {
            _originalOrder = order;
            BuildUi();
            LoadLookups();
            LoadOrderData();
        }

        private void BuildUi()
        {
            this.Text = _originalOrder == null ? "Добавление заказа" : "Редактирование заказа";
            this.Width = 700;
            this.Height = 420;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            StyleHelper.ApplyFormStyle(this);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 7;
            layout.Padding = new Padding(20);
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 6; i++)
            {
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            }
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.Controls.Add(layout);

            int row = 0;
            AddLabel(layout, "ID заказа", 0, row);
            _idTextBox = new TextBox();
            _idTextBox.Dock = DockStyle.Fill;
            _idTextBox.ReadOnly = true;
            layout.Controls.Add(_idTextBox, 1, row);
            row++;

            AddLabel(layout, "Артикул заказа", 0, row);
            _articleTextBox = new TextBox();
            _articleTextBox.Dock = DockStyle.Fill;
            layout.Controls.Add(_articleTextBox, 1, row);
            row++;

            AddLabel(layout, "Статус заказа", 0, row);
            _statusComboBox = new ComboBox();
            _statusComboBox.Dock = DockStyle.Fill;
            _statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            layout.Controls.Add(_statusComboBox, 1, row);
            row++;

            AddLabel(layout, "Адрес пункта выдачи", 0, row);
            _pickupComboBox = new ComboBox();
            _pickupComboBox.Dock = DockStyle.Fill;
            _pickupComboBox.DropDownStyle = ComboBoxStyle.DropDown;
            _pickupComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            _pickupComboBox.AutoCompleteSource = AutoCompleteSource.ListItems;
            layout.Controls.Add(_pickupComboBox, 1, row);
            row++;

            AddLabel(layout, "Дата заказа", 0, row);
            _orderDatePicker = new DateTimePicker();
            _orderDatePicker.Dock = DockStyle.Fill;
            _orderDatePicker.Format = DateTimePickerFormat.Short;
            layout.Controls.Add(_orderDatePicker, 1, row);
            row++;

            AddLabel(layout, "Дата выдачи", 0, row);
            _deliveryDatePicker = new DateTimePicker();
            _deliveryDatePicker.Dock = DockStyle.Fill;
            _deliveryDatePicker.Format = DateTimePickerFormat.Short;
            layout.Controls.Add(_deliveryDatePicker, 1, row);
            row++;

            FlowLayoutPanel buttonsPanel = new FlowLayoutPanel();
            buttonsPanel.Dock = DockStyle.Fill;
            buttonsPanel.FlowDirection = FlowDirection.RightToLeft;
            layout.Controls.Add(buttonsPanel, 0, row);
            layout.SetColumnSpan(buttonsPanel, 2);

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

        private void LoadLookups()
        {
            List<LookupItem> statuses = Repository.GetStatuses();
            _statusComboBox.DataSource = statuses;
            _statusComboBox.DisplayMember = "Name";
            _statusComboBox.ValueMember = "Id";

            List<LookupItem> pickupPoints = Repository.GetPickupPoints();
            _pickupComboBox.DataSource = pickupPoints;
            _pickupComboBox.DisplayMember = "Name";
            _pickupComboBox.ValueMember = "Id";
        }

        private void LoadOrderData()
        {
            if (_originalOrder == null)
            {
                _idTextBox.Text = "(авто)";
                _orderDatePicker.Value = DateTime.Today;
                _deliveryDatePicker.Value = DateTime.Today;
                if (_statusComboBox.Items.Count > 0)
                {
                    _statusComboBox.SelectedIndex = 0;
                }
                return;
            }

            _idTextBox.Text = _originalOrder.OrderId.ToString();
            _articleTextBox.Text = _originalOrder.OrderArticle;
            _orderDatePicker.Value = _originalOrder.OrderDate;
            _deliveryDatePicker.Value = _originalOrder.DeliveryDate;

            SelectStatus(_originalOrder.StatusId);
            SelectPickup(_originalOrder.PickupPointId, _originalOrder.PickupAddress);
        }

        private void SelectStatus(int statusId)
        {
            for (int i = 0; i < _statusComboBox.Items.Count; i++)
            {
                LookupItem item = _statusComboBox.Items[i] as LookupItem;
                if (item != null && item.Id == statusId)
                {
                    _statusComboBox.SelectedIndex = i;
                    return;
                }
            }
        }

        private void SelectPickup(int pickupPointId, string address)
        {
            for (int i = 0; i < _pickupComboBox.Items.Count; i++)
            {
                LookupItem item = _pickupComboBox.Items[i] as LookupItem;
                if (item != null && item.Id == pickupPointId)
                {
                    _pickupComboBox.SelectedIndex = i;
                    return;
                }
            }
            _pickupComboBox.Text = address;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                string article = _articleTextBox.Text.Trim();
                string pickupAddress = _pickupComboBox.Text.Trim();
                DateTime orderDate = _orderDatePicker.Value.Date;
                DateTime deliveryDate = _deliveryDatePicker.Value.Date;

                if (string.IsNullOrWhiteSpace(article))
                {
                    MessageBox.Show("Введите артикул заказа.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _articleTextBox.Focus();
                    return;
                }
                if (article.Length > 20)
                {
                    MessageBox.Show("Артикул заказа не должен превышать 20 символов.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _articleTextBox.Focus();
                    return;
                }
                if (_statusComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите статус заказа.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(pickupAddress))
                {
                    MessageBox.Show("Введите адрес пункта выдачи.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _pickupComboBox.Focus();
                    return;
                }
                if (pickupAddress.Length > 255)
                {
                    MessageBox.Show("Адрес пункта выдачи не должен превышать 255 символов.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _pickupComboBox.Focus();
                    return;
                }
                if (deliveryDate < orderDate)
                {
                    MessageBox.Show("Дата выдачи не может быть раньше даты заказа.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int excludeId = _originalOrder == null ? 0 : _originalOrder.OrderId;
                if (Repository.OrderArticleExists(article, excludeId))
                {
                    MessageBox.Show("Заказ с таким артикулом уже существует.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _articleTextBox.Focus();
                    return;
                }

                int pickupPointId = Repository.EnsurePickupPoint(pickupAddress);

                Order order = new Order();
                order.OrderArticle = article;
                order.StatusId = ((LookupItem)_statusComboBox.SelectedItem).Id;
                order.PickupPointId = pickupPointId;
                order.OrderDate = orderDate;
                order.DeliveryDate = deliveryDate;

                if (_originalOrder == null)
                {
                    order.OrderId = Repository.GetNextOrderId();
                    Repository.InsertOrder(order);
                }
                else
                {
                    order.OrderId = _originalOrder.OrderId;
                    Repository.UpdateOrder(order);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить заказ.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

