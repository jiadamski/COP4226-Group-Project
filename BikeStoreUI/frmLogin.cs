using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using BikeStore.Classes;
namespace BikeStore
{
    public partial class frmLogin : Form
    {
        private bool databaseReady;

        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            try
            {
                if (!databaseReady) return;

                var user = new BikeStore.Classes.User();

                if (user.Authenticate(txtUsername.Text.Trim(), txtPassword.Text))
                {
                    frmMain mainForm = new frmMain(this);
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtPassword.Clear();
                    txtUsername.Focus();
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.User.LoggedUser?.Logout();
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmLogin.btnSignIn_Click");
                MessageBox.Show("An error occurred while attempting to log in: " + ex.Message, "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnableSignInButton()
        {
            btnSignIn.Enabled = databaseReady && !string.IsNullOrWhiteSpace(txtUsername.Text) && !string.IsNullOrWhiteSpace(txtPassword.Text);
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                EnableSignInButton();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmLogin.txtUserName_TextChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            try
            {
                EnableSignInButton();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmLogin.txtPassword_TextChanged");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmLogin_Activated(object sender, EventArgs e)
        {
            try
            {
                txtUsername.Clear();
                txtPassword.Clear();
                btnSignIn.Enabled = false;
                txtUsername.Focus();
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmLogin.frmLogin_Activated");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void frmLogin_Load(object sender, EventArgs e)
        {
            try
            {
                btnSignIn.Enabled = false;
                await InitializeDatabaseAsync();
                databaseReady = true;
                EnableSignInButton();
            }
            catch (Exception ex)
            {
                databaseReady = false;
                btnSignIn.Enabled = false;
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmLogin.frmLogin_Load");
                MessageBox.Show("Unable to initialize the database.\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async Task InitializeDatabaseAsync()
        {
            await Task.Run(() => BikeStore.Classes.User.InitializeDatabase());
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    txtPassword.Focus();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmLogin.txtUsername_KeyDown");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if(e.KeyCode == Keys.Enter && btnSignIn.Enabled)
                {
                    btnSignIn.PerformClick();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmLogin.txtPassword_KeyDown");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (e.CloseReason != CloseReason.ApplicationExitCall && !BikeStore.Classes.User.IsLoggedIn)
                {
                    DialogResult result = MessageBox.Show("Are you sure you want to exit the application?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

                    if (result == DialogResult.No)
                    {
                        e.Cancel = true;
                    }
                }
            }
            catch (Exception ex)
            {
                global::BikeStore.Classes.ErrorLogRepository.LogException(ex, "frmLogin.frmLogin_FormClosing");
                MessageBox.Show("Unable to complete this action. Please review the current information before retrying.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = e.CloseReason != CloseReason.ApplicationExitCall;
            }
        }
    }
}