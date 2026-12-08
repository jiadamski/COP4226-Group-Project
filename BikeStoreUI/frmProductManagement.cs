using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using dbProduct = BikeStore.Classes.Product;

namespace BikeStore
{
    public partial class frmProductManagement : Form
    {
        public frmProductManagement()
        {
            InitializeComponent();
        }


        private void ConfigureDataGridView()
        {
            dgvProducts.AutoGenerateColumns = true;
            dgvProducts.ReadOnly = true;
            dgvProducts.MultiSelect = false;

            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AllowUserToResizeRows = false;

            dgvProducts.RowHeadersVisible = false;

            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;

            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvProducts.GridColor = Color.FromArgb(216, 222, 230);

            dgvProducts.EnableHeadersVisualStyles = false;

            dgvProducts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            dgvProducts.ColumnHeadersHeight = 35;

            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(201, 207, 216);

            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(32, 36, 42);
            dgvProducts.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvProducts.ColumnHeadersDefaultCellStyle.BackColor;
            dgvProducts.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor;

            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            dgvProducts.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvProducts.DefaultCellStyle.BackColor = Color.White;

            dgvProducts.DefaultCellStyle.ForeColor = Color.FromArgb(32, 36, 42);

            dgvProducts.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);

            dgvProducts.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(233, 237, 243);

            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);

            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.FromArgb(32, 36, 42);

