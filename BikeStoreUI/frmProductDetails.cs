using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using dbProduct = BikeStore.Classes.Product;

namespace BikeStore
{
    public partial class frmProductDetails : Form
    {
        private dbProduct product;
        private bool isEditMode;
        private int editProductId;
        private static readonly CultureInfo PriceCulture = CultureInfo.GetCultureInfo("en-US");

        private static bool TryParsePrice(string text, out decimal value)
        {
            return decimal.TryParse(text, NumberStyles.Currency, PriceCulture, out value);
        }

        private decimal GetPrice(TextBox textBox, decimal original)
        {
            decimal value = decimal.Parse(textBox.Text, NumberStyles.Currency, PriceCulture);
            // Preserve existing four-decimal prices when the displayed value is unchanged.
            if (isEditMode && value == decimal.Parse(original.ToString("C2", PriceCulture), NumberStyles.Currency, PriceCulture))
                return original;
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }

        private void Price_Leave(object sender, EventArgs e)
        {
            try
            {
                if (sender is TextBox textBox && TryParsePrice(textBox.Text, out decimal value) && value >= 0)
                    textBox.Text = Math.Round(value, 2, MidpointRounding.AwayFromZero).ToString("C2", PriceCulture);
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductDetails.Price_Leave");
                MessageBox.Show("Unable to format the price.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public int ProductId => product.ProductId;

        public frmProductDetails()
        {
            InitializeComponent();
            txtProductStandardCost.Leave += Price_Leave;
            txtProductListPrice.Leave += Price_Leave;

            product = new dbProduct();
            isEditMode = false;
        }

        public frmProductDetails(int productId) : this()
        {
            editProductId = productId;
            isEditMode = true;
        }

        private void frmProductDetails_Load(object sender, EventArgs e)
        {
            try
            {
                if (isEditMode)
                    product.GetProductByID(editProductId);
                ConfigureForm();
                LoadProductCategories();
                LoadProductModels();
                LoadProductInfo();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductDetails.frmProductDetails_Load");
                btnSave.Enabled = false;
                MessageBox.Show("The following error has occurred:\n" + ex.Message, "Error Loading Product", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void ConfigureForm()
        {
            this.Text = isEditMode ? "Bike Store | Edit Product" : "Bike Store | Add Product";
            lblProductID_1.Text = isEditMode ? product.ProductId.ToString() : "Automatic";

            //txtProductName.MaxLength = 50;
            //txtProductNumber.MaxLength = 25;
            //txtProductColor.MaxLength = 15;
            //txtProductSize.MaxLength = 5;

            //cboProductCategory.DropDownStyle =
            //    ComboBoxStyle.DropDownList;

            //cboProductModel.DropDownStyle =
            //    ComboBoxStyle.DropDownList;

            //picProduct.SizeMode = PictureBoxSizeMode.Zoom;

            //dtpSellEndDate.ShowCheckBox = true;
            //dtpDiscontinuedDate.ShowCheckBox = true;

            //this.AcceptButton = btnSave;
            //this.CancelButton = btnCancel;

            //btnCancel.DialogResult = DialogResult.Cancel;
        }

        private void LoadProductCategories()
        {
            var categories = dbProduct.GetCategories();


            cboProductCategory.DisplayMember = "Name";
            cboProductCategory.ValueMember = "ProductCategoryID";
            cboProductCategory.DataSource = categories;

            cboProductCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProductCategory.SelectedIndex = -1;
        }

        private void LoadProductModels()
        {
            var models = dbProduct.GetModels();


            cboProductModel.DisplayMember = "Name";
            cboProductModel.ValueMember = "ProductModelID";
            cboProductModel.DataSource = models;

            cboProductModel.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProductModel.SelectedIndex = -1;
        }

        private void LoadProductInfo()
        {
            txtProductName.Text = product.Name;
            txtProductNumber.Text = product.ProductNumber;
            txtProductColor.Text = product.Color;
            txtProductSize.Text = product.Size;

            txtProductWeight.Text = product.Weight?.ToString("0.00") ?? "";
            txtProductStandardCost.Text = isEditMode ? product.StandardCost.ToString("C2", PriceCulture) : string.Empty;
            txtProductListPrice.Text = isEditMode ? product.ListPrice.ToString("C2", PriceCulture) : string.Empty;
            cboProductCategory.SelectedIndex = -1;
            if (isEditMode && product.ProductCategoryId.HasValue)
                cboProductCategory.SelectedValue = product.ProductCategoryId.Value;
            cboProductModel.SelectedIndex = -1;
            if (isEditMode && product.ProductModelId.HasValue)
                cboProductModel.SelectedValue = product.ProductModelId.Value;
            dtpSellStartDate.Value = product.SellStartDate;

            SetOptionalDate(dtpSellEndDate, product.SellEndDate);
            SetOptionalDate(dtpDiscontinuedDate, product.DiscontinuedDate);
            DisplayProductImage(product.ThumbNailPhoto);
        }

        private void SetOptionalDate(DateTimePicker datePicker, DateTime? date)
        {
            datePicker.Value = date ?? DateTime.Today;
            datePicker.Checked = date.HasValue;
        }

        private int? GetSelectedID(ComboBox comboBox)
        {
            if (comboBox.SelectedValue is int id && id > 0)
            {
                return id;
            }

            return null;
        }

        private void DisplayProductImage(byte[] imageBytes)
        {
            Image newImage = null;

            if (imageBytes != null && imageBytes.Length > 0)
            {
                using (MemoryStream stream = new MemoryStream(imageBytes))
                {
                    using (Image image = Image.FromStream(stream))
                    {
                        newImage = new Bitmap(image);
                    }
                }
            }

            Image previousImage = picProduct.Image;
            picProduct.Image = newImage;
            previousImage?.Dispose();
        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    dialog.Title = "Select Product Image";
                    dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                    dialog.Multiselect = false;

                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    if (product.ThumbNailPhoto != null && product.ThumbNailPhoto.Length > 0)
                    {
                        DialogResult result = MessageBox.Show("The previous picture will be lost. Are you sure you want to continue?", "Replace Product Image", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                        if (result != DialogResult.Yes)
                        {
                            return;
                        }
                    }

                    string fileName = Path.GetFileName(dialog.FileName);

                    if (fileName.Length > 50)
                    {
                        throw new Exception("Image filename cannot exceed 50 characters.");
                    }

                    byte[] imageBytes = File.ReadAllBytes(dialog.FileName);
                    DisplayProductImage(imageBytes);
                    product.ThumbNailPhoto = imageBytes;
                    product.ThumbnailPhotoFileName = fileName;
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductDetails.btnBrowseImage_Click");
                MessageBox.Show("Unable to load the selected image:\n" + ex.Message, "Error Loading Image", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ShowValidationError(Control control, string message)
        {
            MessageBox.Show(message, "Invalid Product Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            control.Focus();

            if (control is TextBox textBox)
            {
                textBox.SelectAll();
            }

            return false;
        }

        private bool ValidateProductInfo()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                return ShowValidationError(txtProductName, "Product name is required.");
            }

            if (string.IsNullOrWhiteSpace(txtProductNumber.Text))
            {
                return ShowValidationError(txtProductNumber, "Product number is required.");
            }

            if (!GetSelectedID(cboProductCategory).HasValue)
                return ShowValidationError(cboProductCategory, "Please select a product category.");

            if (!GetSelectedID(cboProductModel).HasValue)
                return ShowValidationError(cboProductModel, "Please select a product model.");

            if (!TryParsePrice(txtProductStandardCost.Text, out decimal standardCost) || standardCost < 0)
            {
                return ShowValidationError(txtProductStandardCost, "Please enter a valid standard cost.");
            }

            if (!TryParsePrice(txtProductListPrice.Text, out decimal listPrice) || listPrice < 0)
            {
                return ShowValidationError(txtProductListPrice, "Please enter a valid decimal list price.");
            }

            if (!string.IsNullOrWhiteSpace(txtProductWeight.Text))
            {
                if (!decimal.TryParse(txtProductWeight.Text, out decimal weight) || weight <= 0 || weight > 999999.99m)
                {
                    return ShowValidationError(txtProductWeight, "Please enter a valid decimal product weight.");
                }
            }

            if (dtpSellEndDate.Checked && dtpSellEndDate.Value.Date < dtpSellStartDate.Value.Date)
            {
                return ShowValidationError(dtpSellEndDate, "Sell end date cannot be before sell start date.");
            }

            if (dtpDiscontinuedDate.Checked && dtpDiscontinuedDate.Value.Date < dtpSellStartDate.Value.Date)
            {
                return ShowValidationError(dtpDiscontinuedDate, "Discontinued date cannot be before sell start date.");
            }

            return true;
        }

        private void AssignProductInfo()
        {
            product.Name = txtProductName.Text.Trim();
            product.ProductNumber = txtProductNumber.Text.Trim();
            product.Color = txtProductColor.Text.Trim();
            product.Size = txtProductSize.Text.Trim();
            product.StandardCost = GetPrice(txtProductStandardCost, product.StandardCost);
            product.ListPrice = GetPrice(txtProductListPrice, product.ListPrice);
            product.Weight = string.IsNullOrWhiteSpace(txtProductWeight.Text) ? (decimal?)null : decimal.Parse(txtProductWeight.Text);
            product.ProductCategoryId = GetSelectedID(cboProductCategory);
            product.ProductModelId = GetSelectedID(cboProductModel);
            product.SellStartDate = dtpSellStartDate.Value.Date;
            product.SellEndDate = dtpSellEndDate.Checked ? dtpSellEndDate.Value.Date : (DateTime?)null;
            product.DiscontinuedDate = dtpDiscontinuedDate.Checked ? dtpDiscontinuedDate.Value.Date : (DateTime?)null;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateProductInfo())
                {
                    return;
                }

                AssignProductInfo();

                if (isEditMode)
                {
                    product.UpdateProduct();
                }
                else
                {
                    product.AddProduct();
                }

                MessageBox.Show(isEditMode ? "Product updated successfully." : "Product added successfully.", "Product Management", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductDetails.btnSave_Click");
                MessageBox.Show("The following error has occurred:\n" + ex.GetBaseException().Message, "Error Saving Product", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductDetails.btnCancel_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Image image = picProduct.Image;
            picProduct.Image = null;
            image?.Dispose();
            base.OnFormClosed(e);
        }

        private void CalculateProfitMargin()
        {
            if (product != null && TryParsePrice(txtProductStandardCost.Text, out decimal standardCost) && TryParsePrice(txtProductListPrice.Text, out decimal listPrice) && standardCost >= 0 && listPrice > 0)
            {
                standardCost = GetPrice(txtProductStandardCost, product.StandardCost);
                listPrice = GetPrice(txtProductListPrice, product.ListPrice);
                if (listPrice <= 0)
                {
                    txtProductProfitMargin.Clear();
                    return;
                }
                decimal profitMargin = (listPrice - standardCost) / listPrice;

                txtProductProfitMargin.Text = profitMargin.ToString("P2");
                txtProductProfitMargin.ForeColor = profitMargin < 0 ? Color.Red : profitMargin > 0 ? Color.DarkGreen : Color.Black;
            }
            else
            {
                txtProductProfitMargin.Clear();
                txtProductProfitMargin.ForeColor = Color.Black;
            }
        }

        private void txtProductStandardCost_TextChanged(object sender, EventArgs e)
        {
            try
            {
                CalculateProfitMargin();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductDetails.txtProductStandardCost_TextChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtProductListPrice_TextChanged(object sender, EventArgs e)
        {
            try
            {
                CalculateProfitMargin();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmProductDetails.txtProductListPrice_TextChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}