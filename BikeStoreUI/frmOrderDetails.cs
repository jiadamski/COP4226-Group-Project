using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BikeStore.Classes;
using boCustomer = BikeStore.Classes.Customer;
using boProduct = BikeStore.Classes.Product;

namespace BikeStore
{
    public partial class frmOrderDetails : Form
    {
        private readonly int? salesOrderId;
        private int? selectedProductId = null;
        private bool initializingForm = true;
        private readonly BindingList<OrderDetailItem> basket = new BindingList<OrderDetailItem>();
        public int? SavedOrderId { get; private set; }



        public frmOrderDetails()
        {
            InitializeComponent();
        }

        public frmOrderDetails(int orderId) : this()
        {
            salesOrderId = orderId;
        }

        private void cboPymtMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                bool isCreditCard = Order.IsCreditCardPayment(cboPymtMethod.Text);

                lblApprovalCode.Visible = isCreditCard;
                txtCCApprovalCode.Visible = isCreditCard;

                if (!isCreditCard)
                    txtCCApprovalCode.Clear();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmOrderDetails.cboPymtMethod_SelectedIndexChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmOrderDetails_Load(object sender, EventArgs e)
        {
            try
            {
                LoadCustomers();
                ConfigureOrderItemsGrid();

                ApplyGridStyle(dgvProducts);

                lblTax.Text = $"Sales Tax ({Order.SALES_TAX_RATE:P2})";

                if (!salesOrderId.HasValue)
                {
                    lblOrderNumber_1.Text = "Automatic";

                    dtpOrderDate.Value = DateTime.Today;
                    dtpDueDate.Value = DateTime.Today;
                    dtpShipDate.Value = DateTime.Today;
                    dtpShipDate.Checked = false;

                    cboStatus.SelectedIndex = 0;
                }
                else
                {
                    LoadOrder(salesOrderId.Value);
                    cboPymtMethod.SelectedIndex = -1;
                    this.Text = "Bike Store | Edit Order";
                    btnProcessOrder.Text = "Update Order";
                }

                nudItemQuantity.Minimum = 1;
                nudItemQuantity.Maximum = Order.MAX_PRODUCT_QUANTITY;
                nudItemQuantity.Value = 1;

                nudItemQuantity.Visible = false;
                lblUnitPrice_1.Visible = false;
                btnAddToOrder.Enabled = false;

                cboPymtMethod_SelectedIndexChanged(cboPymtMethod, EventArgs.Empty);

                CalculateOrderTotals();
                UpdateCartButtons();
                initializingForm = false;
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmOrderDetails.frmOrderDetails_Load");
                MessageBox.Show("Unable to initialize order form: " + ex.Message, "Order Details", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void LoadCustomers()
        {
            var customers = boCustomer.GetCustomers()
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .GroupBy(c => c.CustomerId)
                .Select(g => g.First())
                .Select(c => new
                {
                    CustomerID = c.CustomerId,

                    CustomerName = string.Join(" ",
                        new[]
                        {
                    c.FirstName,
                    c.MiddleName,
                    c.LastName
                        }.Where(n =>
                            !string.IsNullOrWhiteSpace(n)))
                })
                .ToList();

            cboCustomer.DataSource = null;
            cboCustomer.Items.Clear();

            cboCustomer.DisplayMember = "CustomerName";
            cboCustomer.ValueMember = "CustomerID";
            cboCustomer.DataSource = customers;

            cboCustomer.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboCustomer.SelectedIndex = -1;
        }


        private void LoadCustomerAddresses(int customerId, OrderDetails historicalOrder = null)
        {
            boCustomer customer = new boCustomer();

            customer.GetCustomerByID(customerId);
            customer.LoadAddresses();

            var addresses = customer.Addresses
                .OrderBy(a => a.AddressLine1)
                .Select(a => new
                {
                    AddressID = a.AddressId,

                    FullAddress = string.Join(", ",
                        new[]
                        {
                    a.AddressLine1,
                    a.AddressLine2,
                    a.City,
                    a.StateProvince,
                    a.PostalCode
                        }.Where(s =>
                            !string.IsNullOrWhiteSpace(s)))
                })
                .ToList();

            if (historicalOrder != null && historicalOrder.CustomerID == customerId)
            {
                if (historicalOrder.BillToAddressID.HasValue && historicalOrder.HistoricalBillingAddress != null && !addresses.Any(a => a.AddressID == historicalOrder.BillToAddressID.Value))
                    addresses.Add(new { AddressID = historicalOrder.BillToAddressID.Value, FullAddress = historicalOrder.HistoricalBillingAddress });
                if (historicalOrder.ShipToAddressID.HasValue && historicalOrder.HistoricalShippingAddress != null && !addresses.Any(a => a.AddressID == historicalOrder.ShipToAddressID.Value))
                    addresses.Add(new { AddressID = historicalOrder.ShipToAddressID.Value, FullAddress = historicalOrder.HistoricalShippingAddress });
            }

            cboBillAddress.DisplayMember = "FullAddress";
            cboBillAddress.ValueMember = "AddressID";
            cboBillAddress.DataSource = addresses;

            cboBillAddress.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboBillAddress.SelectedIndex = -1;

            cboShipAddress.DisplayMember = "FullAddress";
            cboShipAddress.ValueMember = "AddressID";
            cboShipAddress.DataSource = addresses.ToList();

            cboShipAddress.DropDownStyle = ComboBoxStyle.DropDownList;

            cboShipAddress.SelectedIndex = -1;
        }


        private void LoadOrder(int orderId)
        {
            var order = Order.GetOrderDetails(orderId);

            lblOrderNumber_1.Text =
                order.SalesOrderNumber;

            dtpOrderDate.Value = order.OrderDate;
            dtpDueDate.Value = order.DueDate;

            dtpShipDate.Checked =
                order.ShipDate.HasValue;

            if (order.ShipDate.HasValue)
            {
                dtpShipDate.Value = order.ShipDate.Value;
            }

            chkOnlineOrder.Checked =
                order.OnlineOrderFlag;

            cboStatus.SelectedIndex = order.Status - 1;

            cboCustomer.SelectedValue =
                order.CustomerID;

            LoadCustomerAddresses(order.CustomerID, order);

            cboBillAddress.SelectedValue =
                order.BillToAddressID;

            cboShipAddress.SelectedValue =
                order.ShipToAddressID;

            if (!string.IsNullOrWhiteSpace(order.ShipMethod) &&
                !cboShippingMethod.Items.Contains(order.ShipMethod))
            {
                cboShippingMethod.Items.Add(order.ShipMethod);
            }

            cboShippingMethod.SelectedItem =
                order.ShipMethod;

            txtComment.Text = order.Comment;

            txtCCApprovalCode.Text =
                order.CreditCardApprovalCode;

            basket.Clear();

            foreach (var item in order.Items)
            {
                basket.Add(new OrderDetailItem
                {
                    ProductID = item.ProductID,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    SalesOrderDetailID = item.SalesOrderDetailID,
                    UnitPriceDiscount = item.UnitPriceDiscount,
                    UnitPrice = item.UnitPrice
                });
            }

            CalculateOrderTotals();

            dgvOrderItems.ClearSelection();
            dgvOrderItems.CurrentCell = null;

            UpdateCartButtons();
        }


        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cboCustomer.SelectedValue is int customerId)
                {
                    LoadCustomerAddresses(customerId);
                }
                else
                {
                    cboBillAddress.DataSource = null;
                    cboShipAddress.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                if (initializingForm) throw;
                cboBillAddress.DataSource = null;
                cboShipAddress.DataSource = null;
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmOrderDetails.cboCustomer_SelectedIndexChanged");
                MessageBox.Show("Unable to load customer addresses: " + ex.Message, "Order Details", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void SearchProducts()
        {
            try
            {
                string searchText =
                    txtProductName.Text.Trim();

                var products = boProduct
                    .SearchProducts(name: searchText)
                    .OrderBy(p => p.Name)
                    .Select(p => new
                    {
                        ProductID = p.ProductId,
                        ProductName = p.Name,
                        UnitPrice = p.ListPrice
                    })
                    .ToList();

                dgvProducts.DataSource = null;
                dgvProducts.DataSource = products;

                ConfigureProductsGrid();

                dgvProducts.ClearSelection();
                dgvProducts.CurrentCell = null;
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmOrderDetails.SearchProducts");
                MessageBox.Show(
                    "Unable to search products: " + ex.Message,
                    "Product Search",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void ApplyGridStyle(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;

            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;

            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            grid.GridColor = Color.FromArgb(220, 224, 230);
            grid.RowsDefaultCellStyle.BackColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 244, 248);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9);

            grid.DefaultCellStyle.ForeColor = Color.FromArgb(32, 36, 42);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(32, 36, 42);
            grid.RowTemplate.Height = 28;

            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 28;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(201, 207, 216);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(32, 36, 42);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(201, 207, 216);
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(32, 36, 42);
        }



        private void ConfigureProductsGrid()
        {
            dgvProducts.AutoGenerateColumns = true;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ApplyGridStyle(dgvProducts);
            dgvProducts.ColumnHeadersHeight = 35;

            if (dgvProducts.Columns.Contains("ProductID"))
            {
                dgvProducts.Columns["ProductID"].HeaderText = "Product ID";
                dgvProducts.Columns["ProductID"].FillWeight = 20;
            }

            if (dgvProducts.Columns.Contains("ProductName"))
            {
                dgvProducts.Columns["ProductName"].HeaderText = "Product Name";
                dgvProducts.Columns["ProductName"].FillWeight = 65;
            }

            if (dgvProducts.Columns.Contains("UnitPrice"))
            {
                var column = dgvProducts.Columns["UnitPrice"];
                column.HeaderText = "Unit Price";
                column.FillWeight = 25;
                column.DefaultCellStyle.Format = "C2";
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void btnSearchProduct_Click(object sender, EventArgs e)
        {
            try
            {
                SearchProducts();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmOrderDetails.btnSearchProduct_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                bool productSelected = dgvProducts.SelectedRows.Count > 0;

                nudItemQuantity.Visible = productSelected;
                lblUnitPrice_1.Visible = productSelected;
                btnAddToOrder.Enabled = productSelected;

                if (!productSelected)
                {
                    selectedProductId = null;
                    lblUnitPrice_1.Text = "";
                    return;
                }

                DataGridViewRow row = dgvProducts.SelectedRows[0];

                if (row.Cells["ProductID"].Value == null || row.Cells["UnitPrice"].Value == null)
                    return;

                int productId = Convert.ToInt32(row.Cells["ProductID"].Value);

                if (selectedProductId != productId)
                {
                    selectedProductId = productId;
                    nudItemQuantity.Value = 1;
                }

                decimal unitPrice = Convert.ToDecimal(row.Cells["UnitPrice"].Value);

                lblUnitPrice_1.Text = Order.CalculateLineTotal(unitPrice, (int)nudItemQuantity.Value).ToString("C2");
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmOrderDetails.dgvProducts_SelectionChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void txtProductName_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    SearchProducts();

                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmOrderDetails.txtProductName_KeyDown");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void nudItemQuantity_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvProducts.SelectedRows.Count == 0)
                {
                    lblUnitPrice_1.Text = "";
                    return;
                }

                decimal unitPrice = Convert.ToDecimal(dgvProducts.SelectedRows[0].Cells["UnitPrice"].Value);

                decimal lineTotal = Order.CalculateLineTotal(unitPrice, (int)nudItemQuantity.Value);

                lblUnitPrice_1.Text = lineTotal.ToString("C2");
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmOrderDetails.nudItemQuantity_ValueChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void ConfigureOrderItemsGrid()
        {
            dgvOrderItems.AutoGenerateColumns = true;
            dgvOrderItems.DataSource = basket;

            dgvOrderItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ApplyGridStyle(dgvOrderItems);

            dgvOrderItems.ColumnHeadersHeight = 35;

            if (dgvOrderItems.Columns.Contains("SalesOrderDetailID"))
                dgvOrderItems.Columns["SalesOrderDetailID"].Visible = false;
            if (dgvOrderItems.Columns.Contains("UnitPriceDiscount"))
                dgvOrderItems.Columns["UnitPriceDiscount"].Visible = false;

            if (dgvOrderItems.Columns.Contains("ProductID"))
                dgvOrderItems.Columns["ProductID"].Visible = false;

            if (dgvOrderItems.Columns.Contains("ProductName"))
            {
                dgvOrderItems.Columns["ProductName"].HeaderText = "Product Name";
                dgvOrderItems.Columns["ProductName"].FillWeight = 55;
            }

            if (dgvOrderItems.Columns.Contains("Quantity"))
            {
                dgvOrderItems.Columns["Quantity"].HeaderText = "Qty";
                dgvOrderItems.Columns["Quantity"].FillWeight = 15;
            }

            if (dgvOrderItems.Columns.Contains("UnitPrice"))
            {
                var column = dgvOrderItems.Columns["UnitPrice"];

                column.HeaderText = "Unit Price";
                column.FillWeight = 20;
                column.DefaultCellStyle.Format = "C2";
            }

            if (dgvOrderItems.Columns.Contains("LineTotal"))
            {
                var column = dgvOrderItems.Columns["LineTotal"];

                column.HeaderText = "Line Total";
                column.FillWeight = 20;
                column.DefaultCellStyle.Format = "C2";
            }

            dgvOrderItems.ClearSelection();
            dgvOrderItems.CurrentCell = null;
        }

        private void btnAddToOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProducts.SelectedRows.Count == 0)
                    return;

                DataGridViewRow selectedRow = dgvProducts.SelectedRows[0];

                int productId = Convert.ToInt32(selectedRow.Cells["ProductID"].Value);

                string productName = Convert.ToString(selectedRow.Cells["ProductName"].Value);

                decimal unitPrice = Convert.ToDecimal(selectedRow.Cells["UnitPrice"].Value);

                int quantity = Convert.ToInt32(nudItemQuantity.Value);

                if (!Order.ValidateQuantity(quantity))
                {
                    MessageBox.Show($"Quantity must be between 1 and {Order.MAX_PRODUCT_QUANTITY}.", "Quantity Limit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                OrderDetailItem existingItem = basket.FirstOrDefault(item => item.ProductID == productId && item.UnitPrice == unitPrice && item.UnitPriceDiscount == 0m);

                if (!Order.ValidateQuantity(basket.Where(item => item.ProductID == productId).Sum(item => item.Quantity) + quantity))
                {
                    MessageBox.Show("Maximum quantity per product exceeded.", "Quantity Limit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (existingItem != null)
                {
                    if (!Order.ValidateQuantity(existingItem.Quantity + quantity))
                    {
                        MessageBox.Show($"The maximum quantity per product is {Order.MAX_PRODUCT_QUANTITY}.", "Quantity Limit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    existingItem.Quantity += quantity;

                    basket.ResetBindings();
                }
                else
                {
                    basket.Add(new OrderDetailItem
                    {
                        ProductID = productId,
                        ProductName = productName,
                        Quantity = quantity,
                        UnitPrice = unitPrice
                    });
                }

                CalculateOrderTotals();

                dgvProducts.ClearSelection();
                dgvProducts.CurrentCell = null;

                nudItemQuantity.Value = 1;

                btnAddToOrder.Enabled = false;

                dgvOrderItems.ClearSelection();
                dgvOrderItems.CurrentCell = null;

                UpdateCartButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmOrderDetails.btnAddToOrder_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private OrderTotals GetOrderTotals()
        {
            return Order.CalculateTotals(basket);
        }

        private void CalculateOrderTotals()
        {
            var totals = GetOrderTotals();

            lblSubtotal_1.Text = totals.Subtotal.ToString("C2");
            lblTax_1.Text = totals.Tax.ToString("C2");
            lblShipping_1.Text = totals.Shipping.ToString("C2");

            lblTotalDue_1.Text = totals.TotalDue.ToString("C2");
        }

        private OrderDetailItem GetSelectedCartItem()
        {
            if (dgvOrderItems.SelectedRows.Count == 0)
                return null;

            return dgvOrderItems.SelectedRows[0].DataBoundItem as OrderDetailItem;
        }



        private void UpdateCartButtons()
        {
            bool itemSelected = GetSelectedCartItem() != null;

            btnEditItem.Enabled = itemSelected;
            btnRemoveItem.Enabled = itemSelected;
            btnClearItems.Enabled = basket.Count > 0;
        }

        private void btnEditItem_Click(object sender, EventArgs e)
        {
            try
            {
                OrderDetailItem item = GetSelectedCartItem();

                if (item == null)
                    return;

                using (Form editForm = new Form())
                {
                    editForm.Text = "Edit Item Quantity";
                    editForm.StartPosition = FormStartPosition.CenterParent;
                    editForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                    editForm.ClientSize = new Size(300, 135);
                    editForm.MaximizeBox = false;
                    editForm.MinimizeBox = false;

                    Label lblQuantity = new Label
                    {
                        Text = "Quantity:",
                        Location = new Point(20, 25),
                        AutoSize = true
                    };

                    NumericUpDown nudQuantity = new NumericUpDown
                    {
                        Location = new Point(110, 22),
                        Width = 150,
                        Minimum = 1,
                        Maximum = Order.MAX_PRODUCT_QUANTITY,
                        Value = Math.Min(item.Quantity, Order.MAX_PRODUCT_QUANTITY)
                    };

                    Button btnSave = new Button
                    {
                        Text = "Save",
                        Location = new Point(110, 75),
                        DialogResult = DialogResult.OK
                    };

                    Button btnCancel = new Button
                    {
                        Text = "Cancel",
                        Location = new Point(195, 75),
                        DialogResult = DialogResult.Cancel
                    };

                    editForm.Controls.Add(lblQuantity);
                    editForm.Controls.Add(nudQuantity);
                    editForm.Controls.Add(btnSave);
                    editForm.Controls.Add(btnCancel);

                    editForm.AcceptButton = btnSave;
                    editForm.CancelButton = btnCancel;

                    if (editForm.ShowDialog(this) == DialogResult.OK)
                    {
                        item.Quantity = (int)nudQuantity.Value;

                        basket.ResetBindings();
                        CalculateOrderTotals();
                    }
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmOrderDetails.btnEditItem_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            try
            {
                OrderDetailItem item = GetSelectedCartItem();

                if (item == null)
                    return;

                DialogResult result = MessageBox.Show($"Remove {item.ProductName} from the order?", "Confirm Remove Item", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

                if (result != DialogResult.Yes)
                    return;

                basket.Remove(item);

                CalculateOrderTotals();

                dgvOrderItems.ClearSelection();
                dgvOrderItems.CurrentCell = null;

                UpdateCartButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmOrderDetails.btnRemoveItem_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearItems_Click(object sender, EventArgs e)
        {
            try
            {
                if (basket.Count == 0)
                    return;

                DialogResult result = MessageBox.Show("Are you sure you want to remove all items from this order?", "Confirm Clear Items", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

                if (result != DialogResult.Yes)
                    return;

                basket.Clear();

                CalculateOrderTotals();
                UpdateCartButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmOrderDetails.btnClearItems_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOrderItems_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                UpdateCartButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmOrderDetails.dgvOrderItems_SelectionChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Are you sure you want to cancel?", "Cancel Order", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

                if (result == DialogResult.Yes)
                {
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmOrderDetails.btnCancel_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private bool ValidateOrder()
        {
            var order = GetOrderInput();

            var error = Order.ValidateOrder(order, basket);
            string message;
            string title;
            Control focusControl = null;

            switch (error)
            {
                case OrderValidationError.None:
                    return true;
                case OrderValidationError.MissingCustomer:
                    message = "Please select a customer.";
                    title = "Missing Customer";
                    focusControl = cboCustomer;
                    break;

                case OrderValidationError.MissingAddress:
                    message = "Please select both billing and shipping addresses.";
                    title = "Missing Address";
                    break;

                case OrderValidationError.EmptyOrder:
                    message = "Please add at least one product to the order.";
                    title = "Empty Order";
                    break;

                case OrderValidationError.MissingStatus:
                    message = "Please select an order status.";
                    title = "Missing Status";
                    break;

                case OrderValidationError.InvalidDueDate:
                    message = "The due date cannot be earlier than the order date.";
                    title = "Invalid Due Date";
                    break;

                case OrderValidationError.MissingPaymentMethod:
                    message = "Please select a payment method.";
                    title = "Missing Payment Method";
                    focusControl = cboPymtMethod;
                    break;

                case OrderValidationError.MissingApprovalCode:
                    message = "Please enter the credit card approval code.";
                    title = "Missing Approval Code";
                    focusControl = txtCCApprovalCode;
                    break;

                case OrderValidationError.MissingShippingMethod:
                    message = "Please select a shipping method.";
                    title = "Missing Shipping Method";
                    focusControl = cboShippingMethod;
                    break;

                case OrderValidationError.InvalidShippingDate:
                    message = "The shipping date cannot be earlier than the order date.";
                    title = "Invalid Shipping Date";
                    focusControl = dtpShipDate;
                    break;

                case OrderValidationError.InvalidQuantity:
                    message = $"Product quantities must be between 1 and {Order.MAX_PRODUCT_QUANTITY}.";
                    title = "Invalid Quantity";
                    break;

                default:
                    message = "The order contains invalid information.";
                    title = "Invalid Order";
                    break;
            }

            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focusControl?.Focus();
            return false;
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            
        }


        private OrderValidation GetOrderInput()
        {
            return new OrderValidation
            {
                IsEditing = salesOrderId.HasValue,
                CustomerID = cboCustomer.SelectedValue as int?,
                BillToAddressID = cboBillAddress.SelectedValue as int?,
                ShipToAddressID = cboShipAddress.SelectedValue as int?,
                ItemCount = basket.Count,
                Status = cboStatus.SelectedIndex >= 0 ? (byte?)(cboStatus.SelectedIndex + 1) : null,
                OrderDate = dtpOrderDate.Value,
                DueDate = dtpDueDate.Value,
                ShipDate = dtpShipDate.Checked ? (DateTime?)dtpShipDate.Value : null,
                PaymentMethod = cboPymtMethod.SelectedIndex >= 0 ? cboPymtMethod.Text : null,
                CreditCardApprovalCode = txtCCApprovalCode.Text,
                ShippingMethod = cboShippingMethod.SelectedIndex >= 0 ? cboShippingMethod.Text : null
            };
        }

        private int SaveOrder()
        {
            if (salesOrderId.HasValue) throw new InvalidOperationException("An existing order cannot be created again.");
            return Order.SaveOrder(null, GetOrderInput(), chkOnlineOrder.Checked, txtComment.Text, basket);
        }

        private void UpdateOrder()
        {
            if (!salesOrderId.HasValue) throw new InvalidOperationException("No existing order was selected.");
            Order.SaveOrder(salesOrderId.Value, GetOrderInput(), chkOnlineOrder.Checked, txtComment.Text, basket);
        }

        private void btnProcessOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateOrder())
                    return;

                bool isEditing = salesOrderId.HasValue;

                string action = isEditing ? "update" : "process";

                DialogResult result = MessageBox.Show($"Are you sure you want to {action} this order?", "Confirm Order", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

                if (result != DialogResult.Yes)
                    return;

                try
                {
                    string orderNumber;

                    if (isEditing)
                    {
                        UpdateOrder();

                        SavedOrderId = salesOrderId.Value;
                        orderNumber = lblOrderNumber_1.Text;
                    }
                    else
                    {
                        int orderId = SaveOrder();

                        SavedOrderId = orderId;
                        orderNumber = $"SO{orderId}";
                    }

                    MessageBox.Show($"Order {orderNumber} was " + (isEditing ? "updated" : "processed") + " successfully!", "Order Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmOrderDetails.btnProcessPayment_Click");
                    MessageBox.Show("Unable to save the order:\n\n" + ex.GetBaseException().Message, "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmOrderDetails.btnProcessPayment_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}