            dgvProducts.RowTemplate.Height = 28;
        }


        private void ConfigureColumns()
        {
            dgvProducts.Columns["ProductId"].HeaderText = "ID";
            dgvProducts.Columns["Name"].HeaderText = "Product Name";
            dgvProducts.Columns["ProductNumber"].HeaderText = "Product Number";
            dgvProducts.Columns["CategoryName"].HeaderText = "Category";
            dgvProducts.Columns["ModelName"].HeaderText = "Model";
            dgvProducts.Columns["Color"].HeaderText = "Color";
            dgvProducts.Columns["StandardCost"].HeaderText = "Standard Cost";
            dgvProducts.Columns["ListPrice"].HeaderText = "List Price";
            dgvProducts.Columns["Size"].HeaderText = "Size";
            dgvProducts.Columns["Weight"].HeaderText = "Weight";

            dgvProducts.Columns["ProductCategoryId"].Visible = false;
            dgvProducts.Columns["ProductModelId"].Visible = false;
            dgvProducts.Columns["ThumbNailPhoto"].Visible = false;
            dgvProducts.Columns["ThumbnailPhotoFileName"].Visible = false;
            dgvProducts.Columns["SellStartDate"].Visible = false;
            dgvProducts.Columns["SellEndDate"].Visible = false;
            dgvProducts.Columns["DiscontinuedDate"].Visible = false;
            dgvProducts.Columns["ModifiedDate"].Visible = false;

            dgvProducts.Columns["ProductId"].DisplayIndex = 0;
            dgvProducts.Columns["Name"].DisplayIndex = 1;
            dgvProducts.Columns["ProductNumber"].DisplayIndex = 2;
            dgvProducts.Columns["CategoryName"].DisplayIndex = 3;
            dgvProducts.Columns["ModelName"].DisplayIndex = 4;
            dgvProducts.Columns["Color"].DisplayIndex = 5;
            dgvProducts.Columns["StandardCost"].DisplayIndex = 6;
            dgvProducts.Columns["ListPrice"].DisplayIndex = 7;
            dgvProducts.Columns["Size"].DisplayIndex = 8;
            dgvProducts.Columns["Weight"].DisplayIndex = 9;

            dgvProducts.Columns["ProductId"].FillWeight = 30;
            dgvProducts.Columns["Name"].FillWeight = 180;
            dgvProducts.Columns["ProductNumber"].FillWeight = 100;
            dgvProducts.Columns["CategoryName"].FillWeight = 110;
            dgvProducts.Columns["ModelName"].FillWeight = 130;
            dgvProducts.Columns["Color"].FillWeight = 60;
            dgvProducts.Columns["StandardCost"].FillWeight = 85;
            dgvProducts.Columns["ListPrice"].FillWeight = 85;
            dgvProducts.Columns["Size"].FillWeight = 40;
            dgvProducts.Columns["Weight"].FillWeight = 50;

            dgvProducts.Columns["StandardCost"].DefaultCellStyle.Format = "C2";
            dgvProducts.Columns["ListPrice"].DefaultCellStyle.Format = "C2";
            dgvProducts.Columns["Weight"].DefaultCellStyle.Format = "N2";

            foreach (DataGridViewColumn column in dgvProducts.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void LoadProducts()
        {
            DisplayProducts(dbProduct.GetProducts());
        }

        private void DisplayProducts(List<dbProduct> products)
        {
            dgvProducts.DataSource = products;

            ConfigureColumns();

            dgvProducts.ClearSelection();
            dgvProducts.CurrentCell = null;

            tslblTotalProducts.Text = "Total Products: " + products.Count;

            EnableProductButtons();
        }


        private void LoadSearchFilters()
        {
            cboProductCategory.DisplayMember = "Name";
            cboProductCategory.ValueMember = "ProductCategoryID";
            cboProductCategory.DataSource = dbProduct.GetCategories();
            cboProductCategory.SelectedIndex = -1;

            cboProductModel.DisplayMember = "Name";
            cboProductModel.ValueMember = "ProductModelID";
            cboProductModel.DataSource = dbProduct.GetModels();
            cboProductModel.SelectedIndex = -1;

            cboProductColor.DataSource = dbProduct.GetColors();
            cboProductColor.SelectedIndex = -1;
        }


        private void EnableProductButtons()
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                tsbEdit.Enabled = true;
                tsbDelete.Enabled = true;
            }
            else
            {
                tsbEdit.Enabled = false;
                tsbDelete.Enabled = false;
            }
        }

        private void EnableSearchButtons()
        {
            if(!string.IsNullOrEmpty(txtProductID.Text) || !string.IsNullOrWhiteSpace(txtProductName.Text) || !string.IsNullOrWhiteSpace(txtProductNumber.Text) || cboProductCategory.SelectedIndex != -1 || cboProductModel.SelectedIndex != -1 || cboProductColor.SelectedIndex != -1)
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

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                EnableProductButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductManagement.dgvProducts_SelectionChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtProductID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductManagement.txtProductID_TextChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtProductName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductManagement.txtProductName_TextChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtProductNumber_TextChanged(object sender, EventArgs e)
        {
            try
            {
                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductManagement.txtProductNumber_TextChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboProductCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductManagement.cboProductCategory_SelectedIndexChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboProductModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductManagement.cboProductModel_SelectedIndexChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboProductColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductManagement.cboProductColor_SelectedIndexChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmProductManagement_Load(object sender, EventArgs e)
        {
            try
            {
                ConfigureDataGridView();
                LoadSearchFilters();
                LoadProducts();

                EnableSearchButtons();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductManagement.frmProductManagement_Load");
                MessageBox.Show("The following error has occurred:\n" + ex.Message, "Error Loading Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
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
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductManagement.tsbClose_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchProducts()
        {
            int? categoryId = cboProductCategory.SelectedIndex != -1 ? (int?)cboProductCategory.SelectedValue : null;
            int? modelId = cboProductModel.SelectedIndex != -1 ? (int?)cboProductModel.SelectedValue : null;

            List<dbProduct> products = dbProduct.SearchProducts(
                txtProductID.Text.Trim(),
                txtProductName.Text.Trim(),
                txtProductNumber.Text.Trim(),
                categoryId,
                modelId,
                cboProductColor.Text.Trim()
            );

            DisplayProducts(products);
        }

        private void tsbSearch_Click(object sender, EventArgs e)
        {
            try
            {
                SearchProducts();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductManagement.tsbSearch_Click");
                MessageBox.Show("The following error has occurred:\n" + ex.Message, "Error Searching Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearSearchFields()
        {
            txtProductID.Clear();
            txtProductName.Clear();
            txtProductNumber.Clear();
            cboProductCategory.SelectedIndex = -1;
            cboProductModel.SelectedIndex = -1;
            cboProductColor.SelectedIndex = -1;

            EnableSearchButtons();
        }

        private void tsbClear_Click(object sender, EventArgs e)
        {
            try
            {
                ClearSearchFields();
                LoadProducts();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductManagement.tsbClear_Click");
                MessageBox.Show("The following error has occurred:\n" + ex.Message, "Error Loading Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                LoadProducts();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductManagement.tsbRefresh_Click");
                MessageBox.Show("The following error has occurred:\n" + ex.Message, "Error Refreshing Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtProductID_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductManagement.txtProductID_KeyPress");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenProductDetails(int? productId = null)
        {
            using (frmProductDetails detailsForm = productId.HasValue ? new frmProductDetails(productId.Value) : new frmProductDetails())
            {
                this.Hide();
                try
                {
                    if (detailsForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadProducts();
                        SelectProduct(detailsForm.ProductId);
                    }
                }
                finally
                {
                    this.Show();
                }
            }
        }

        private void SelectProduct(int productId)
        {
            dgvProducts.ClearSelection();

            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.Cells["ProductId"].Value != null && Convert.ToInt32(row.Cells["ProductId"].Value) == productId)
                {
                    dgvProducts.CurrentCell = row.Cells["ProductId"];
                    row.Selected = true;
                    dgvProducts.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }
        }

        private void tsbAdd_Click(object sender, EventArgs e)
        {
            try
            {
                OpenProductDetails();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductManagement.tsbAdd_Click");
                MessageBox.Show("The following error has occurred:\n" + ex.Message, "Error Adding Product", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbEdit_Click(object sender, EventArgs e)
        {
            try
            {
                int? productId = GetSelectedProductId();

                if (!productId.HasValue)
                {
                    MessageBox.Show("Please select a product.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                OpenProductDetails(productId.Value);
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductManagement.tsbEdit_Click");
                MessageBox.Show("The following error has occurred:\n" + ex.Message, "Error Editing Product", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? GetSelectedProductId()
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                return null;
            }

            return Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["ProductId"].Value);
        }
    }
}