using BikeStore.Classes;
using System;
using System.Windows.Forms;

namespace BikeStore
{
    public partial class frmErrorLog : Form
    {
        public frmErrorLog()
        {
            InitializeComponent();
        }

        private void frmError_Load(object sender, EventArgs e)
        {
            // Load data into table
            LoadErrorLogs();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            // Get selected dates and normalize end date
            DateTime startDate = dtpStartDate.Value.Date + dtpStartTime.Value.TimeOfDay;
            DateTime endDate = dtpEndDate.Value.Date + dtpEndTime.Value.TimeOfDay;

            // Run validation function
            if (!IsValidRange(startDate, endDate))
            {
                return;
            }

            // Find rows within range
            if (!IsValidRange(startDate, endDate)) return;
            LoadErrorLogs(startDate, endDate, showNoResults: true);
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            // Load all records
            LoadErrorLogs();
        }

        private void dgvError_SelectionChanged(object sender, EventArgs e)
        {
            DataGridViewRow row = dgvError.CurrentRow;

            // Check if row is empty
            if (row == null || row.IsNewRow)
            {
                txtMessage.Text = string.Empty;
                return;
            }

            // Check if row has a message
            if (!dgvError.Columns.Contains("Message"))
            {
                txtMessage.Text = string.Empty;
                return;
            }

            // Display selected rows message, otherwise display nothing
            object val = row.Cells["Message"].Value;
            txtMessage.Text = (val == null || val == DBNull.Value) ? string.Empty : val.ToString();
        }

        private bool IsValidRange(DateTime startValue, DateTime endValue)
        {
            // Check if range is valid
            if (startValue > endValue)
            {
                MessageBox.Show("Start date/time cannot be later than end date/time.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpStartDate.Focus();
                return false;
            }

            return true;
        }

        private void LoadErrorLogs(DateTime? startTime = null, DateTime? endTime = null, bool showNoResults = false)
        {
            try
            {
                var logs = ErrorLogRepository.GetErrorLogs(startTime, endTime);

                errorLogBindingSource.DataMember = "";
                errorLogBindingSource.DataSource = logs;

                if (showNoResults && logs.Count == 0)
                {
                    MessageBox.Show(
                        "No error records were found in the selected range.",
                        "No results",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading records: {ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
