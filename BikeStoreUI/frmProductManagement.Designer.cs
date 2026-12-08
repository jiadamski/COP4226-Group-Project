namespace BikeStore
{
    partial class frmProductManagement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProductManagement));
            this.lblProductColor = new System.Windows.Forms.Label();
            this.lblProductModel = new System.Windows.Forms.Label();
            this.lblProductCategory = new System.Windows.Forms.Label();
            this.lblProductNumber = new System.Windows.Forms.Label();
            this.lblProductName = new System.Windows.Forms.Label();
            this.txtProductNumber = new System.Windows.Forms.TextBox();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblProductID = new System.Windows.Forms.Label();
            this.grpSearchProduct = new System.Windows.Forms.GroupBox();
            this.txtProductID = new System.Windows.Forms.TextBox();
            this.tslblTotalProducts = new System.Windows.Forms.ToolStripStatusLabel();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.toolStripProduct = new System.Windows.Forms.ToolStrip();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.statusStripProducts = new System.Windows.Forms.StatusStrip();
            this.cboProductCategory = new System.Windows.Forms.ComboBox();
            this.cboProductModel = new System.Windows.Forms.ComboBox();
            this.cboProductColor = new System.Windows.Forms.ComboBox();
            this.tsbAdd = new System.Windows.Forms.ToolStripButton();
            this.tsbEdit = new System.Windows.Forms.ToolStripButton();
            this.tsbDelete = new System.Windows.Forms.ToolStripButton();
            this.tsbSearch = new System.Windows.Forms.ToolStripButton();
            this.tsbClear = new System.Windows.Forms.ToolStripButton();
            this.tsbRefresh = new System.Windows.Forms.ToolStripButton();
            this.tsbClose = new System.Windows.Forms.ToolStripButton();
            this.grpSearchProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.toolStripProduct.SuspendLayout();
            this.statusStripProducts.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblProductColor
            // 
            this.lblProductColor.AutoSize = true;
            this.lblProductColor.Location = new System.Drawing.Point(1050, 20);
            this.lblProductColor.Name = "lblProductColor";
            this.lblProductColor.Size = new System.Drawing.Size(31, 13);
            this.lblProductColor.TabIndex = 10;
            this.lblProductColor.Text = "Color";
            // 
            // lblProductModel
            // 
            this.lblProductModel.AutoSize = true;
            this.lblProductModel.Location = new System.Drawing.Point(810, 20);
            this.lblProductModel.Name = "lblProductModel";
            this.lblProductModel.Size = new System.Drawing.Size(36, 13);
            this.lblProductModel.TabIndex = 8;
            this.lblProductModel.Text = "Model";
            // 
            // lblProductCategory
            // 
            this.lblProductCategory.AutoSize = true;
            this.lblProductCategory.Location = new System.Drawing.Point(574, 20);
            this.lblProductCategory.Name = "lblProductCategory";
            this.lblProductCategory.Size = new System.Drawing.Size(49, 13);
            this.lblProductCategory.TabIndex = 6;
            this.lblProductCategory.Text = "Category";
            // 
            // lblProductNumber
            // 
            this.lblProductNumber.AutoSize = true;
            this.lblProductNumber.Location = new System.Drawing.Point(370, 20);
            this.lblProductNumber.Name = "lblProductNumber";
            this.lblProductNumber.Size = new System.Drawing.Size(84, 13);
            this.lblProductNumber.TabIndex = 4;
            this.lblProductNumber.Text = "Product Number";
            // 
            // lblProductName
            // 
            this.lblProductName.AccessibleDescription = "";
            this.lblProductName.AutoSize = true;
            this.lblProductName.Location = new System.Drawing.Point(114, 20);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(75, 13);
            this.lblProductName.TabIndex = 2;
            this.lblProductName.Text = "Product Name";
            // 
            // txtProductNumber
            // 
            this.txtProductNumber.Location = new System.Drawing.Point(370, 36);
            this.txtProductNumber.Name = "txtProductNumber";
            this.txtProductNumber.Size = new System.Drawing.Size(145, 20);
            this.txtProductNumber.TabIndex = 5;
            this.txtProductNumber.TextChanged += new System.EventHandler(this.txtProductNumber_TextChanged);
            // 
            // txtProductName
            // 
            this.txtProductName.Location = new System.Drawing.Point(114, 36);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(198, 20);
            this.txtProductName.TabIndex = 3;
            this.txtProductName.TextChanged += new System.EventHandler(this.txtProductName_TextChanged);
            // 
            // lblProductID
            // 
            this.lblProductID.AutoSize = true;
            this.lblProductID.Location = new System.Drawing.Point(12, 20);
            this.lblProductID.Name = "lblProductID";
            this.lblProductID.Size = new System.Drawing.Size(18, 13);
            this.lblProductID.TabIndex = 0;
            this.lblProductID.Text = "ID";
            // 
            // grpSearchProduct
            // 
            this.grpSearchProduct.AutoSize = true;
            this.grpSearchProduct.Controls.Add(this.cboProductColor);
            this.grpSearchProduct.Controls.Add(this.cboProductModel);
            this.grpSearchProduct.Controls.Add(this.cboProductCategory);
            this.grpSearchProduct.Controls.Add(this.lblProductColor);
            this.grpSearchProduct.Controls.Add(this.lblProductModel);
            this.grpSearchProduct.Controls.Add(this.lblProductCategory);
            this.grpSearchProduct.Controls.Add(this.lblProductNumber);
            this.grpSearchProduct.Controls.Add(this.lblProductName);
            this.grpSearchProduct.Controls.Add(this.txtProductNumber);
            this.grpSearchProduct.Controls.Add(this.txtProductName);
            this.grpSearchProduct.Controls.Add(this.txtProductID);
            this.grpSearchProduct.Controls.Add(this.lblProductID);
            this.grpSearchProduct.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpSearchProduct.Location = new System.Drawing.Point(0, 25);
            this.grpSearchProduct.Name = "grpSearchProduct";
            this.grpSearchProduct.Size = new System.Drawing.Size(1584, 76);
            this.grpSearchProduct.TabIndex = 5;
            this.grpSearchProduct.TabStop = false;
            this.grpSearchProduct.Text = "Search Customers";
            // 
            // txtProductID
            // 
            this.txtProductID.Location = new System.Drawing.Point(12, 36);
            this.txtProductID.Name = "txtProductID";
            this.txtProductID.Size = new System.Drawing.Size(59, 20);
            this.txtProductID.TabIndex = 1;
            this.txtProductID.TextChanged += new System.EventHandler(this.txtProductID_TextChanged);
            this.txtProductID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductID_KeyPress);
            // 
            // tslblTotalProducts
            // 
            this.tslblTotalProducts.Name = "tslblTotalProducts";
            this.tslblTotalProducts.Size = new System.Drawing.Size(89, 17);
            this.tslblTotalProducts.Text = "Total Products: ";
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProducts.Location = new System.Drawing.Point(0, 101);
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(1584, 738);
            this.dgvProducts.TabIndex = 6;
            this.dgvProducts.SelectionChanged += new System.EventHandler(this.dgvProducts_SelectionChanged);
            // 
            // toolStripProduct
            // 
            this.toolStripProduct.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbAdd,
            this.toolStripSeparator2,
            this.tsbEdit,
            this.toolStripSeparator4,
            this.tsbDelete,
            this.toolStripSeparator1,
            this.tsbSearch,
            this.toolStripSeparator6,
            this.tsbClear,
            this.toolStripSeparator3,
            this.tsbRefresh,
            this.toolStripSeparator5,
            this.tsbClose});
            this.toolStripProduct.Location = new System.Drawing.Point(0, 0);
            this.toolStripProduct.Name = "toolStripProduct";
            this.toolStripProduct.Size = new System.Drawing.Size(1584, 25);
            this.toolStripProduct.TabIndex = 4;
            this.toolStripProduct.Text = "toolStripProduct";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 25);
            // 
            // statusStripProducts
            // 
            this.statusStripProducts.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslblTotalProducts});
            this.statusStripProducts.Location = new System.Drawing.Point(0, 839);
            this.statusStripProducts.Name = "statusStripProducts";
            this.statusStripProducts.Size = new System.Drawing.Size(1584, 22);
            this.statusStripProducts.TabIndex = 7;
            this.statusStripProducts.Text = "statusStrip1";
            // 
            // cboProductCategory
            // 
            this.cboProductCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProductCategory.FormattingEnabled = true;
            this.cboProductCategory.Location = new System.Drawing.Point(574, 35);
            this.cboProductCategory.Name = "cboProductCategory";
            this.cboProductCategory.Size = new System.Drawing.Size(170, 21);
            this.cboProductCategory.TabIndex = 15;
            this.cboProductCategory.SelectedIndexChanged += new System.EventHandler(this.cboProductCategory_SelectedIndexChanged);
            // 
            // cboProductModel
            // 
            this.cboProductModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProductModel.FormattingEnabled = true;
            this.cboProductModel.Location = new System.Drawing.Point(813, 35);
            this.cboProductModel.Name = "cboProductModel";
            this.cboProductModel.Size = new System.Drawing.Size(170, 21);
            this.cboProductModel.TabIndex = 16;
            this.cboProductModel.SelectedIndexChanged += new System.EventHandler(this.cboProductModel_SelectedIndexChanged);
            // 
            // cboProductColor
            // 
            this.cboProductColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProductColor.FormattingEnabled = true;
            this.cboProductColor.Location = new System.Drawing.Point(1050, 36);
            this.cboProductColor.Name = "cboProductColor";
            this.cboProductColor.Size = new System.Drawing.Size(146, 21);
            this.cboProductColor.TabIndex = 17;
            this.cboProductColor.SelectedIndexChanged += new System.EventHandler(this.cboProductColor_SelectedIndexChanged);
            // 
            // tsbAdd
            // 
            this.tsbAdd.Image = global::BikeStore.Properties.Resources.add;
            this.tsbAdd.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbAdd.Name = "tsbAdd";
            this.tsbAdd.Size = new System.Drawing.Size(96, 22);
            this.tsbAdd.Text = "New Product";
            this.tsbAdd.ToolTipText = "New Product";
            this.tsbAdd.Click += new System.EventHandler(this.tsbAdd_Click);
            // 
            // tsbEdit
            // 
            this.tsbEdit.Enabled = false;
            this.tsbEdit.Image = global::BikeStore.Properties.Resources.edit;
            this.tsbEdit.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbEdit.Name = "tsbEdit";
            this.tsbEdit.Size = new System.Drawing.Size(92, 22);
            this.tsbEdit.Text = "Edit Product";
            this.tsbEdit.Click += new System.EventHandler(this.tsbEdit_Click);
            // 
            // tsbDelete
            // 
            this.tsbDelete.Enabled = false;
            this.tsbDelete.Image = global::BikeStore.Properties.Resources.delete;
            this.tsbDelete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbDelete.Name = "tsbDelete";
            this.tsbDelete.Size = new System.Drawing.Size(105, 22);
            this.tsbDelete.Text = "Delete Product";
            // 
            // tsbSearch
            // 
            this.tsbSearch.Enabled = false;
            this.tsbSearch.Image = global::BikeStore.Properties.Resources.search_exact;
            this.tsbSearch.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbSearch.Name = "tsbSearch";
            this.tsbSearch.Size = new System.Drawing.Size(107, 22);
            this.tsbSearch.Text = "Search Product";
            this.tsbSearch.Click += new System.EventHandler(this.tsbSearch_Click);
            // 
            // tsbClear
            // 
            this.tsbClear.Enabled = false;
            this.tsbClear.Image = global::BikeStore.Properties.Resources.clear_exact;
            this.tsbClear.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbClear.Name = "tsbClear";
            this.tsbClear.Size = new System.Drawing.Size(92, 22);
            this.tsbClear.Text = "Clear Search";
            this.tsbClear.Click += new System.EventHandler(this.tsbClear_Click);
            // 
            // tsbRefresh
            // 
            this.tsbRefresh.Image = global::BikeStore.Properties.Resources.refresh_matched;
            this.tsbRefresh.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbRefresh.Name = "tsbRefresh";
            this.tsbRefresh.Size = new System.Drawing.Size(111, 22);
            this.tsbRefresh.Text = "Refresh Product";
            this.tsbRefresh.ToolTipText = "Refresh Customers";
            this.tsbRefresh.Click += new System.EventHandler(this.tsbRefresh_Click);
            // 
            // tsbClose
            // 
            this.tsbClose.Image = global::BikeStore.Properties.Resources.exit_matched;
            this.tsbClose.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbClose.Name = "tsbClose";
            this.tsbClose.Size = new System.Drawing.Size(106, 22);
            this.tsbClose.Text = "Return to Main";
            this.tsbClose.Click += new System.EventHandler(this.tsbClose_Click);
            // 
            // frmProductManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1584, 861);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.grpSearchProduct);
            this.Controls.Add(this.toolStripProduct);
            this.Controls.Add(this.statusStripProducts);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmProductManagement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bike Store | Product Management";
            this.Load += new System.EventHandler(this.frmProductManagement_Load);
            this.grpSearchProduct.ResumeLayout(false);
            this.grpSearchProduct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.toolStripProduct.ResumeLayout(false);
            this.toolStripProduct.PerformLayout();
            this.statusStripProducts.ResumeLayout(false);
            this.statusStripProducts.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblProductColor;
        private System.Windows.Forms.Label lblProductModel;
        private System.Windows.Forms.Label lblProductCategory;
        private System.Windows.Forms.Label lblProductNumber;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.TextBox txtProductNumber;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblProductID;
        private System.Windows.Forms.GroupBox grpSearchProduct;
        private System.Windows.Forms.TextBox txtProductID;
        private System.Windows.Forms.ToolStripStatusLabel tslblTotalProducts;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.ToolStrip toolStripProduct;
        private System.Windows.Forms.ToolStripButton tsbAdd;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton tsbEdit;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton tsbDelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbSearch;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripButton tsbClear;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton tsbRefresh;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripButton tsbClose;
        private System.Windows.Forms.StatusStrip statusStripProducts;
        private System.Windows.Forms.ComboBox cboProductCategory;
        private System.Windows.Forms.ComboBox cboProductModel;
        private System.Windows.Forms.ComboBox cboProductColor;
    }
}