using BikeStore.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using dbCustomer = BikeStore.Classes.Customer;

namespace BikeStore
{
    public partial class frmCustomerManagement : Form
    {
        public frmCustomerManagement()
        {
            InitializeComponent();
        }

        private void frmCustomerManagement_Load(object sender, EventArgs e)
        {
            try
            {
                ConfigureDataGridView();
                LoadCustomers(initialLoad: true);
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.frmCustomerManagement_Load");
                MessageBox.Show("Unable to initialize the form: " + ex.Message, "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void ConfigureDataGridView()
        {
            dgvCustomers.AutoGenerateColumns = true;
            dgvCustomers.ReadOnly = true;

            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.AllowUserToResizeRows = false;

            dgvCustomers.MultiSelect = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.BorderStyle = BorderStyle.None;

            dgvCustomers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCustomers.GridColor = Color.FromArgb(220, 224, 230);
            dgvCustomers.RowTemplate.Height = 28;
            dgvCustomers.RowsDefaultCellStyle.BackColor =  Color.White;
            dgvCustomers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(233, 237, 243);
            dgvCustomers.DefaultCellStyle.Font =  new Font("Segoe UI", 9);
            dgvCustomers.DefaultCellStyle.ForeColor = Color.FromArgb(32, 36, 42);
            dgvCustomers.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCustomers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvCustomers.DefaultCellStyle.SelectionForeColor = Color.FromArgb(32, 36, 42);

            dgvCustomers.ColumnHeadersVisible = true;
            dgvCustomers.EnableHeadersVisualStyles = false;

            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCustomers.ColumnHeadersHeight = 35;
            dgvCustomers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(201, 207, 216);
            dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(32, 36, 42);
            dgvCustomers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvCustomers.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCustomers.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(201, 207, 216);
            dgvCustomers.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(32, 36, 42);
            dgvCustomers.RowHeadersVisible = false;
        }

        private void LoadCustomers(bool initialLoad = false)
        {
            try
            {
                List<dbCustomer> customers = dbCustomer.GetCustomers();

                DisplayCustomers(customers);
            }
            catch (Exception ex)
            {
                if (initialLoad) throw;
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.LoadCustomers");
                MessageBox.Show("Unable to load customers: " + ex.Message, "Customer Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayCustomers(List<dbCustomer> customers)
        {
            dgvCustomers.DataSource = customers
                .Select(c => new
                {
                    c.CustomerId,
                    c.FirstName,
                    c.MiddleName,
                    c.LastName,
                    c.CompanyName,
                    c.EmailAddress,
                    c.Phone,
                    c.SalesPerson
                })
                .ToList();

            ConfigureColumns();

            tslblTotalCustomers.Text = "Total Customers: " + customers.Count;

            dgvCustomers.ClearSelection();
            UpdateToolStripButtons();
        }

        private void ConfigureColumns()
        {
            dgvCustomers.Columns["CustomerId"].Visible = true;
            dgvCustomers.Columns["CustomerId"].HeaderText = "ID";
            dgvCustomers.Columns["FirstName"].HeaderText = "First Name";
            dgvCustomers.Columns["MiddleName"].HeaderText = "Middle Name";
            dgvCustomers.Columns["LastName"].HeaderText = "Last Name";
            dgvCustomers.Columns["CompanyName"].HeaderText = "Company";
            dgvCustomers.Columns["EmailAddress"].HeaderText = "Email Address";
            dgvCustomers.Columns["Phone"].HeaderText = "Phone";
            dgvCustomers.Columns["SalesPerson"].HeaderText = "Salesperson";
            dgvCustomers.Columns["CustomerId"].FillWeight = 40;
            dgvCustomers.Columns["FirstName"].FillWeight = 80;
            dgvCustomers.Columns["MiddleName"].FillWeight = 70;
            dgvCustomers.Columns["LastName"].FillWeight = 100;
            dgvCustomers.Columns["CompanyName"].FillWeight = 140;
            dgvCustomers.Columns["EmailAddress"].FillWeight = 170;
            dgvCustomers.Columns["Phone"].FillWeight = 100;
            dgvCustomers.Columns["SalesPerson"].FillWeight = 110;

            foreach (DataGridViewColumn column in dgvCustomers.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void SearchCustomers()
        {
            try
            {
                List<dbCustomer> customers =
                    dbCustomer.SearchCustomers(
                        txtCustomerID.Text,
                        txtCustomerFirstName.Text,
                        txtCustomerMiddleName.Text,
                        txtCustomerLastName.Text,
                        txtCustomerCompany.Text,
                        txtCustomerAddress.Text,
                        mtxtCustomerPhone.Text,
                        txtCustomerEmail.Text
                    );

                DisplayCustomers(customers);
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.SearchCustomers");
                MessageBox.Show("Unable to search customers: " + ex.Message, "Customer Search", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearSearch()
        {
            txtCustomerID.Clear();
            txtCustomerFirstName.Clear();
            txtCustomerMiddleName.Clear();
            txtCustomerLastName.Clear();
            txtCustomerCompany.Clear();
            txtCustomerAddress.Clear();
            mtxtCustomerPhone.Clear();
            txtCustomerEmail.Clear();

            LoadCustomers();

            txtCustomerID.Focus();
        }

        private dbCustomer GetSelectedCustomer()
        {
            if (dgvCustomers.SelectedRows.Count == 0)
                return null;

            int customerId = Convert.ToInt32(dgvCustomers.SelectedRows[0].Cells["CustomerId"].Value);

            dbCustomer customer = new dbCustomer();

            customer.GetCustomerByID(customerId);

            return customer;
        }

        private void UpdateToolStripButtons()
        {
            bool hasSelection = dgvCustomers.SelectedRows.Count > 0;

            tsbEdit.Enabled = hasSelection;
            tsbDelete.Enabled = hasSelection;
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                UpdateToolStripButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.dgvCustomers_SelectionChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbSearch_Click(object sender, EventArgs e)
        {
            try
            {
                SearchCustomers();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.tsbSearch_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbClear_Click(object sender, EventArgs e)
        {
            try
            {
                ClearSearch();
                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.tsbClear_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                LoadCustomers();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.tsbRefresh_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (frmCustomerDetails form = new frmCustomerDetails())
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadCustomers();
                    }
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.tsbAdd_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbEdit_Click(object sender, EventArgs e)
        {
            try
            {
                dbCustomer customer = GetSelectedCustomer();

                if (customer == null)
                {
                    MessageBox.Show("No customer selected.", "Edit Customer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (frmCustomerDetails form = new frmCustomerDetails(customer.CustomerId))
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadCustomers();
                    }
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.tsbEdit_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbDelete_Click(object sender, EventArgs e)
        {
            try
            {
                dbCustomer customer = GetSelectedCustomer();

                if (customer == null)
                    return;

                DialogResult result = MessageBox.Show("Are you sure you want to permanently delete " + customer.GetFullName() + "?", "Delete Customer", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

                if (result != DialogResult.Yes)
                    return;

                customer.DeleteCustomer();

                LoadCustomers();

                MessageBox.Show("Customer deleted successfully.", "Customer Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.tsbDelete_Click");
                MessageBox.Show("Unable to delete customer: " + ex.Message, "Customer Management",  MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.tsbClose_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnableSearchButtons()
        {
            if (!String.IsNullOrEmpty(txtCustomerID.Text) || !String.IsNullOrWhiteSpace(txtCustomerFirstName.Text) || !String.IsNullOrWhiteSpace(txtCustomerMiddleName.Text) || !String.IsNullOrWhiteSpace(txtCustomerLastName.Text) || !String.IsNullOrWhiteSpace(txtCustomerCompany.Text) || !String.IsNullOrWhiteSpace(txtCustomerAddress.Text) || mtxtCustomerPhone.MaskedTextProvider.AssignedEditPositionCount > 0 || !String.IsNullOrWhiteSpace(txtCustomerEmail.Text))
            {
                tsbSearch.Enabled = true;
                tsbClear.Enabled = true;
            }
            else
            {
                tsbSearch.Enabled = false;
                tsbClear.Enabled = false;
            }
        }

        private void txtCustomerID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.txtCustomerID_TextChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCustomerFirstName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.txtCustomerFirstName_TextChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCustomerMiddleName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.txtCustomerMiddleName_TextChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCustomerLastName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.txtCustomerLastName_TextChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCustomerCompany_TextChanged(object sender, EventArgs e)
        {
            try
            {
                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.txtCustomerCompany_TextChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCustomerAddress_TextChanged(object sender, EventArgs e)
        {
            try
            {
                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.txtCustomerAddress_TextChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCustomerEmail_TextChanged(object sender, EventArgs e)
        {
            try
            {
                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.txtCustomerEmail_TextChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mtxtCustomerPhone_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            try
            {
                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.mtxtCustomerPhone_MaskInputRejected");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mtxtCustomerPhone_TextChanged(object sender, EventArgs e)
        {
            try
            {
                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.mtxtCustomerPhone_TextChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtCustomerID_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmCustomerManagement.txtCustomerID_KeyPress");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}