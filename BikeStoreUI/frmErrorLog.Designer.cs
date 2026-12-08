namespace BikeStore
{
    partial class frmErrorLog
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmErrorLog));
            this.dgvError = new System.Windows.Forms.DataGridView();
            this.errorLogBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.lblErrorLog = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtpEndTime = new System.Windows.Forms.DateTimePicker();
            this.dtpStartTime = new System.Windows.Forms.DateTimePicker();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.grpErrorFilter = new System.Windows.Forms.GroupBox();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.statusStripErrors = new System.Windows.Forms.StatusStrip();
            this.tslblErrorTotal = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvError)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorLogBindingSource)).BeginInit();
            this.grpErrorFilter.SuspendLayout();
            this.statusStripErrors.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvError
            // 
            this.dgvError.AllowUserToAddRows = false;
            this.dgvError.AllowUserToDeleteRows = false;
            this.dgvError.AllowUserToResizeColumns = false;
            this.dgvError.AllowUserToResizeRows = false;
            this.dgvError.AutoGenerateColumns = false;
            this.dgvError.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvError.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvError.DataSource = this.errorLogBindingSource;
            this.dgvError.Location = new System.Drawing.Point(11, 113);
            this.dgvError.Margin = new System.Windows.Forms.Padding(2);
            this.dgvError.MultiSelect = false;
            this.dgvError.Name = "dgvError";
            this.dgvError.ReadOnly = true;
            this.dgvError.RowHeadersVisible = false;
            this.dgvError.RowHeadersWidth = 51;
            this.dgvError.RowTemplate.Height = 24;
            this.dgvError.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvError.Size = new System.Drawing.Size(846, 282);
            this.dgvError.TabIndex = 0;
            this.dgvError.TabStop = false;
            this.dgvError.SelectionChanged += new System.EventHandler(this.dgvError_SelectionChanged);
            // 
            // lblErrorLog
            // 
            this.lblErrorLog.AutoSize = true;
            this.lblErrorLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblErrorLog.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.lblErrorLog.Location = new System.Drawing.Point(6, 9);
            this.lblErrorLog.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblErrorLog.Name = "lblErrorLog";
            this.lblErrorLog.Size = new System.Drawing.Size(113, 26);
            this.lblErrorLog.TabIndex = 1;
            this.lblErrorLog.Text = "Error Logs";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(55, 22);
            this.dtpStartDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpStartDate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(83, 20);
            this.dtpStartDate.TabIndex = 2;
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new System.Drawing.Point(19, 24);
            this.lblStartDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(33, 13);
            this.lblStartDate.TabIndex = 3;
            this.lblStartDate.Text = "From:";
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(241, 24);
            this.lblTo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(23, 13);
            this.lblTo.TabIndex = 4;
            this.lblTo.Text = "To:";
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new System.Drawing.Point(266, 22);
            this.dtpEndDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpEndDate.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(83, 20);
            this.dtpEndDate.TabIndex = 5;
            // 
            // dtpEndTime
            // 
            this.dtpEndTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpEndTime.Location = new System.Drawing.Point(353, 22);
            this.dtpEndTime.Margin = new System.Windows.Forms.Padding(2);
            this.dtpEndTime.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dtpEndTime.Name = "dtpEndTime";
            this.dtpEndTime.ShowUpDown = true;
            this.dtpEndTime.Size = new System.Drawing.Size(83, 20);
            this.dtpEndTime.TabIndex = 6;
            // 
            // dtpStartTime
            // 
            this.dtpStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpStartTime.Location = new System.Drawing.Point(141, 22);
            this.dtpStartTime.Margin = new System.Windows.Forms.Padding(2);
            this.dtpStartTime.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dtpStartTime.Name = "dtpStartTime";
            this.dtpStartTime.ShowUpDown = true;
            this.dtpStartTime.Size = new System.Drawing.Size(83, 20);
            this.dtpStartTime.TabIndex = 7;
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(690, 17);
            this.btnFilter.Margin = new System.Windows.Forms.Padding(2);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(56, 25);
            this.btnFilter.TabIndex = 8;
            this.btnFilter.Text = "Filter";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // btnShowAll
            // 
            this.btnShowAll.Location = new System.Drawing.Point(766, 17);
            this.btnShowAll.Margin = new System.Windows.Forms.Padding(2);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(56, 25);
            this.btnShowAll.TabIndex = 9;
            this.btnShowAll.Text = "Show All";
            this.btnShowAll.UseVisualStyleBackColor = true;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // grpErrorFilter
            // 
            this.grpErrorFilter.Controls.Add(this.lblStartDate);
            this.grpErrorFilter.Controls.Add(this.btnShowAll);
            this.grpErrorFilter.Controls.Add(this.dtpStartDate);
            this.grpErrorFilter.Controls.Add(this.btnFilter);
            this.grpErrorFilter.Controls.Add(this.dtpStartTime);
            this.grpErrorFilter.Controls.Add(this.dtpEndTime);
            this.grpErrorFilter.Controls.Add(this.lblTo);
            this.grpErrorFilter.Controls.Add(this.dtpEndDate);
            this.grpErrorFilter.Location = new System.Drawing.Point(11, 55);
            this.grpErrorFilter.Margin = new System.Windows.Forms.Padding(2);
            this.grpErrorFilter.Name = "grpErrorFilter";
            this.grpErrorFilter.Padding = new System.Windows.Forms.Padding(2);
            this.grpErrorFilter.Size = new System.Drawing.Size(846, 53);
            this.grpErrorFilter.TabIndex = 10;
            this.grpErrorFilter.TabStop = false;
            this.grpErrorFilter.Text = "Filter By Time Range";
            // 
            // txtMessage
            // 
            this.txtMessage.Location = new System.Drawing.Point(11, 421);
            this.txtMessage.Margin = new System.Windows.Forms.Padding(2);
            this.txtMessage.Multiline = true;
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.ReadOnly = true;
            this.txtMessage.Size = new System.Drawing.Size(846, 144);
            this.txtMessage.TabIndex = 11;
            this.txtMessage.TabStop = false;
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.Location = new System.Drawing.Point(11, 406);
            this.lblMessage.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(57, 13);
            this.lblMessage.TabIndex = 12;
            this.lblMessage.Text = "Message";
            // 
            // statusStripErrors
            // 
            this.statusStripErrors.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslblErrorTotal});
            this.statusStripErrors.Location = new System.Drawing.Point(0, 578);
            this.statusStripErrors.Name = "statusStripErrors";
            this.statusStripErrors.Size = new System.Drawing.Size(868, 22);
            this.statusStripErrors.TabIndex = 13;
            this.statusStripErrors.Text = "statusStrip1";
            // 
            // tslblErrorTotal
            // 
            this.tslblErrorTotal.Name = "tslblErrorTotal";
            this.tslblErrorTotal.Size = new System.Drawing.Size(101, 17);
            this.tslblErrorTotal.Text = "Number of Errors:";
            // 
            // frmErrorLog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(868, 600);
            this.Controls.Add(this.statusStripErrors);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.grpErrorFilter);
            this.Controls.Add(this.lblErrorLog);
            this.Controls.Add(this.dgvError);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmErrorLog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bike Store | Error Logs";
            this.Load += new System.EventHandler(this.frmError_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvError)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorLogBindingSource)).EndInit();
            this.grpErrorFilter.ResumeLayout(false);
            this.grpErrorFilter.PerformLayout();
            this.statusStripErrors.ResumeLayout(false);
            this.statusStripErrors.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvError;
        private System.Windows.Forms.BindingSource errorLogBindingSource;
        private System.Windows.Forms.Label lblErrorLog;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.DateTimePicker dtpEndTime;
        private System.Windows.Forms.DateTimePicker dtpStartTime;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.GroupBox grpErrorFilter;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.StatusStrip statusStripErrors;
        private System.Windows.Forms.ToolStripStatusLabel tslblErrorTotal;
    }
}