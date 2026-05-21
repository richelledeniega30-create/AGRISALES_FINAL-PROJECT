using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Sample
{
    public partial class Supplier_Access : Form
    {
        private readonly string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\richelle deniega\Documents\AGRISALES.mdb;";

        public Supplier_Access()
        {
            InitializeComponent();
            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += BtnRegister_Click;
            btnCreateAccount.Click += BtnCreateAccount_Click;
            btnBack.Click += BtnBack_Click;
            guna2GradientPanel2.Visible = true;
            pnlAccessSupplier.Visible = true;
            SetRegistrationControlsVisible(false);
        }
        private void SetRegistrationControlsVisible(bool visible)
        {
            foreach (Control c in guna2GradientPanel2.Controls)
            {
                if (c == pnlAccessSupplier) continue;
                c.Visible = visible;
            }
        }
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string userId = guna2TextBox1.Text.Trim();
            string password = guna2TextBox2.Text;

            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter User ID and Password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT [SupplierID], [BusinessName], [SupplierType] FROM [Supplier] WHERE [UserID] = ? AND [Password] = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("?", userId);
                        cmd.Parameters.AddWithValue("?", password);

                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int sId = Convert.ToInt32(reader["SupplierID"]);
                                string bName = reader["BusinessName"]?.ToString() ?? string.Empty;
                                string sType = reader["SupplierType"] != DBNull.Value ? reader["SupplierType"].ToString() : string.Empty;

                                MessageBox.Show($"Welcome {bName}!");
                                Supplier supplierForm = new Supplier(sId, bName, sType);
                                supplierForm.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Invalid User ID or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            pnlAccessSupplier.Visible = false;
            SetRegistrationControlsVisible(true);
            txtUserID?.Focus();
        }
        private void BtnCreateAccount_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserID.Text) ||
                string.IsNullOrWhiteSpace(txtBusinessName.Text) ||
                string.IsNullOrWhiteSpace(txtContact.Text) ||
                string.IsNullOrWhiteSpace(txtContactNumber.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtPasswordd.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPasswordd.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string query = "INSERT INTO [Supplier] ([UserID], [BusinessName], [SupplierType], [Category], [ContactPerson], [Phone], [Location], [Password]) " +
                                   "VALUES (?, ?, ?, ?, ?, ?, ?, ?)";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        int userId;
                        if (!int.TryParse(txtUserID.Text.Trim(), out userId))
                        {
                            MessageBox.Show("User ID must be a number.", "Validation Error");
                            return;
                        }
                        cmd.Parameters.AddWithValue("?", userId);

                        cmd.Parameters.AddWithValue("?", txtBusinessName.Text.Trim());

                        cmd.Parameters.AddWithValue("?", (comboBox1.Text ?? string.Empty).Trim());

                        cmd.Parameters.AddWithValue("?", (cmbCategory.Text ?? string.Empty).Trim());

                        cmd.Parameters.AddWithValue("?", txtContact.Text.Trim());

                        cmd.Parameters.AddWithValue("?", txtContactNumber.Text.Trim());

                        cmd.Parameters.AddWithValue("?", txtAddress.Text.Trim());

                        cmd.Parameters.AddWithValue("?", txtPasswordd.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Supplier account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearRegistrationFields();
                pnlAccessSupplier.Visible = true;
                SetRegistrationControlsVisible(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            pnlAccessSupplier.Visible = true;
            SetRegistrationControlsVisible(false);
            ClearRegistrationFields();
        }

        private void ClearRegistrationFields()
        {
            txtUserID.Clear();
            txtBusinessName.Clear();
            txtContact.Clear();
            txtContactNumber.Clear();
            txtAddress.Clear();
            txtPasswordd.Clear();
            txtConfirmPassword.Clear();
            comboBox1.SelectedIndex = -1;
            cmbCategory.SelectedIndex = -1;
        }
    }
}