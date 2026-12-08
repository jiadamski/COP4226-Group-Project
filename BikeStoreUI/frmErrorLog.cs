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
            try
            {
                dgvError.AutoGenerateColumns = true;
                LoadErrorLogs(initialLoad: true);
                tslblErrorTotal.Text = "Total Errors: " + errorLogBindingSource.Count;
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmErrorLog.frmError_Load");
                MessageBox.Show("Unable to initialize the form: " + ex.Message, "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime startDate = dtpStartDate.Value.Date + dtpStartTime.Value.TimeOfDay;

                DateTime endDate = dtpEndDate.Value.Date + dtpEndTime.Value.TimeOfDay;

                if (!IsValidRange(startDate, endDate))
                {
                    return;
                }

                LoadErrorLogs(startDate, endDate, showNoResults: true);
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmErrorLog.btnFilter_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            try
            {
                // Load all records
                LoadErrorLogs();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmErrorLog.btnShowAll_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvError_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                DataGridViewRow row = dgvError.CurrentRow;

                if (row == null || row.IsNewRow)
                {
                    txtMessage.Clear();
                    return;
                }

                if (!dgvError.Columns.Contains("ErrorMessage"))
                {
                    txtMessage.Clear();
                    return;
                }

                object val = row.Cells["ErrorMessage"].Value;

                txtMessage.Text = (val == null || val == DBNull.Value)
                    ? string.Empty
                    : val.ToString();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmErrorLog.dgvError_SelectionChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void LoadErrorLogs(DateTime? startTime = null, DateTime? endTime = null, bool showNoResults = false, bool initialLoad = false)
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
                if (initialLoad) throw;
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmErrorLog.LoadErrorLogs");
                MessageBox.Show(
                    $"Error loading records: {ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
