using System.Data.OleDb;
using System.Globalization;
using System;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Windows.Forms;

namespace Sample
{
    public partial class AddProductSupplier : Form
    {
        private readonly string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\richelle deniega\Documents\AGRISALES.mdb;";
        private int currentSupplierID;
        private string currentSupplierName;
        private string currentSupplierType;

        private int editingProductId = 0;

        public AddProductSupplier(int sId, string sName, string sType, int productId = 0)
        {
            InitializeComponent();
            currentSupplierID = sId;
            currentSupplierName = sName;
            currentSupplierType = sType;
            editingProductId = productId;

            FillSupplierDetails();

            btnSave.Click += btnSave_Click;
            guna2Button2.Click += BtnCancel_Click;

            numStock.ValueChanged += NumStock_ValueChanged;
            UpdateAvailabilityStatus();
        }

        private void UpdateAvailabilityStatus()
        {
            int stock = (int)numStock.Value;

            if (stock == 0)
                cmbAvailability.Text = "Out of Stock";
            else if (stock <= 10)
                cmbAvailability.Text = "Low Stock";
            else
                cmbAvailability.Text = "In Stock";
        }

        private void NumStock_ValueChanged(object sender, EventArgs e)
        {
            UpdateAvailabilityStatus();
        }

        private void FillSupplierDetails()
        {
            txtSupplierID.Text = currentSupplierID.ToString();
            txtSupplierID.ReadOnly = true;
            txtSupplierID.TabStop = false;
            txtSupplierName.Text = currentSupplierName;
            comboBoxType.Text = currentSupplierType;

            if (editingProductId > 0)
            {
                LoadProductForEdit();
            }
        }

        private void LoadProductForEdit()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string q = "SELECT [ProductID],[ProductName],[Category],[SubCategory],[Unit],[Stock],[SupplierType],[AvailabilityStatus] FROM [SupplierProduct] WHERE [ProductID] = ?";
                    using (OleDbCommand cmd = new OleDbCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("?", editingProductId);
                        using (OleDbDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                txtProductID.Text = r["ProductID"]?.ToString() ?? string.Empty;
                                txtProductID.ReadOnly = true;
                                txtProductName.Text = r["ProductName"]?.ToString() ?? string.Empty;
                                cmbCategory.Text = r["Category"]?.ToString() ?? string.Empty;
                                comboBox3.Text = r["SubCategory"]?.ToString() ?? string.Empty;
                                cmbUnit.Text = r["Unit"]?.ToString() ?? string.Empty;
                                if (int.TryParse(r["Stock"]?.ToString(), out int stockVal))
                                {
                                    if (stockVal < numStock.Minimum) stockVal = (int)numStock.Minimum;
                                    if (stockVal > numStock.Maximum) stockVal = (int)numStock.Maximum;
                                    numStock.Value = stockVal;
                                }
                                comboBoxType.Text = r["SupplierType"]?.ToString() ?? currentSupplierType ?? string.Empty;
                                UpdateAvailabilityStatus();
                            }
                            else
                            {
                                MessageBox.Show("Product not found for editing.", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                this.DialogResult = DialogResult.Cancel;
                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading product: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Please enter Product Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductName.Focus();
                return;
            }

            int productId = 0;
            if (!string.IsNullOrWhiteSpace(txtProductID.Text))
            {
                if (!int.TryParse(txtProductID.Text.Trim(), out productId))
                {
                    MessageBox.Show("Product ID must be a number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtProductID.Focus();
                    return;
                }
            }

            string productName = txtProductName.Text.Trim();
            string category = cmbCategory.Text?.Trim() ?? string.Empty;
            string subCategory = comboBox3?.Text?.Trim() ?? string.Empty;
            string unit = cmbUnit.Text?.Trim() ?? string.Empty;
            int stock = (int)numStock.Value;
            string supplierType = comboBoxType.Text?.Trim() ?? currentSupplierType ?? string.Empty;
            string supplierName = txtSupplierName.Text.Trim();

            string availability;
            if (stock == 0)
                availability = "Out of Stock";
            else if (stock <= 10)
                availability = "Low Stock";
            else
                availability = "In Stock";

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    if (editingProductId > 0)
                    {
                        string update = "UPDATE [SupplierProduct] SET [SupplierID]=?, [ProductName]=?, [Category]=?, [SubCategory]=?, [Unit]=?, [Stock]=?, [LastUpdate]=?, [SupplierType]=?, [AvailabilityStatus]=?, [SupplierName]=? WHERE [ProductID]=?";
                        using (OleDbCommand cmd = new OleDbCommand(update, conn))
                        {
                            cmd.Parameters.Add(new OleDbParameter("p1", OleDbType.Integer) { Value = currentSupplierID });
                            cmd.Parameters.Add(new OleDbParameter("p2", OleDbType.VarWChar) { Value = productName });
                            cmd.Parameters.Add(new OleDbParameter("p3", OleDbType.VarWChar) { Value = category });
                            cmd.Parameters.Add(new OleDbParameter("p4", OleDbType.VarWChar) { Value = subCategory });
                            cmd.Parameters.Add(new OleDbParameter("p5", OleDbType.VarWChar) { Value = unit });
                            cmd.Parameters.Add(new OleDbParameter("p6", OleDbType.Integer) { Value = stock });
                            cmd.Parameters.Add(new OleDbParameter("p7", OleDbType.Date) { Value = DateTime.Now });
                            cmd.Parameters.Add(new OleDbParameter("p8", OleDbType.VarWChar) { Value = supplierType });
                            cmd.Parameters.Add(new OleDbParameter("p9", OleDbType.VarWChar) { Value = availability });
                            cmd.Parameters.Add(new OleDbParameter("p10", OleDbType.VarWChar) { Value = supplierName });
                            cmd.Parameters.Add(new OleDbParameter("p11", OleDbType.Integer) { Value = editingProductId });
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        string query = "INSERT INTO [SupplierProduct] " +
                                       "([SupplierID], [ProductID], [ProductName], [Category], [SubCategory], [Unit], [Stock], [LastUpdate], [SupplierType], [AvailabilityStatus], [SupplierName]) " +
                                       "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";

                        using (OleDbCommand cmd = new OleDbCommand(query, conn))
                        {
                            cmd.Parameters.Add(new OleDbParameter("p1", OleDbType.Integer) { Value = currentSupplierID });
                            cmd.Parameters.Add(new OleDbParameter("p2", OleDbType.Integer) { Value = productId });
                            cmd.Parameters.Add(new OleDbParameter("p3", OleDbType.VarWChar) { Value = productName });
                            cmd.Parameters.Add(new OleDbParameter("p4", OleDbType.VarWChar) { Value = category });
                            cmd.Parameters.Add(new OleDbParameter("p5", OleDbType.VarWChar) { Value = subCategory });
                            cmd.Parameters.Add(new OleDbParameter("p6", OleDbType.VarWChar) { Value = unit });
                            cmd.Parameters.Add(new OleDbParameter("p7", OleDbType.Integer) { Value = stock });
                            cmd.Parameters.Add(new OleDbParameter("p8", OleDbType.Date) { Value = DateTime.Now });
                            cmd.Parameters.Add(new OleDbParameter("p9", OleDbType.VarWChar) { Value = supplierType });
                            cmd.Parameters.Add(new OleDbParameter("p10", OleDbType.VarWChar) { Value = availability });
                            cmd.Parameters.Add(new OleDbParameter("p11", OleDbType.VarWChar) { Value = supplierName });
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Product added to your inventory successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving product: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddProductSupplier_Load(object sender, EventArgs e) { }
    }
}