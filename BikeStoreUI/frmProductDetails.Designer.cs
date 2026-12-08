namespace BikeStore
{
    partial class frmProductDetails
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProductDetails));
            this.grpProductID = new System.Windows.Forms.GroupBox();
            this.lblProductID_1 = new System.Windows.Forms.Label();
            this.lblProductID = new System.Windows.Forms.Label();
            this.grpProductInformation = new System.Windows.Forms.GroupBox();
            this.txtProductWeight = new System.Windows.Forms.TextBox();
            this.txtProductSize = new System.Windows.Forms.TextBox();
            this.txtProductColor = new System.Windows.Forms.TextBox();
            this.lblProductSize = new System.Windows.Forms.Label();
            this.lblProductWeight = new System.Windows.Forms.Label();
            this.lblProductColor = new System.Windows.Forms.Label();
            this.btnBrowseImage = new System.Windows.Forms.Button();
            this.picProduct = new System.Windows.Forms.PictureBox();
            this.cboProductModel = new System.Windows.Forms.ComboBox();
            this.cboProductCategory = new System.Windows.Forms.ComboBox();
            this.txtProductNumber = new System.Windows.Forms.TextBox();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblProductModel = new System.Windows.Forms.Label();
            this.lblProductCategory = new System.Windows.Forms.Label();
            this.lblProductNumber = new System.Windows.Forms.Label();
            this.lblProductName = new System.Windows.Forms.Label();
            this.grpPricingInformation = new System.Windows.Forms.GroupBox();
            this.txtProductProfitMargin = new System.Windows.Forms.TextBox();
            this.lblProfitMargin = new System.Windows.Forms.Label();
            this.txtProductListPrice = new System.Windows.Forms.TextBox();
            this.txtProductStandardCost = new System.Windows.Forms.TextBox();
            this.lblListPrice = new System.Windows.Forms.Label();
            this.lblStandardCost = new System.Windows.Forms.Label();
            this.grpProductAvailability = new System.Windows.Forms.GroupBox();
            this.dtpDiscontinuedDate = new System.Windows.Forms.DateTimePicker();
            this.dtpSellEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtpSellStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblDiscontinuedDate = new System.Windows.Forms.Label();
            this.lblSellEndDate = new System.Windows.Forms.Label();
            this.lblSellStartDate = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblInches = new System.Windows.Forms.Label();
            this.lblPounds = new System.Windows.Forms.Label();
            this.grpProductID.SuspendLayout();
            this.grpProductInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).BeginInit();
            this.grpPricingInformation.SuspendLayout();
            this.grpProductAvailability.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpProductID
            // 
            this.grpProductID.Controls.Add(this.lblProductID_1);
            this.grpProductID.Controls.Add(this.lblProductID);
            this.grpProductID.Location = new System.Drawing.Point(12, 12);
            this.grpProductID.Name = "grpProductID";
            this.grpProductID.Size = new System.Drawing.Size(542, 51);
            this.grpProductID.TabIndex = 0;
            this.grpProductID.TabStop = false;
            // 
            // lblProductID_1
            // 
            this.lblProductID_1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblProductID_1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductID_1.Location = new System.Drawing.Point(111, 16);
            this.lblProductID_1.Name = "lblProductID_1";
            this.lblProductID_1.Size = new System.Drawing.Size(77, 22);
            this.lblProductID_1.TabIndex = 1;
            this.lblProductID_1.Text = "Automatic";
            this.lblProductID_1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblProductID
            // 
            this.lblProductID.AutoSize = true;
            this.lblProductID.Location = new System.Drawing.Point(47, 21);
            this.lblProductID.Name = "lblProductID";
            this.lblProductID.Size = new System.Drawing.Size(58, 13);
            this.lblProductID.TabIndex = 0;
            this.lblProductID.Text = "Product ID";
            // 
            // grpProductInformation
            // 
            this.grpProductInformation.Controls.Add(this.lblPounds);
            this.grpProductInformation.Controls.Add(this.lblInches);
            this.grpProductInformation.Controls.Add(this.txtProductWeight);
            this.grpProductInformation.Controls.Add(this.txtProductSize);
            this.grpProductInformation.Controls.Add(this.txtProductColor);
            this.grpProductInformation.Controls.Add(this.lblProductSize);
            this.grpProductInformation.Controls.Add(this.lblProductWeight);
            this.grpProductInformation.Controls.Add(this.lblProductColor);
            this.grpProductInformation.Controls.Add(this.btnBrowseImage);
            this.grpProductInformation.Controls.Add(this.picProduct);
            this.grpProductInformation.Controls.Add(this.cboProductModel);
            this.grpProductInformation.Controls.Add(this.cboProductCategory);
            this.grpProductInformation.Controls.Add(this.txtProductNumber);
            this.grpProductInformation.Controls.Add(this.txtProductName);
            this.grpProductInformation.Controls.Add(this.lblProductModel);
            this.grpProductInformation.Controls.Add(this.lblProductCategory);
            this.grpProductInformation.Controls.Add(this.lblProductNumber);
            this.grpProductInformation.Controls.Add(this.lblProductName);
            this.grpProductInformation.Location = new System.Drawing.Point(12, 78);
            this.grpProductInformation.Name = "grpProductInformation";
            this.grpProductInformation.Size = new System.Drawing.Size(542, 268);
            this.grpProductInformation.TabIndex = 1;
            this.grpProductInformation.TabStop = false;
            this.grpProductInformation.Text = "Product Information";
            // 
            // txtProductWeight
            // 
            this.txtProductWeight.Location = new System.Drawing.Point(381, 236);
            this.txtProductWeight.MaxLength = 5;
            this.txtProductWeight.Name = "txtProductWeight";
            this.txtProductWeight.Size = new System.Drawing.Size(90, 20);
            this.txtProductWeight.TabIndex = 15;
            // 
            // txtProductSize
            // 
            this.txtProductSize.Location = new System.Drawing.Point(202, 236);
            this.txtProductSize.MaxLength = 5;
            this.txtProductSize.Name = "txtProductSize";
            this.txtProductSize.Size = new System.Drawing.Size(90, 20);
            this.txtProductSize.TabIndex = 14;
            // 
            // txtProductColor
            // 
            this.txtProductColor.Location = new System.Drawing.Point(24, 236);
            this.txtProductColor.MaxLength = 15;
            this.txtProductColor.Name = "txtProductColor";
            this.txtProductColor.Size = new System.Drawing.Size(130, 20);
            this.txtProductColor.TabIndex = 13;
            // 
            // lblProductSize
            // 
            this.lblProductSize.AutoSize = true;
            this.lblProductSize.Location = new System.Drawing.Point(199, 220);
            this.lblProductSize.Name = "lblProductSize";
            this.lblProductSize.Size = new System.Drawing.Size(27, 13);
            this.lblProductSize.TabIndex = 12;
            this.lblProductSize.Text = "Size";
            // 
            // lblProductWeight
            // 
            this.lblProductWeight.AutoSize = true;
            this.lblProductWeight.Location = new System.Drawing.Point(378, 220);
            this.lblProductWeight.Name = "lblProductWeight";
            this.lblProductWeight.Size = new System.Drawing.Size(41, 13);
            this.lblProductWeight.TabIndex = 11;
            this.lblProductWeight.Text = "Weight";
            // 
            // lblProductColor
            // 
            this.lblProductColor.AutoSize = true;
            this.lblProductColor.Location = new System.Drawing.Point(21, 220);
            this.lblProductColor.Name = "lblProductColor";
            this.lblProductColor.Size = new System.Drawing.Size(31, 13);
            this.lblProductColor.TabIndex = 10;
            this.lblProductColor.Text = "Color";
            // 
            // btnBrowseImage
            // 
            this.btnBrowseImage.Location = new System.Drawing.Point(385, 175);
            this.btnBrowseImage.Name = "btnBrowseImage";
            this.btnBrowseImage.Size = new System.Drawing.Size(86, 28);
            this.btnBrowseImage.TabIndex = 9;
            this.btnBrowseImage.Text = "Browse Image";
            this.btnBrowseImage.UseVisualStyleBackColor = true;
            this.btnBrowseImage.Click += new System.EventHandler(this.btnBrowseImage_Click);
            // 
            // picProduct
            // 
            this.picProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picProduct.ErrorImage = global::BikeStore.Properties.Resources.error_image;
            this.picProduct.Location = new System.Drawing.Point(333, 28);
            this.picProduct.Name = "picProduct";
            this.picProduct.Size = new System.Drawing.Size(190, 141);
            this.picProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProduct.TabIndex = 8;
            this.picProduct.TabStop = false;
            // 
            // cboProductModel
            // 
            this.cboProductModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProductModel.FormattingEnabled = true;
            this.cboProductModel.Location = new System.Drawing.Point(111, 148);
            this.cboProductModel.Name = "cboProductModel";
            this.cboProductModel.Size = new System.Drawing.Size(131, 21);
            this.cboProductModel.TabIndex = 7;
            // 
            // cboProductCategory
            // 
            this.cboProductCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProductCategory.FormattingEnabled = true;
            this.cboProductCategory.Location = new System.Drawing.Point(111, 107);
            this.cboProductCategory.Name = "cboProductCategory";
            this.cboProductCategory.Size = new System.Drawing.Size(131, 21);
            this.cboProductCategory.TabIndex = 6;
            // 
            // txtProductNumber
            // 
            this.txtProductNumber.Location = new System.Drawing.Point(111, 67);
            this.txtProductNumber.MaxLength = 25;
            this.txtProductNumber.Name = "txtProductNumber";
            this.txtProductNumber.Size = new System.Drawing.Size(130, 20);
            this.txtProductNumber.TabIndex = 5;
            // 
            // txtProductName
            // 
            this.txtProductName.Location = new System.Drawing.Point(111, 28);
            this.txtProductName.MaxLength = 50;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(198, 20);
            this.txtProductName.TabIndex = 4;
            // 
            // lblProductModel
            // 
            this.lblProductModel.AutoSize = true;
            this.lblProductModel.Location = new System.Drawing.Point(69, 151);
            this.lblProductModel.Name = "lblProductModel";
            this.lblProductModel.Size = new System.Drawing.Size(36, 13);
            this.lblProductModel.TabIndex = 3;
            this.lblProductModel.Text = "Model";
            // 
            // lblProductCategory
            // 
            this.lblProductCategory.AutoSize = true;
            this.lblProductCategory.Location = new System.Drawing.Point(57, 110);
            this.lblProductCategory.Name = "lblProductCategory";
            this.lblProductCategory.Size = new System.Drawing.Size(49, 13);
            this.lblProductCategory.TabIndex = 2;
            this.lblProductCategory.Text = "Category";
            // 
            // lblProductNumber
            // 
            this.lblProductNumber.AutoSize = true;
            this.lblProductNumber.Location = new System.Drawing.Point(21, 70);
            this.lblProductNumber.Name = "lblProductNumber";
            this.lblProductNumber.Size = new System.Drawing.Size(84, 13);
            this.lblProductNumber.TabIndex = 1;
            this.lblProductNumber.Text = "Product Number";
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Location = new System.Drawing.Point(30, 31);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(75, 13);
            this.lblProductName.TabIndex = 0;
            this.lblProductName.Text = "Product Name";
            // 
            // grpPricingInformation
            // 
            this.grpPricingInformation.Controls.Add(this.txtProductProfitMargin);
            this.grpPricingInformation.Controls.Add(this.lblProfitMargin);
            this.grpPricingInformation.Controls.Add(this.txtProductListPrice);
            this.grpPricingInformation.Controls.Add(this.txtProductStandardCost);
            this.grpPricingInformation.Controls.Add(this.lblListPrice);
            this.grpPricingInformation.Controls.Add(this.lblStandardCost);
            this.grpPricingInformation.Location = new System.Drawing.Point(12, 365);
            this.grpPricingInformation.Name = "grpPricingInformation";
            this.grpPricingInformation.Size = new System.Drawing.Size(542, 76);
            this.grpPricingInformation.TabIndex = 2;
            this.grpPricingInformation.TabStop = false;
            this.grpPricingInformation.Text = "Pricing Information";
            // 
            // txtProductProfitMargin
            // 
            this.txtProductProfitMargin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProductProfitMargin.Location = new System.Drawing.Point(381, 42);
            this.txtProductProfitMargin.Name = "txtProductProfitMargin";
            this.txtProductProfitMargin.ReadOnly = true;
            this.txtProductProfitMargin.Size = new System.Drawing.Size(130, 20);
            this.txtProductProfitMargin.TabIndex = 7;
            this.txtProductProfitMargin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblProfitMargin
            // 
            this.lblProfitMargin.AutoSize = true;
            this.lblProfitMargin.Location = new System.Drawing.Point(378, 26);
            this.lblProfitMargin.Name = "lblProfitMargin";
            this.lblProfitMargin.Size = new System.Drawing.Size(66, 13);
            this.lblProfitMargin.TabIndex = 6;
            this.lblProfitMargin.Text = "Profit Margin";
            // 
            // txtProductListPrice
            // 
            this.txtProductListPrice.Location = new System.Drawing.Point(192, 42);
            this.txtProductListPrice.MaxLength = 10;
            this.txtProductListPrice.Name = "txtProductListPrice";
            this.txtProductListPrice.Size = new System.Drawing.Size(130, 20);
            this.txtProductListPrice.TabIndex = 3;
            this.txtProductListPrice.TextChanged += new System.EventHandler(this.txtProductListPrice_TextChanged);
            // 
            // txtProductStandardCost
            // 
            this.txtProductStandardCost.Location = new System.Drawing.Point(24, 42);
            this.txtProductStandardCost.MaxLength = 10;
            this.txtProductStandardCost.Name = "txtProductStandardCost";
            this.txtProductStandardCost.Size = new System.Drawing.Size(130, 20);
            this.txtProductStandardCost.TabIndex = 2;
            this.txtProductStandardCost.TextChanged += new System.EventHandler(this.txtProductStandardCost_TextChanged);
            // 
            // lblListPrice
            // 
            this.lblListPrice.AutoSize = true;
            this.lblListPrice.Location = new System.Drawing.Point(189, 26);
            this.lblListPrice.Name = "lblListPrice";
            this.lblListPrice.Size = new System.Drawing.Size(50, 13);
            this.lblListPrice.TabIndex = 1;
            this.lblListPrice.Text = "List Price";
            // 
            // lblStandardCost
            // 
            this.lblStandardCost.AutoSize = true;
            this.lblStandardCost.Location = new System.Drawing.Point(21, 26);
            this.lblStandardCost.Name = "lblStandardCost";
            this.lblStandardCost.Size = new System.Drawing.Size(74, 13);
            this.lblStandardCost.TabIndex = 0;
            this.lblStandardCost.Text = "Standard Cost";
            // 
            // grpProductAvailability
            // 
            this.grpProductAvailability.Controls.Add(this.dtpDiscontinuedDate);
            this.grpProductAvailability.Controls.Add(this.dtpSellEndDate);
            this.grpProductAvailability.Controls.Add(this.dtpSellStartDate);
            this.grpProductAvailability.Controls.Add(this.lblDiscontinuedDate);
            this.grpProductAvailability.Controls.Add(this.lblSellEndDate);
            this.grpProductAvailability.Controls.Add(this.lblSellStartDate);
            this.grpProductAvailability.Location = new System.Drawing.Point(12, 460);
            this.grpProductAvailability.Name = "grpProductAvailability";
            this.grpProductAvailability.Size = new System.Drawing.Size(542, 111);
            this.grpProductAvailability.TabIndex = 3;
            this.grpProductAvailability.TabStop = false;
            this.grpProductAvailability.Text = "Product Availability";
            // 
            // dtpDiscontinuedDate
            // 
            this.dtpDiscontinuedDate.Checked = false;
            this.dtpDiscontinuedDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDiscontinuedDate.Location = new System.Drawing.Point(112, 80);
            this.dtpDiscontinuedDate.Name = "dtpDiscontinuedDate";
            this.dtpDiscontinuedDate.ShowCheckBox = true;
            this.dtpDiscontinuedDate.Size = new System.Drawing.Size(104, 20);
            this.dtpDiscontinuedDate.TabIndex = 5;
            // 
            // dtpSellEndDate
            // 
            this.dtpSellEndDate.Checked = false;
            this.dtpSellEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSellEndDate.Location = new System.Drawing.Point(112, 51);
            this.dtpSellEndDate.Name = "dtpSellEndDate";
            this.dtpSellEndDate.ShowCheckBox = true;
            this.dtpSellEndDate.Size = new System.Drawing.Size(104, 20);
            this.dtpSellEndDate.TabIndex = 4;
            // 
            // dtpSellStartDate
            // 
            this.dtpSellStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSellStartDate.Location = new System.Drawing.Point(112, 23);
            this.dtpSellStartDate.Name = "dtpSellStartDate";
            this.dtpSellStartDate.Size = new System.Drawing.Size(104, 20);
            this.dtpSellStartDate.TabIndex = 3;
            // 
            // lblDiscontinuedDate
            // 
            this.lblDiscontinuedDate.AutoSize = true;
            this.lblDiscontinuedDate.Location = new System.Drawing.Point(11, 80);
            this.lblDiscontinuedDate.Name = "lblDiscontinuedDate";
            this.lblDiscontinuedDate.Size = new System.Drawing.Size(95, 13);
            this.lblDiscontinuedDate.TabIndex = 2;
            this.lblDiscontinuedDate.Text = "Discontinued Date";
            // 
            // lblSellEndDate
            // 
            this.lblSellEndDate.AutoSize = true;
            this.lblSellEndDate.Location = new System.Drawing.Point(33, 51);
            this.lblSellEndDate.Name = "lblSellEndDate";
            this.lblSellEndDate.Size = new System.Drawing.Size(72, 13);
            this.lblSellEndDate.TabIndex = 1;
            this.lblSellEndDate.Text = "Sell End Date";
            // 
            // lblSellStartDate
            // 
            this.lblSellStartDate.AutoSize = true;
            this.lblSellStartDate.Location = new System.Drawing.Point(30, 23);
            this.lblSellStartDate.Name = "lblSellStartDate";
            this.lblSellStartDate.Size = new System.Drawing.Size(75, 13);
            this.lblSellStartDate.TabIndex = 0;
            this.lblSellStartDate.Text = "Sell Start Date";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(135, 588);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 33);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(324, 588);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 33);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblInches
            // 
            this.lblInches.AutoSize = true;
            this.lblInches.Location = new System.Drawing.Point(293, 239);
            this.lblInches.Name = "lblInches";
            this.lblInches.Size = new System.Drawing.Size(39, 13);
            this.lblInches.TabIndex = 16;
            this.lblInches.Text = "Inches";
            // 
            // lblPounds
            // 
            this.lblPounds.AutoSize = true;
            this.lblPounds.Location = new System.Drawing.Point(468, 239);
            this.lblPounds.Name = "lblPounds";
            this.lblPounds.Size = new System.Drawing.Size(43, 13);
            this.lblPounds.TabIndex = 17;
            this.lblPounds.Text = "Pounds";
            // 
            // frmProductDetails
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(566, 632);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.grpProductAvailability);
            this.Controls.Add(this.grpPricingInformation);
            this.Controls.Add(this.grpProductInformation);
            this.Controls.Add(this.grpProductID);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmProductDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bike Store | Product Details";
            this.Load += new System.EventHandler(this.frmProductDetails_Load);
            this.grpProductID.ResumeLayout(false);
            this.grpProductID.PerformLayout();
            this.grpProductInformation.ResumeLayout(false);
            this.grpProductInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).EndInit();
            this.grpPricingInformation.ResumeLayout(false);
            this.grpPricingInformation.PerformLayout();
            this.grpProductAvailability.ResumeLayout(false);
            this.grpProductAvailability.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpProductID;
        private System.Windows.Forms.Label lblProductID_1;
        private System.Windows.Forms.Label lblProductID;
        private System.Windows.Forms.GroupBox grpProductInformation;
        private System.Windows.Forms.ComboBox cboProductModel;
        private System.Windows.Forms.ComboBox cboProductCategory;
        private System.Windows.Forms.TextBox txtProductNumber;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblProductModel;
        private System.Windows.Forms.Label lblProductCategory;
        private System.Windows.Forms.Label lblProductNumber;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.Button btnBrowseImage;
        private System.Windows.Forms.PictureBox picProduct;
        private System.Windows.Forms.Label lblProductSize;
        private System.Windows.Forms.Label lblProductWeight;
        private System.Windows.Forms.Label lblProductColor;
        private System.Windows.Forms.TextBox txtProductWeight;
        private System.Windows.Forms.TextBox txtProductSize;
        private System.Windows.Forms.TextBox txtProductColor;
        private System.Windows.Forms.GroupBox grpPricingInformation;
        private System.Windows.Forms.Label lblListPrice;
        private System.Windows.Forms.Label lblStandardCost;
        private System.Windows.Forms.TextBox txtProductListPrice;
        private System.Windows.Forms.TextBox txtProductStandardCost;
        private System.Windows.Forms.GroupBox grpProductAvailability;
        private System.Windows.Forms.Label lblDiscontinuedDate;
        private System.Windows.Forms.Label lblSellEndDate;
        private System.Windows.Forms.Label lblSellStartDate;
        private System.Windows.Forms.DateTimePicker dtpDiscontinuedDate;
        private System.Windows.Forms.DateTimePicker dtpSellEndDate;
        private System.Windows.Forms.DateTimePicker dtpSellStartDate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TextBox txtProductProfitMargin;
        private System.Windows.Forms.Label lblProfitMargin;
        private System.Windows.Forms.Label lblPounds;
        private System.Windows.Forms.Label lblInches;
    }
}