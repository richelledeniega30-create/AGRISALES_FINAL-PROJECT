using Guna.UI2.WinForms;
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
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Sample
{
    public partial class Customer_Menu : Form
    {
        string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\richelle deniega\Documents\AGRISALES.mdb;";
        List<CartItem> myCart = new List<CartItem>();
        NumericUpDown numSelector = new NumericUpDown();
        private string currentUser; private string currentUserEmail;
        private string currentUserName;
        public int selectedCustomerId = 0;
        public int currentCustomerID = 0;

        public Customer_Menu(int customerID)
        {
            InitializeComponent();
            numSelector.Visible = false;
            numSelector.BringToFront();
            dgvBrowse.Controls.Add(numSelector);
            numSelector.Minimum = 1;
            numSelector.Maximum = 100;
            numSelector.Value = 1;
            currentCustomerID = customerID;

        }
        private void Customer_Menu_Load(object sender, EventArgs e)
        {
            LoadProductsFromDatabase();
            LoadCustomerProfile();
            LoadCategories();
        }

        public class CartItem
        {
            public int ProductId { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public string Unit { get; set; }
        }
        public class CartEventArgs : EventArgs
        {
            public int ProductId { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
        }
        private void LoadCustomerProfile()
        {

            if (currentCustomerID == 0) return;

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT [Customer Name], [Contact Number], [Email Address], " +
                                   "[Address], [Age], [Gender], [Password] " +
                                   "FROM [Customers] WHERE [Customer ID] = " + currentCustomerID;

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtFullName.Text = reader["Customer Name"].ToString();
                            guna2TextBox2.Text = reader["Email Address"].ToString();
                            guna2TextBox3.Text = reader["Contact Number"].ToString();
                            guna2TextBox8.Text = reader["Address"].ToString();
                            numericUpDown4.Value = Convert.ToDecimal(reader["Age"]);
                            comboBox1.Text = reader["Gender"].ToString();
                            txtPasswordd.Text = reader["Password"].ToString();
                            txtConfirmPassword.Text = reader["Password"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading profile: " + ex.Message);
            }
        }
        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button12_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button14_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button16_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout from your account?",
                                                  "AgriSales Logout",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Form1 loginPage = new Form1();
                loginPage.Show();

                this.Close();
            }
        }
        private void LoadProducts()
        {

        }

        private void RefreshCartUI()
        {
            flpShoppingCart.Controls.Clear();
            decimal total = 0;

            foreach (var item in myCart)
            {
                Label lbl = new Label();
                lbl.AutoSize = true;
                lbl.Margin = new Padding(3, 5, 3, 5);
                lbl.Text = $"{item.Name} (x{item.Quantity}) - ₱{item.Price * item.Quantity:N2}";

                flpShoppingCart.Controls.Add(lbl);
                total += (item.Price * item.Quantity);
            }
            lblTotal.Text = $"Total: ₱{total:N2}";
        }
        private void RefreshCartDisplay()
        {
            int totalQuantity = myCart.Sum(i => i.Quantity);
            decimal subtotal = myCart.Sum(i => i.Price * i.Quantity);

            decimal discount = CalculateDiscount(totalQuantity, subtotal);
            decimal finalTotal = subtotal - discount;

            lblTotal.Text = $"Total: ₱{finalTotal:N2}";
            lblDiscountDisplay.Text = $"Discount: ₱{discount:N2}";
        }
        private void LoadProductsFromDatabase()
        {
            dgvBrowse.ColumnHeadersVisible = true;
            dgvBrowse.EnableHeadersVisualStyles = false;
            dgvBrowse.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBrowse.ReadOnly = false;
            dgvBrowse.AllowUserToAddRows = false;
            dgvBrowse.Columns.Clear();

            string query = "SELECT [ProductID], [Category], [Product], [Unit], [Price], [Stock] FROM [Manage Products]";

            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                try
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    new OleDbDataAdapter(query, conn).Fill(dt);
                    dgvBrowse.DataSource = dt;
                    dgvBrowse.ColumnHeadersHeight = 30;
                    dgvBrowse.ColumnHeadersVisible = true;
                    if (dgvBrowse.Columns["txtQty"] == null)
                    {
                        DataGridViewTextBoxColumn qtyCol = new DataGridViewTextBoxColumn();
                        qtyCol.Name = "txtQty";
                        qtyCol.HeaderText = "Qty";
                        qtyCol.Width = 60;
                        dgvBrowse.Columns.Add(qtyCol);
                    }
                    if (dgvBrowse.Columns["BtnAddCart"] == null)
                    {
                        DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn();
                        btnColumn.Name = "BtnAddCart";
                        btnColumn.HeaderText = "Action";
                        btnColumn.Text = "Add to Cart";
                        btnColumn.UseColumnTextForButtonValue = true;
                        dgvBrowse.Columns.Add(btnColumn);
                    }
                    foreach (DataGridViewRow row in dgvBrowse.Rows)
                    {
                        row.Cells["txtQty"].Value = 1;
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }
        private void AddToCart(string name, decimal price, string unit, int quantity)
        {
            Panel pnlItem = new Panel { Size = new Size(flpShoppingCart.Width - 25, 40) };
            Label lblItem = new Label
            {
                Text = $"{name} (x{quantity}) - ₱{price * quantity:N2}",
                AutoSize = true,
                Location = new Point(5, 10)
            };
            Button btnRemove = new Button
            {
                Text = "X",
                Size = new Size(30, 30),
                Location = new Point(pnlItem.Width - 40, 5),
                BackColor = Color.Red,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnRemove.Click += (s, e) =>
            {
                var itemToRemove = myCart.FirstOrDefault(x => x.Name == name);
                if (itemToRemove != null)
                {
                    myCart.Remove(itemToRemove);
                }
                flpShoppingCart.Controls.Remove(pnlItem);
                pnlItem.Dispose();
                UpdateCartTotal();
            };

            pnlItem.Controls.Add(lblItem);
            pnlItem.Controls.Add(btnRemove);
            flpShoppingCart.Controls.Add(pnlItem);
            RefreshCartDisplay();
        }
        private void UpdateCartTotal()
        {
            decimal total = 0;
            foreach (var item in myCart)
            {
                total += (item.Price * item.Quantity);
            }
            lblTotal.Text = $"Total: ₱{total:N2}";
        }
        private void Customer_Menu_Load_1(object sender, EventArgs e)
        {
            LoadProductsFromDatabase();
        }
        private void DebugDatabaseColumns()
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();
                DataTable schemaTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Columns,
                    new object[] { null, null, "Manage Products", null });

                string columns = "Columns found: ";
                foreach (DataRow row in schemaTable.Rows)
                {
                    columns += row["COLUMN_NAME"].ToString() + " | ";
                }
                MessageBox.Show(columns);
            }
        }
        private void dgvBrowse_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvBrowse.Columns[e.ColumnIndex].Name == "BtnAddCart")
            {
                DataGridViewRow row = dgvBrowse.Rows[e.RowIndex];

                string name = row.Cells["Product"].Value?.ToString() ?? "Item";
                decimal price = Convert.ToDecimal(row.Cells["Price"].Value ?? 0);
                int quantity = Convert.ToInt32(row.Cells["txtQty"].Value ?? 1);
                string unit = row.Cells["Unit"].Value?.ToString() ?? "";
                myCart.Add(new CartItem { Name = name, Price = price, Quantity = quantity, Unit = unit });
                AddToCart(name, price, unit, quantity);
                UpdateCartTotal();
            }
        }
        private void dgvBrowse_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvBrowse.CurrentCell.ColumnIndex == dgvBrowse.Columns["txtQty"].Index)
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress -= Tb_KeyPress;
                    tb.KeyPress += Tb_KeyPress;
                }
            }
        }
        private void dgvBrowse_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvBrowse.Columns[e.ColumnIndex].Name == "qtyCol")
            {
                Rectangle rect = dgvBrowse.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);

                numSelector.Bounds = rect;
                numSelector.Visible = true;
                numSelector.Value = 1;
            }
            else
            {
                numSelector.Visible = false;
            }
        }
        private void dgvHistory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvHistory.Rows.Count)
            {
                object idValue = dgvHistory.Rows[e.RowIndex].Cells["TransactionID"].Value;

                if (idValue != null && idValue != DBNull.Value)
                {
                    int selectedTransactionID = Convert.ToInt32(idValue);
                    using (OleDbConnection conn = new OleDbConnection(connString))
                    {
                        conn.Open();
                        string testQuery = "SELECT COUNT(*) FROM [Sales] WHERE [TransactionID] = " + selectedTransactionID;
                        using (OleDbCommand cmdTest = new OleDbCommand(testQuery, conn))
                        {
                            int count = Convert.ToInt32(cmdTest.ExecuteScalar());
                            MessageBox.Show($"Found {count} items in the Sales table for Transaction ID {selectedTransactionID}");
                        }
                    }
                }
            }
        }
        private void Tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (myCart.Count == 0)
            {
                MessageBox.Show("Your cart is empty!", "AgriSales", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Proceed to checkout? Your order will be saved as Pending.",
                                                  "Confirm Checkout",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            int totalQty = myCart.Sum(i => i.Quantity);
            decimal subtotal = myCart.Sum(i => i.Price * i.Quantity);
            decimal totalDiscount = CalculateDiscount(totalQty, subtotal);
            decimal discountPercentage = (subtotal > 0) ? (totalDiscount / subtotal) : 0;
            decimal finalTotal = subtotal - totalDiscount;

            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                try
                {
                    conn.Open();
                    string transQuery = "INSERT INTO [Transaction] ([Date], [Customer Name], [Items], [Total Amount], [Status]) " +
                                        "VALUES (?, ?, ?, ?, ?)";
                    int newTransactionID = 0;

                    using (OleDbCommand cmd = new OleDbCommand(transQuery, conn))
                    {
                        cmd.Parameters.Add("?", OleDbType.Date).Value = DateTime.Now.Date;
                        cmd.Parameters.Add("?", OleDbType.VarChar).Value = currentUserName ?? "";
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = totalQty;
                        cmd.Parameters.Add("?", OleDbType.Currency).Value = finalTotal;
                        cmd.Parameters.Add("?", OleDbType.VarChar).Value = "Pending";
                        cmd.ExecuteNonQuery();
                    }

                    using (OleDbCommand cmdId = new OleDbCommand("SELECT @@IDENTITY", conn))
                    {
                        object idResult = cmdId.ExecuteScalar();
                        if (idResult == null || idResult == DBNull.Value)
                        {
                            MessageBox.Show("Failed to get Transaction ID.");
                            return;
                        }
                        newTransactionID = Convert.ToInt32(idResult);
                    }

                    if (newTransactionID == 0)
                    {
                        MessageBox.Show("Transaction ID is 0 — something went wrong.");
                        return;
                    }

                    foreach (var item in myCart)
                    {
                        decimal itemDiscount = (item.Price * item.Quantity) * discountPercentage;
                        decimal itemSubtotal = (item.Price * item.Quantity) - itemDiscount;

                        string salesQuery = "INSERT INTO [Sales] " +
                            "([ProductName], [Price], [Quantity], [Unit], [Discount], [Subtotal], [SaleDate], [TransactionID]) " +
                            "VALUES (?, ?, ?, ?, ?, ?, ?, ?)";

                        using (OleDbCommand cmdSales = new OleDbCommand(salesQuery, conn))
                        {
                            cmdSales.Parameters.Add("?", OleDbType.VarChar).Value = item.Name;
                            cmdSales.Parameters.Add("?", OleDbType.Currency).Value = item.Price;
                            cmdSales.Parameters.Add("?", OleDbType.Integer).Value = item.Quantity;
                            cmdSales.Parameters.Add("?", OleDbType.VarChar).Value = (object)item.Unit ?? DBNull.Value;
                            cmdSales.Parameters.Add("?", OleDbType.Currency).Value = itemDiscount;
                            cmdSales.Parameters.Add("?", OleDbType.Currency).Value = itemSubtotal;
                            cmdSales.Parameters.Add("?", OleDbType.Date).Value = DateTime.Now.Date;
                            cmdSales.Parameters.Add("?", OleDbType.VarChar).Value = newTransactionID.ToString();
                            cmdSales.ExecuteNonQuery();
                        }

                        string updateQuery = "UPDATE [Manage Products] SET [Stock] = [Stock] - ? WHERE [Product] = ?";
                        using (OleDbCommand cmdUpdate = new OleDbCommand(updateQuery, conn))
                        {
                            cmdUpdate.Parameters.Add("?", OleDbType.Integer).Value = item.Quantity;
                            cmdUpdate.Parameters.Add("?", OleDbType.VarChar).Value = item.Name;
                            cmdUpdate.ExecuteNonQuery();
                        }
                    }

                    myCart.Clear();
                    flpShoppingCart.Controls.Clear();
                    lblTotal.Text = "Total: ₱0.00";
                    lblDiscountDisplay.Text = "Discount: ₱0.00";

                    LoadTransactionHistory(currentUserName);

                    Receipt receiptForm = new Receipt(
                        newTransactionID,
                        currentUserName ?? "",
                        DateTime.Now.ToShortDateString(),
                        0,        
                        0,          
                        subtotal,  
                        finalTotal  
                    );
                    receiptForm.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving transaction: " + ex.Message);
                }
            }
        }


        private decimal CalculateDiscount(int totalQuantity, decimal subtotal)
        {
            if (totalQuantity >= 50) return subtotal * 0.20m;
            if (totalQuantity >= 30) return subtotal * 0.15m;
            if (totalQuantity >= 10) return subtotal * 0.10m;
            return 0;
        }

        private void btnClearcart_Click(object sender, EventArgs e)
        {
            myCart.Clear();
            flpShoppingCart.Controls.Clear();
            lblTotal.Text = "Total: ₱0.00";
            MessageBox.Show("Your cart has been cleared.");
        }
        private void LoadTransactionHistory(string name, DateTime? filterDate = null)
        {
            if (string.IsNullOrWhiteSpace(name)) return;

            string query = "SELECT [Date], [Items], [Total Amount], [Payment Method] FROM [Transaction] WHERE [Customer Name] LIKE ?";

            if (filterDate.HasValue)
            {
                query += " AND [Date] = ?";
            }

            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                try
                {
                    conn.Open();
                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.Add("?", OleDbType.VarWChar).Value = "%" + name.Trim() + "%";
                        if (filterDate.HasValue)
                        {
                            cmd.Parameters.Add("?", OleDbType.Date).Value = filterDate.Value.Date;
                        }

                        DataTable dt = new DataTable();
                        using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                        dgvHistory.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error in LoadHistory: " + ex.Message);
                }
            }
        }
        private void LoadHistorySummary()
        {
            if (string.IsNullOrWhiteSpace(currentUserName)) return;
            string sumQuery = "SELECT SUM([Total Amount]) AS TotalSpent, COUNT([Transaction ID]) AS OrderCount " +
                              "FROM [Transaction] WHERE [Customer Name] LIKE ?";

            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                try
                {
                    conn.Open();
                    using (OleDbCommand cmd = new OleDbCommand(sumQuery, conn))
                    {
                        cmd.Parameters.Add("?", OleDbType.VarWChar).Value = "%" + currentUserName.Trim() + "%";

                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                decimal totalSpent = (reader["TotalSpent"] != DBNull.Value) ? Convert.ToDecimal(reader["TotalSpent"]) : 0;
                                int orderCount = (reader["OrderCount"] != DBNull.Value) ? Convert.ToInt32(reader["OrderCount"]) : 0;

                                lblTotalSpent.Text = $"₱{totalSpent:N2}";
                                lblOrderCount.Text = $" {orderCount}";
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                }
            }
        }
        private void guna2TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (guna2TabControl1.SelectedTab != null && guna2TabControl1.SelectedTab.Name == "TransactionHistory")
            {
                LoadTransactionHistory(currentUserName);
                LoadHistorySummary();
            }
        }
        public void SetUser(int id, string email, string name)
        {
            currentCustomerID = id;
            currentUserEmail = email;
            currentUserName = name;

            LoadCustomerProfile();
            LoadTransactionHistory(currentUserName);
            LoadHistorySummary();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (currentCustomerID == 0)
            {
                MessageBox.Show("Invalid user session.");
                return;
            }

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

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    conn.Open();

                    string query = "UPDATE [Customers] SET " +
                                   "[Customer Name] = ?, " +
                                   "[Contact Number] = ?, " +
                                   "[Email Address] = ?, " +
                                   "[Address] = ?, " +
                                   "[Age] = ?, " +
                                   "[Gender] = ?, " +
                                   "[Password] = ? " +
                                   "WHERE [Customer ID] = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@p1", txtFullName.Text);
                        cmd.Parameters.AddWithValue("@p2", guna2TextBox3.Text);
                        cmd.Parameters.AddWithValue("@p3", guna2TextBox2.Text);
                        cmd.Parameters.AddWithValue("@p4", guna2TextBox8.Text);
                        cmd.Parameters.AddWithValue("@p5", Convert.ToInt32(numericUpDown4.Value));
                        cmd.Parameters.AddWithValue("@p6", comboBox1.Text);
                        cmd.Parameters.AddWithValue("@p7", txtPasswordd.Text);
                        cmd.Parameters.AddWithValue("@p8", currentCustomerID);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            // Update session variables
                            currentUserName = txtFullName.Text;
                            currentUserEmail = guna2TextBox2.Text;
                            MessageBox.Show("Profile updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Update failed. Please try again.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void comboPayment_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            LoadCustomerProfile();
        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox5_TextChanged(object sender, EventArgs e)
        {
            string keyword = guna2TextBox5.Text.Trim().ToLower();
            string category = comboBox2.Text;
            FilterProducts(keyword, category);
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string keyword = guna2TextBox5.Text.Trim().ToLower();
            string category = comboBox2.Text;
            FilterProducts(keyword, category);
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            guna2TextBox5.Text = "";
            comboBox2.SelectedIndex = -1;
            LoadProductsFromDatabase();
        }

        private void guna2Button25_Click(object sender, EventArgs e)
        {
            guna2TextBox5.Text = "";
            comboBox2.SelectedIndex = -1;
            LoadProductsFromDatabase();
            LoadCategories();
            MessageBox.Show("Products refreshed!", "Refresh",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void FilterProducts(string keyword, string category)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    conn.Open();

                    string query = "SELECT [ProductID], [Category], [Product], [Unit], [Price], [Stock] " +
                                   "FROM [Manage Products] WHERE [Stock] > 0";

                    if (!string.IsNullOrEmpty(category) && category != "All Categories")
                        query += " AND [Category] = '" + category + "'";
                    if (!string.IsNullOrEmpty(keyword))
                        query += " AND (LCase([Product]) LIKE '%" + keyword + "%' " +
                                 "OR LCase([Category]) LIKE '%" + keyword + "%')";

                    DataTable dt = new DataTable();
                    new OleDbDataAdapter(query, conn).Fill(dt);
                    dgvBrowse.DataSource = dt;

                    if (dgvBrowse.Columns["txtQty"] == null)
                    {
                        DataGridViewTextBoxColumn qtyCol = new DataGridViewTextBoxColumn();
                        qtyCol.Name = "txtQty";
                        qtyCol.HeaderText = "Qty";
                        qtyCol.Width = 60;
                        dgvBrowse.Columns.Add(qtyCol);
                    }

                    if (dgvBrowse.Columns["BtnAddCart"] == null)
                    {
                        DataGridViewButtonColumn btnCol = new DataGridViewButtonColumn();
                        btnCol.Name = "BtnAddCart";
                        btnCol.HeaderText = "Action";
                        btnCol.Text = "Add to Cart";
                        btnCol.UseColumnTextForButtonValue = true;
                        dgvBrowse.Columns.Add(btnCol);
                    }

                    foreach (DataGridViewRow row in dgvBrowse.Rows)
                    {
                        if (row.Cells["txtQty"].Value == null)
                            row.Cells["txtQty"].Value = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Filter Error: " + ex.Message);
            }
        }
        private void LoadCategories()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT DISTINCT [Category] FROM [Manage Products] WHERE [Stock] > 0";
                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("All Categories"); 
                    foreach (DataRow row in dt.Rows)
                    {
                        comboBox2.Items.Add(row["Category"].ToString());
                    }
                    comboBox2.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message);
            }
        }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            LoadTransactionHistory(currentUserName, dateTimePicker1.Value.Date);
        }
    }
}
