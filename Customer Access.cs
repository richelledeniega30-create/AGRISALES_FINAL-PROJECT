using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sample
{
    public partial class Customer_Access : Form
    {
        public Customer_Access()
        {
            InitializeComponent();
        }

        private void picLogo_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\richelle deniega\Documents\AGRISALES.mdb;";

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT [Customer ID], [Customer Name], [Email Address] " +
                                   "FROM [Customers] WHERE [Email Address] = ? AND [Password] = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("?", txtLoginUser.Text);
                        cmd.Parameters.AddWithValue("?", txtLoginPassword.Text);

                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int customerID = Convert.ToInt32(reader["Customer ID"]);
                                string customerName = reader["Customer Name"].ToString();
                                string email = reader["Email Address"].ToString();

                                MessageBox.Show("Login Successful! Welcome " + customerName);
                                Customer_Menu menuForm = new Customer_Menu(customerID);
                                menuForm.SetUser(customerID, email, customerName);
                                menuForm.Show();

                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Invalid Email or Password.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            pnlportal.Visible = false;
            pnlCreate.Visible = true;
            pnlCreate.BringToFront();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {

        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPasswordd.Text) || string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show("Please enter and confirm your password.");
                return;
            }

            if (txtPasswordd.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }

            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\richelle deniega\Documents\AGRISALES.mdb;";

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO [Customers] ([Customer Name], [Contact Number], [Email Address], [Address], [Date], [Age], [Gender], [Password]) " +
                                   "VALUES (@name, @contact, @email, @address, @date, @age, @gender, @pass)";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.Add("@name", OleDbType.VarWChar).Value = txtCustomerName.Text;
                        cmd.Parameters.Add("@contact", OleDbType.VarWChar).Value = txtContactNumber.Text; 
                        cmd.Parameters.Add("@email", OleDbType.VarWChar).Value = txtemaill.Text;
                        cmd.Parameters.Add("@address", OleDbType.VarWChar).Value = txtAddress.Text;
                        cmd.Parameters.Add("@date", OleDbType.Date).Value = DateTime.Now;
                        int ageValue = 0;
                        int.TryParse(numAge.Value.ToString(), out ageValue);
                        cmd.Parameters.Add("@age", OleDbType.Integer).Value = ageValue;

                        cmd.Parameters.Add("@gender", OleDbType.VarWChar).Value = cmbGender.Text;
                        cmd.Parameters.Add("@pass", OleDbType.VarWChar).Value = txtPasswordd.Text;

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Account created successfully!");

                        txtCustomerName.Clear();
                        txtPasswordd.Clear();
                        txtConfirmPassword.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }
        private void btnBack_Click_1(object sender, EventArgs e)
        {
            pnlCreate.Visible = false;
            pnlportal.Visible = true;
            pnlportal.BringToFront();
        }
    }
}
