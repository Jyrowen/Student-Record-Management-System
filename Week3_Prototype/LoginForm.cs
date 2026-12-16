using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public class LoginForm : Form
    {
        private readonly TextBox txtUsername = new();
        private readonly TextBox txtPassword = new();
        private readonly TextBox txtConfirm = new();
        private readonly Label lblConfirm = new();
        private readonly Label lblHeading = new();
        private readonly Label lblDescription = new();
        private readonly Label lblStatus = new();
        private readonly Button btnSubmit = new();
        private readonly CheckBox chkShowPassword = new();

        private bool setupMode;

        public string SignedInUsername { get; private set; }
            = string.Empty;

        public LoginForm()
        {
            Text = "Student Record Management System";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(440, 460);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            AutoScaleMode = AutoScaleMode.Font;

            lblHeading.Text = "Welcome back";
            lblHeading.Font = new Font(
                "Segoe UI", 22F, FontStyle.Bold);
            lblHeading.ForeColor = Color.FromArgb(23, 37, 84);
            lblHeading.SetBounds(30, 25, 380, 45);
            lblHeading.TextAlign = ContentAlignment.MiddleCenter;

            lblDescription.Text =
                "Sign in to manage student records";
            lblDescription.ForeColor = Color.DimGray;
            lblDescription.SetBounds(30, 75, 380, 35);
            lblDescription.TextAlign =
                ContentAlignment.MiddleCenter;

            var lblUsername = new Label
            {
                Text = "Username"
            };
            lblUsername.SetBounds(40, 125, 360, 25);

            txtUsername.SetBounds(40, 152, 360, 30);
            txtUsername.MaxLength = 50;
            txtUsername.TabIndex = 0;

            var lblPassword = new Label
            {
                Text = "Password"
            };
            lblPassword.SetBounds(40, 195, 360, 25);

            txtPassword.SetBounds(40, 222, 360, 30);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.MaxLength = 128;
            txtPassword.TabIndex = 1;

            lblConfirm.Text = "Confirm password";
            lblConfirm.SetBounds(40, 265, 360, 25);

            txtConfirm.SetBounds(40, 292, 360, 30);
            txtConfirm.UseSystemPasswordChar = true;
            txtConfirm.MaxLength = 128;
            txtConfirm.TabIndex = 2;

            chkShowPassword.Text = "Show password";
            chkShowPassword.SetBounds(40, 330, 360, 25);
            chkShowPassword.TabIndex = 3;

            chkShowPassword.CheckedChanged += (_, _) =>
            {
                txtPassword.UseSystemPasswordChar =
                    !chkShowPassword.Checked;

                txtConfirm.UseSystemPasswordChar =
                    !chkShowPassword.Checked;
            };

            btnSubmit.Text = "Sign in";
            btnSubmit.SetBounds(40, 365, 360, 42);
            btnSubmit.BackColor = Color.FromArgb(37, 99, 235);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.Font = new Font(
                "Segoe UI", 11F, FontStyle.Bold);
            btnSubmit.Cursor = Cursors.Hand;
            btnSubmit.TabIndex = 4;
            btnSubmit.Click += SubmitLogin;

            lblStatus.SetBounds(30, 414, 380, 40);
            lblStatus.ForeColor = Color.Firebrick;
            lblStatus.TextAlign =
                ContentAlignment.MiddleCenter;

            Controls.AddRange(new Control[]
            {
                lblHeading,
                lblDescription,
                lblUsername,
                txtUsername,
                lblPassword,
                txtPassword,
                lblConfirm,
                txtConfirm,
                chkShowPassword,
                btnSubmit,
                lblStatus
            });

            AcceptButton = btnSubmit;
            Shown += (_, _) => InitializeMode();
        }

        private void InitializeMode()
        {
            try
            {
                setupMode = !AuthenticationService.HasUsers();

                lblConfirm.Visible = setupMode;
                txtConfirm.Visible = setupMode;

                lblHeading.Text = setupMode
                    ? "Create your account"
                    : "Welcome back";

                lblDescription.Text = setupMode
                    ? "First-time account setup"
                    : "Sign in to manage student records";

                btnSubmit.Text = setupMode
                    ? "Create account"
                    : "Sign in";

                chkShowPassword.Top = setupMode ? 330 : 270;
                btnSubmit.Top = setupMode ? 365 : 310;
                lblStatus.Top = setupMode ? 414 : 360;

                ClientSize = new Size(
                    440, setupMode ? 460 : 410);

                txtUsername.Focus();
            }
            catch (SqlException)
            {
                btnSubmit.Enabled = false;

                lblStatus.Text =
                    "Database unavailable. Check the connection.";
            }
        }

        private void SubmitLogin(
            object? sender, EventArgs e)
        {
            lblStatus.Text = string.Empty;

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            try
            {
                if (setupMode)
                {
                    if (password != txtConfirm.Text)
                    {
                        lblStatus.Text =
                            "Passwords do not match.";
                        return;
                    }

                    bool created =
                        AuthenticationService.CreateInitialUser(
                            username, password);

                    if (!created)
                    {
                        InitializeMode();

                        lblStatus.Text =
                            "Account already exists. Please sign in.";
                        return;
                    }

                    MessageBox.Show(
                        "Account created successfully. Please sign in.",
                        "Account setup",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    txtPassword.Clear();
                    txtConfirm.Clear();

                    InitializeMode();
                    txtPassword.Focus();
                    return;
                }

                bool valid =
                    AuthenticationService.ValidateLogin(
                        username, password);

                if (!valid)
                {
                    AppLogger.Log("WARN", "Failed login. Username: " + username);
                    lblStatus.Text =
                        "Invalid username or password";

                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                AppLogger.Log("INFO", "Successful login. Username: " + username);
                SignedInUsername = username;
                txtPassword.Clear();

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                lblStatus.Text = ex.Message;
            }
            catch (SqlException)
            {
                lblStatus.Text =
                    "Unable to connect. Please try again.";
            }
        }
    }
}

