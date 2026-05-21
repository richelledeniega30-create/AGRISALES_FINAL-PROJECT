using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Sample
{
    public partial class ADMIN : Form
    {
        public ADMIN()
        {
            InitializeComponent();
            try
            {
                if (pnlCreate != null) pnlCreate.Visible = false;
                if (pnlportal != null) pnlportal.Visible = true;
                if (guna2GradientPanel1 != null) guna2GradientPanel1.Visible = true;
            }
            catch { }
            if (btnCreateAccount != null)
            {
                btnCreateAccount.Click -= BtnCreateAccount_Click;
                btnCreateAccount.Click += BtnCreateAccount_Click;
            }

            if (btnBack != null)
            {
                btnBack.Click -= BtnBack_Click;
                btnBack.Click += BtnBack_Click;
            }

            if (btnRegister != null)
            {
                btnRegister.Click -= BtnRegister_Click;
                btnRegister.Click += BtnRegister_Click;
            }

            if (btnLogin != null)
            {
                btnLogin.Click -= BtnLogin_Click;
                btnLogin.Click += BtnLogin_Click;
            }
            try
            {
                var regButton = this.Controls.Find("guna2Button1", true);
                var loginButton = this.Controls.Find("guna2Button2", true);
                if (regButton.Length > 0 && regButton[0] is Guna.UI2.WinForms.Guna2Button gReg)
                {
                    gReg.Click -= BtnRegister_Click;
                    gReg.Click += BtnRegister_Click;
                }
                if (loginButton.Length > 0 && loginButton[0] is Guna.UI2.WinForms.Guna2Button gLogin)
                {
                    gLogin.Click -= BtnLogin_Click;
                    gLogin.Click += BtnLogin_Click;
                }
            }
            catch { }
        }

        private void ADMIN_Load(object sender, EventArgs e)
        {
            try
            {
                if (pictureBox2 != null)
                {
                    GraphicsPath gp = new GraphicsPath();
                    gp.AddEllipse(0, 0, pictureBox2.Width - 1, pictureBox2.Height - 1);
                    pictureBox2.Region = new Region(gp);
                    pictureBox2.BackColor = Color.Transparent;
                }

                if (txtPasswordd != null) txtPasswordd.UseSystemPasswordChar = true;
                if (txtConfirmPassword != null) txtConfirmPassword.UseSystemPasswordChar = true;
                if (txtLoginPassword != null) txtLoginPassword.UseSystemPasswordChar = true;
            }
            catch { }
            if (pnlCreate != null) pnlCreate.Visible = false;
            if (pnlportal != null) pnlportal.Visible = true;
            if (guna2GradientPanel1 != null) guna2GradientPanel1.Visible = true;
        }

        private string GetConnectionString()
        {
            var cs = ConfigurationManager.ConnectionStrings["AgriSalesDB"];
            if (cs == null)
                throw new InvalidOperationException("Connection string 'AgriSalesDB' not found in App.config.");
            return cs.ConnectionString;
        }
        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (pnlCreate == null || pnlportal == null) return;
            pnlportal.Visible = false;
            pnlCreate.Visible = true;
            if (guna2GradientPanel1 != null) guna2GradientPanel1.Visible = false;

            pnlCreate.BringToFront();
        }
        private void BtnBack_Click(object sender, EventArgs e)
        {
            if (pnlCreate == null || pnlportal == null) return;
            if (guna2GradientPanel1 != null) guna2GradientPanel1.Visible = true;

            pnlCreate.Visible = false;
            pnlportal.Visible = true;
            ClearCreateForm();
        }
        private void BtnCreateAccount_Click(object sender, EventArgs e)
        {
            string name = txtCustomerName?.Text?.Trim() ?? string.Empty;
            string email = txtemaill?.Text?.Trim() ?? string.Empty;
            string contact = txtContactNumber?.Text?.Trim() ?? string.Empty;
            string password = txtPasswordd?.Text ?? string.Empty;
            string confirm = txtConfirmPassword?.Text ?? string.Empty;
            string business = guna2TextBox1?.Text?.Trim() ?? string.Empty;
            string address = txtAddress?.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(contact) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill in the required fields (Name, Email, Contact, Password).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Password and Confirm Password do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new OleDbConnection(GetConnectionString()))
                {
                    conn.Open();

                    using (var chk = new OleDbCommand("SELECT COUNT(*) FROM Retailer WHERE EmailAddress = ?", conn))
                    {
                        chk.Parameters.AddWithValue("?", email);
                        int exists = Convert.ToInt32(chk.ExecuteScalar());
                        if (exists > 0)
                        {
                            MessageBox.Show("An account with this email already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }

                    string insertSql = "INSERT INTO Retailer (RetailerName, EmailAddress, ContactNumber, [Password], BusinessName, Address) VALUES (?, ?, ?, ?, ?, ?)";
                    using (var cmd = new OleDbCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("?", name);
                        cmd.Parameters.AddWithValue("?", email);
                        cmd.Parameters.AddWithValue("?", contact);
                        cmd.Parameters.AddWithValue("?", password);
                        cmd.Parameters.AddWithValue("?", business);
                        cmd.Parameters.AddWithValue("?", address);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Account created successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearCreateForm();
                            if (guna2GradientPanel1 != null) guna2GradientPanel1.Visible = true;
                            pnlCreate.Visible = false;
                            pnlportal.Visible = true;
                        }
                        else
                        {
                            MessageBox.Show("Failed to create account. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string email = txtLoginUser?.Text?.Trim() ?? string.Empty;
            string password = txtLoginPassword?.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Enter email and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new OleDbConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = new OleDbCommand("SELECT COUNT(*) FROM Retailer WHERE EmailAddress = ? AND [Password] = ?", conn))
                    {
                        cmd.Parameters.AddWithValue("?", email);
                        cmd.Parameters.AddWithValue("?", password);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Login successful.", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            var mainDashboard = new Main();
                            mainDashboard.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid email or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearCreateForm()
        {
            try
            {
                txtCustomerName.Text = "";
                txtemaill.Text = "";
                txtContactNumber.Text = "";
                txtPasswordd.Text = "";
                txtConfirmPassword.Text = "";
                txtCustomerID.Text = "";
                guna2TextBox1.Text = "";
                txtAddress.Text = "";
            }
            catch { }
        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void label22_Click(object sender, EventArgs e)
        {

        }
    }
}