using System;
using System.Windows.Forms;
using dbUser = BikeStore.Classes.User;

namespace BikeStore
{
    public partial class frmMain : Form
    {
        private frmLogin loginForm;
        private bool isLoggingOut = false;

        public frmMain(frmLogin login)
        {
            InitializeComponent();
            loginForm = login;
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (isLoggingOut)
                {
                    return;
                }

                if (e.CloseReason == CloseReason.ApplicationExitCall)
                {
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo,  MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }


            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmMain.frmMain_FormClosing");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = e.CloseReason != CloseReason.ApplicationExitCall;
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmMain.exitToolStripMenuItem_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                    isLoggingOut = true;
                    dbUser.LoggedUser?.Logout();
                    this.Close();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmMain.logoutToolStripMenuItem_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                if (isLoggingOut)
                {
                    loginForm.Show();
                }
                else if (e.CloseReason != CloseReason.ApplicationExitCall)
                {
                    Application.Exit();
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmMain.frmMain_FormClosed");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            try
            {
                toolStripStatusLoggedUser.Text = "Logged in as: " + (dbUser.LoggedUser?.GetFullName() ?? "Unknown") + " (" + (dbUser.LoggedUser?.Role ?? "Unknown") + ")";

                userManagementToolStripMenuItem.Visible = dbUser.IsLoggedIn;
                userManagementToolStripMenuItem.Text = dbUser.LoggedUser?.Role == "Admin"
                    ? "User Management" : "Update Profile";
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmMain.frmMain_Load");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void userManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!dbUser.IsLoggedIn)
                    return;

                try
                {
                    if (dbUser.LoggedUser.Role == "Admin")
                    {
                        using (frmUserManagement userMgmtForm = new frmUserManagement())
                            userMgmtForm.ShowDialog(this);
                    }
                    else
                    {
                        dbUser profile = new dbUser();
                        if (!profile.GetUserInformation(dbUser.LoggedUser.UserId))
                            throw new InvalidOperationException("User profile not found.");

                        using (frmUserDetails details = new frmUserDetails(profile))
                        {
                            if (details.ShowDialog(this) == DialogResult.OK)
                                toolStripStatusLoggedUser.Text = "Logged in as: " +
                                    dbUser.LoggedUser.GetFullName() + " (" + dbUser.LoggedUser.Role + ")";
                        }
                    }
                }
                catch (Exception ex)
                {
                    global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmMain.userManagementToolStripMenuItem_Click");
                    MessageBox.Show(ex.Message, "Error Opening User Profile", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmMain.userManagementToolStripMenuItem_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void customersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (frmCustomerManagement customerMgnt = new frmCustomerManagement())
                {
                    customerMgnt.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmMain.customersToolStripMenuItem_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void orderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (frmOrderManagement orderMgnt = new frmOrderManagement())
                {
                    orderMgnt.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmMain.orderToolStripMenuItem_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void productsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (frmProductManagement productMgnt = new frmProductManagement())
                {
                    productMgnt.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmMain.productsToolStripMenuItem_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void errorLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (frmErrorLog errorLog = new frmErrorLog())
                {
                    errorLog.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmMain.errorLogToolStripMenuItem_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void reportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("This feature was never implemented by team member \"Piero Ramirez-Amado\", who was responsible for developing the Sales Report module.\n\nWe apologize for any inconvenience.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmMain.reportToolStripMenuItem_Click");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}