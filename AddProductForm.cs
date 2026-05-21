using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Sample
{
    public partial class AddProductForm : Form
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\richelle deniega\Documents\AGRISALES.mdb;";

        public AddProductForm()
        {
            InitializeComponent();

            this.Load += AddProductForm_Load;
            comboBox9.SelectedIndexChanged += comboBox9_SelectedIndexChanged;
            textBox1.Leave += TextBox1_Leave;
        }

        private void AddProductForm_Load(object sender, EventArgs e)
        {
            PopulateLookups();
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        }

        private void PopulateLookups()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    using (OleDbCommand cmd = new OleDbCommand(
                        "SELECT [SupplierID], [BusinessName] FROM [Supplier] ORDER BY [BusinessName]", conn))
                    using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        comboBox1.DisplayMember = "BusinessName";
                        comboBox1.ValueMember = "SupplierID";
                        comboBox1.DataSource = dt;
                        comboBox1.SelectedIndex = -1;
                    }
                    comboBox9.DataSource = null;
                    comboBox9.Items.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lookup Error: " + ex.Message);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox9.DataSource = null;
            comboBox9.Items.Clear();
            textBox1.Clear();

            if (comboBox3 != null) comboBox3.Text = "";
            if (comboBox4 != null) comboBox4.Text = "";
            if (comboBox5 != null) comboBox5.Text = "";
            if (comboBox8 != null) comboBox8.Text = "";

            if (comboBox1.SelectedValue == null) return;

            int supplierID;
            if (!int.TryParse(comboBox1.SelectedValue.ToString(), out supplierID)) return;

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT [ProductID], [ProductName], [Unit], [Category], [SubCategory] " +
                                 "FROM [SupplierProduct] WHERE [SupplierID] = ? ORDER BY [ProductName]";

                    using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("?", supplierID);
                        using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                        {
                            DataTable dtProducts = new DataTable();
                            da.Fill(dtProducts);
                            comboBox9.DisplayMember = "ProductName";
                            comboBox9.ValueMember = "ProductID";
                            comboBox9.DataSource = dtProducts;
                            comboBox9.SelectedIndex = -1;
                        }
                    }

                    string sqlType = "SELECT [SupplierType] FROM [Supplier] WHERE [SupplierID] = ?";
                    using (OleDbCommand cmd = new OleDbCommand(sqlType, conn))
                    {
                        cmd.Parameters.AddWithValue("?", supplierID);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            if (comboBox8 != null) comboBox8.Text = result.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void comboBox9_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox9.SelectedItem is DataRowView drv)
            {
                textBox1.Text = drv["ProductID"]?.ToString();
                SetControlText(comboBox5, drv["Unit"]?.ToString());
                SetControlText(comboBox3, drv["Category"]?.ToString());
                SetControlText(comboBox4, drv["SubCategory"]?.ToString());
            }
        }

        private void TextBox1_Leave(object sender, EventArgs e)
        {
            string pid = textBox1.Text.Trim();
            for (int i = 0; i < comboBox9.Items.Count; i++)
            {
                if (comboBox9.Items[i] is DataRowView drv && drv["ProductID"].ToString() == pid)
                {
                    comboBox9.SelectedIndex = i;
                    break;
                }
            }
        }
        private int GetAvailableSupplierStock(int productId)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT [Stock] FROM [SupplierProduct] WHERE [ProductID] = ?";
                    using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("?", productId);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            return Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking stock: " + ex.Message);
            }
            return 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null || string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Please select a Supplier.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboBox9.SelectedValue == null || string.IsNullOrWhiteSpace(comboBox9.Text))
            {
                MessageBox.Show("Please select a Product.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(textBox5.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid Quantity.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(textBox1.Text.Trim(), out int productId))
            {
                MessageBox.Show("Invalid Product ID. Please re-select the product.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int availableStock = GetAvailableSupplierStock(productId);

            if (availableStock <= 0)
            {
                MessageBox.Show(
                    $"⚠ '{comboBox9.Text}' is currently OUT OF STOCK at the supplier.\n\n" +
                    $"Available Stock: 0\n" +
                    $"Please choose a different product or wait for the supplier to restock.",
                    "Out of Stock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (quantity > availableStock)
            {
                MessageBox.Show(
                    $"⚠ Not enough stock from supplier!\n\n" +
                    $"Product:           {comboBox9.Text}\n" +
                    $"Requested Qty:  {quantity}\n" +
                    $"Available Stock:  {availableStock}\n\n" +
                    $"Please enter a quantity of {availableStock} or less.",
                    "Insufficient Stock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    OleDbTransaction trans = conn.BeginTransaction();

                    try
                    {
                        string qInv = "INSERT INTO [Manage Products] " +
                                      "([Product], [Category], [SubCategory], [Price], [Stock], [Unit], [Status], [Supplier Name]) " +
                                      "VALUES (?, ?, ?, ?, ?, ?, ?, ?)";

                        using (OleDbCommand cmd = new OleDbCommand(qInv, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("?", comboBox9.Text);
                            cmd.Parameters.AddWithValue("?", comboBox3.Text);
                            cmd.Parameters.AddWithValue("?", comboBox4.Text);
                            cmd.Parameters.AddWithValue("?", decimal.TryParse(textBox2.Text, out decimal ret) ? ret : 0);
                            cmd.Parameters.AddWithValue("?", quantity);
                            cmd.Parameters.AddWithValue("?", comboBox5.Text);
                            cmd.Parameters.AddWithValue("?", "Active");
                            cmd.Parameters.AddWithValue("?", comboBox1.Text);
                            cmd.ExecuteNonQuery();
                        }

                        string qUpd = "UPDATE [SupplierProduct] SET [Stock] = [Stock] - ? WHERE [ProductID] = ?";
                        using (OleDbCommand cmd = new OleDbCommand(qUpd, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("?", quantity);
                            cmd.Parameters.AddWithValue("?", textBox1.Text);
                            cmd.ExecuteNonQuery();
                        }
                        int newStock = availableStock - quantity;
                        string newStatus;
                        if (newStock <= 0)
                            newStatus = "Out of Stock";
                        else if (newStock <= 20)
                            newStatus = "Low Stock";
                        else
                            newStatus = "In Stock";

                        string qStatus = "UPDATE [SupplierProduct] SET [AvailabilityStatus] = ? WHERE [ProductID] = ?";
                        using (OleDbCommand cmd = new OleDbCommand(qStatus, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("?", newStatus);
                            cmd.Parameters.AddWithValue("?", productId);
                            cmd.ExecuteNonQuery();
                        }

                        trans.Commit();

                        MessageBox.Show(
                            $"Product '{comboBox9.Text}' successfully added to inventory!\n" +
                            $"Supplier: {comboBox1.Text}\n" +
                            $"Remaining supplier stock: {newStock}",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save Error: " + ex.Message);
            }
        }

        private void SetControlText(ComboBox cb, string val)
        {
            if (cb == null || string.IsNullOrEmpty(val)) return;
            int idx = cb.FindStringExact(val);
            if (idx >= 0) cb.SelectedIndex = idx; else cb.Text = val;
        }

        private void ClearFields()
        {
            textBox1.Clear();
            textBox5.Clear();
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e) { }

        private void guna2GradientPanel3_Paint(object sender, PaintEventArgs e) { }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }

    public static class UserSession
    {
        public static int RetailerID { get; set; } = 1;
    }
}