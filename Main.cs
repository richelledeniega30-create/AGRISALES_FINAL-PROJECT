using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;

namespace Sample
{
    public partial class Main : Form
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\richelle deniega\Documents\AGRISALES.mdb;";
        public Main()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.Main_Load);
            UpdateDashboardTotals();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            btnDashboard.PerformClick();
            lblClock.Text = DateTime.Now.ToString("hh:mm:ss tt");
            timer1.Start();
            LoadData("SELECT * FROM [Manage Products]");
            LoadCategories();
            LoadCustomerData();
            LoadTransactionData();
            UpdateDashboard();
            LoadChartData();
            LoadSalesTrend();
            UpdateDash();
            UpdateDashboardLabels();
            LoadCategoryComboBox();
            CleanupNegativeSupplierStock();
            LoadDailySalesTrend();
        }

        private void CleanupNegativeSupplierStock()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string fix = "UPDATE [SupplierProduct] SET [Stock] = 0 WHERE [Stock] < 0";
                    using (OleDbCommand cmd = new OleDbCommand(fix, conn))
                    {
                        int affected = cmd.ExecuteNonQuery();
                        if (affected > 0)
                        {
                            string fixStatus = "UPDATE [SupplierProduct] SET [AvailabilityStatus] = 'Out of Stock' " +
                                               "WHERE [Stock] = 0";
                            using (OleDbCommand cmd2 = new OleDbCommand(fixStatus, conn))
                            {
                                cmd2.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cleanup Error: " + ex.Message);
            }
        }

        private void LoadData(string query)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    guna2DataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }
        private void LoadDailySalesTrend()
        {
            try
            {
                chart3.Series.Clear();
                chart3.Titles.Clear();
                chart3.Legends.Clear();

                chart3.BackColor = Color.White;
                chart3.BorderlineColor = Color.LightGray;
                chart3.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
                chart3.BorderlineWidth = 1;
                chart3.ChartAreas[0].BackColor = Color.White;
                chart3.ChartAreas[0].BorderColor = Color.LightGray;
                chart3.ChartAreas[0].BorderWidth = 1;

                chart3.ChartAreas[0].AxisX.Enabled =
                    System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
                chart3.ChartAreas[0].AxisY.Enabled =
                    System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;

                var series = chart3.Series.Add("Daily Sales");
                series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut;
                series.IsValueShownAsLabel = true;
                series.Label = "#VALX\n₱#VAL{#,##0.00}";
                series["PieLabelStyle"] = "Outside";
                series["DoughnutRadius"] = "50";
                series.Font = new Font("Arial", 7, FontStyle.Bold);
                series.LabelForeColor = Color.Black;
                series.BorderWidth = 2;
                series.BorderColor = Color.White;

                chart3.Legends.Clear();
                var legend = chart3.Legends.Add("SalesLegend");
                legend.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom;
                legend.Alignment = StringAlignment.Center;
                legend.Font = new Font("Arial", 7, FontStyle.Regular);
                legend.BackColor = Color.White;
                series.Legend = "SalesLegend";
                series.IsVisibleInLegend = true;
                series.LegendText = "#VALX";

                SortedDictionary<int, double> dailyTotals = new SortedDictionary<int, double>();
                SortedDictionary<int, string> dailyLabels = new SortedDictionary<int, string>();

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT Year([SaleDate]) AS yr, Month([SaleDate]) AS mo, " +
                                   "Day([SaleDate]) AS dy, SUM([Subtotal]) AS DailyTotal " +
                                   "FROM [Sales] " +
                                   "WHERE [SaleDate] IS NOT NULL AND [Subtotal] IS NOT NULL " +
                                   "GROUP BY Year([SaleDate]), Month([SaleDate]), Day([SaleDate]) " +
                                   "ORDER BY Year([SaleDate]) ASC, Month([SaleDate]) ASC, Day([SaleDate]) ASC";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (reader["yr"] == DBNull.Value || reader["mo"] == DBNull.Value ||
                                reader["dy"] == DBNull.Value) continue;

                            int yr = Convert.ToInt32(reader["yr"]);
                            int mo = Convert.ToInt32(reader["mo"]);
                            int dy = Convert.ToInt32(reader["dy"]);
                            double total = reader["DailyTotal"] == DBNull.Value ? 0 :
                                           Convert.ToDouble(reader["DailyTotal"]);

                            if (total <= 0) continue;

                            int dateKey = yr * 10000 + mo * 100 + dy;
                            string label = $"{new DateTime(yr, mo, dy):MMM dd, yyyy}";

                            if (dailyTotals.ContainsKey(dateKey))
                                dailyTotals[dateKey] += total;
                            else
                            {
                                dailyTotals[dateKey] = total;
                                dailyLabels[dateKey] = label;
                            }
                        }
                    }
                }
                Color[] colors = new Color[]
                {
            Color.FromArgb(46, 125, 50),  
            Color.FromArgb(102, 187, 106),  
            Color.FromArgb(255, 152, 0),    
            Color.FromArgb(66, 165, 245),  
            Color.FromArgb(239, 83, 80),  
            Color.FromArgb(171, 71, 188),  
            Color.FromArgb(38, 166, 154),   
            Color.FromArgb(255, 213, 79),   
            Color.FromArgb(78, 52, 46),    
            Color.FromArgb(120, 144, 156),  
                };

                if (dailyTotals.Count == 0)
                {
                    int fi = series.Points.AddXY("No Sales Data", 1);
                    series.Points[fi].Color = Color.FromArgb(200, 200, 200);
                    series.Points[fi].Label = "No Sales Data";
                }
                else
                {
                    int colorIndex = 0;
                    foreach (var kvp in dailyTotals)
                    {
                        int dateKey = kvp.Key;
                        double total = kvp.Value;
                        string label = dailyLabels[dateKey];

                        int idx = series.Points.AddXY(label, total);

                        series.Points[idx].Color = colors[colorIndex % colors.Length];
                        series.Points[idx].BorderColor = Color.White;
                        series.Points[idx].BorderWidth = 2;

                        int yr = dateKey / 10000;
                        int mo = (dateKey % 10000) / 100;
                        int dy = dateKey % 100;
                        DateTime date = new DateTime(yr, mo, dy);
                        if (date.Date == DateTime.Today)
                        {
                            series.Points[idx]["Exploded"] = "true";
                            series.Points[idx].Color = Color.FromArgb(255, 152, 0);

                            colorIndex++;
                        }
                    }

                    chart3.Titles.Add("Daily Sales Trend");
                    chart3.Titles[0].Font = new Font("Arial", 9, FontStyle.Bold);
                    chart3.Titles[0].ForeColor = Color.FromArgb(46, 125, 50);
                    chart3.Titles[0].Alignment = ContentAlignment.TopCenter;
                    chart3.Height = 300;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Daily Sales Trend Error: " + ex.Message);
            }
        }
        private void LoadCategories()
        {
            string query = "SELECT DISTINCT Category FROM [Manage Products]";
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
            }
        }

        private void LoadSalesData()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    string query = "SELECT * FROM [Sales]";
                    OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    guna2DataGridView4.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales: " + ex.Message);
            }
        }

        private void LoadTransactionData()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    string query = "SELECT * FROM [Transaction]";
                    OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvTransactions.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Transaction Load Error: " + ex.Message);
            }
        }

        private void LoadCustomerData()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    string query = "SELECT * FROM [Customers]";
                    OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvCustomers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Customer Load Error: " + ex.Message);
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            guna2TextBox2.Text = "";
            pnlDashboard.Visible = true;
            pnlManageProducts.Visible = false;
            pnlDashboard.BringToFront();
            LoadChartData();
            UpdateDashboard();
            lblDashboardSign.Text = "DASHBOARD";
            pnltitlebar.BackColor = Color.MistyRose;
            LoadDailySalesTrend();
        }

        private void btnManageProducts_Click(object sender, EventArgs e)
        {
            guna2TextBox2.Text = "";
            lblDashboardSign.Text = "MANAGE PRODUCTS";
            pnlDashboard.Visible = false;
            pnlManageProducts.Visible = true;
            pnlManageProducts.BringToFront();
        }

        private void LoadProducts()
        {
            string query = "SELECT ProductID, Product, Category, Price, Stock, Unit, " +
                    "IIf(Stock <= 0, 'Out of Stock', IIf(Stock < 10, 'Low Stock', 'Good')) AS Status " +
                    "FROM [Manage Products]";

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    guna2DataGridView1.DataSource = dt;
                    if (guna2DataGridView1.Columns["Status"] != null)
                        guna2DataGridView1.Columns["Status"].Visible = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading products: " + ex.Message);
                }
            }
        }

        private void ManageProducts_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy | hh:mm:ss tt");
            int hour = DateTime.Now.Hour;
            string greeting = (hour < 12) ? "Good Morning" :
                             (hour < 17) ? "Good Afternoon" :
                             (hour < 21) ? "Good Evening" : "Good Night";
            lblGreeting.Text = greeting + ", Retailer";
        }

        private void btnViewAll_Click(object sender, EventArgs e) { }

        private void btnReports_Click(object sender, EventArgs e)
        {
            guna2TextBox2.Text = "";
            lblDashboardSign.Text = "REPORTS";
            pnlDashboard.Visible = false;
            pnlManageProducts.Visible = false;
            pnlReports.Visible = true;
            pnlReports.BringToFront();
            LoadChartData();
            UpdateDashboard();
        }

        private void guna2GradientPanel14_Paint(object sender, PaintEventArgs e) { }
        private void guna2GradientPanel11_Paint(object sender, PaintEventArgs e) { }

        private void btnSales_Click(object sender, EventArgs e)
        {
            guna2TextBox2.Text = "";
            lblDashboardSign.Text = "SALES";
            pnlDashboard.Visible = false;
            pnlManageProducts.Visible = false;
            pnlReports.Visible = false;
            pnlSales.Visible = true;
            pnlSales.BringToFront();
            LoadSalesData();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            guna2TextBox2.Text = "";
            lblDashboardSign.Text = "CUSTOMERS LIST";
            pnlDashboard.Visible = false;
            pnlManageProducts.Visible = false;
            pnlReports.Visible = false;
            pnlSales.Visible = false;
            pnlCustomers.Visible = true;
            pnlCustomers.BringToFront();
        }

        private void btnDataManagement_Click(object sender, EventArgs e)
        {
            lblDashboardSign.Text = "DATA MANAGEMENT";
            pnlDashboard.Visible = false;
            pnlManageProducts.Visible = false;
            pnlReports.Visible = false;
            pnlSales.Visible = false;
            pnlCustomers.Visible = false;
        }

        private void pnlCustomers_Paint(object sender, PaintEventArgs e) { }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            guna2TextBox2.Text = "";
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "AgriSales Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Form1 loginPage = new Form1();
                loginPage.Show();
                this.Close();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (guna2DataGridView1.SelectedRows.Count > 0)
            {
                string id = guna2DataGridView1.SelectedRows[0].Cells["ProductID"].Value.ToString();
                MessageBox.Show("Edit logic for Product ID: " + id);
            }
            else { MessageBox.Show("Please select a product to edit."); }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (guna2DataGridView1.SelectedRows.Count > 0)
            {
                string id = guna2DataGridView1.SelectedRows[0].Cells["ProductID"].Value.ToString();
                if (MessageBox.Show("Delete this product?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    ExecuteQuery($"DELETE FROM [Manage Products] WHERE [ProductID] = {id}");
                    LoadData("SELECT * FROM [Manage Products]");
                    UpdateDashboard();
                }
            }
        }

        private void ExecuteQuery(string query)
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();
                OleDbCommand cmd = new OleDbCommand(query, conn);
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ FULLY FIXED RESTOCK - no negative supplier stock possible
        private void btnRestock_Click(object sender, EventArgs e)
        {
            if (guna2DataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to restock.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string id = guna2DataGridView1.SelectedRows[0].Cells["ProductID"].Value.ToString();
            string productName = guna2DataGridView1.SelectedRows[0].Cells["Product"].Value.ToString();
            int currentStock = Convert.ToInt32(guna2DataGridView1.SelectedRows[0].Cells["Stock"].Value);

            int supplierStock = 0;
            string supplierName = "";
            int supplierProductID = 0;

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string supplierQuery = "SELECT TOP 1 [SupplierProductID], [Stock], [SupplierName] " +
                                           "FROM [SupplierProduct] " +
                                           "WHERE LCase([ProductName]) = LCase(?) " +
                                           "ORDER BY [Stock] DESC";

                    using (OleDbCommand cmd = new OleDbCommand(supplierQuery, conn))
                    {
                        cmd.Parameters.Add("?", OleDbType.VarChar).Value = productName;
                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                supplierProductID = Convert.ToInt32(reader["SupplierProductID"]);
                                // ✅ Ensure supplier stock is never read as negative
                                int rawStock = reader["Stock"] != DBNull.Value ? Convert.ToInt32(reader["Stock"]) : 0;
                                supplierStock = Math.Max(0, rawStock);
                                supplierName = reader["SupplierName"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching supplier data: " + ex.Message);
                return;
            }

            if (supplierProductID == 0)
            {
                MessageBox.Show($"No supplier record found for '{productName}'.\nMake sure the product exists in SupplierProduct table.",
                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (supplierStock <= 0)
            {
                MessageBox.Show($"No supplier stock available for '{productName}'.\nPlease contact your supplier to replenish.",
                    "Out of Supplier Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Product        : {productName}\n" +
                $"Store Stock    : {currentStock}\n" +
                $"Supplier       : {supplierName}\n" +
                $"Supplier Stock : {supplierStock}\n\n" +
                $"Enter quantity to restock (max: {supplierStock}):",
                "Restock Product");

            if (string.IsNullOrEmpty(input)) return;

            if (!int.TryParse(input, out int addQty) || addQty <= 0)
            {
                MessageBox.Show("Please enter a valid positive number.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ Hard block: cannot exceed supplier stock
            if (addQty > supplierStock)
            {
                MessageBox.Show(
                    $"Cannot restock {addQty} units.\n" +
                    $"Supplier '{supplierName}' only has {supplierStock} units available.\n\n" +
                    $"Supplier stock cannot go negative.",
                    "Insufficient Supplier Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int newStoreStock = currentStock + addQty;

            // ✅ Math.Max ensures supplier stock NEVER goes below 0
            int newSupplierStock = Math.Max(0, supplierStock - addQty);

            DialogResult confirm = MessageBox.Show(
                $"──── Restock Summary ────\n\n" +
                $"Product        : {productName}\n" +
                $"Supplier       : {supplierName}\n\n" +
                $"Store Stock    : {currentStock}  →  {newStoreStock}\n" +
                $"Supplier Stock : {supplierStock}  →  {newSupplierStock}\n\n" +
                $"Confirm restock?",
                "Confirm Restock", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    // 1. Update store stock
                    string updateStore = "UPDATE [Manage Products] SET [Stock] = ? WHERE [ProductID] = ?";
                    using (OleDbCommand cmd = new OleDbCommand(updateStore, conn))
                    {
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = newStoreStock;
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = int.Parse(id);
                        cmd.ExecuteNonQuery();
                    }

                    // 2. ✅ Update supplier stock — guaranteed non-negative
                    string newSupplierStatus = newSupplierStock <= 0 ? "Out of Stock" :
                                               newSupplierStock < 10 ? "Low Stock" : "In Stock";

                    string updateSupplier = "UPDATE [SupplierProduct] SET [Stock] = ?, " +
                                            "[AvailabilityStatus] = ?, [LastUpdate] = ? " +
                                            "WHERE [SupplierProductID] = ?";
                    using (OleDbCommand cmd = new OleDbCommand(updateSupplier, conn))
                    {
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = newSupplierStock;
                        cmd.Parameters.Add("?", OleDbType.VarChar).Value = newSupplierStatus;
                        cmd.Parameters.Add("?", OleDbType.Date).Value = DateTime.Now;
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = supplierProductID;
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    $"Restock Successful!\n\n" +
                    $"Product        : {productName}\n" +
                    $"Store Stock    : {newStoreStock}\n" +
                    $"Supplier Stock : {newSupplierStock}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadData("SELECT * FROM [Manage Products]");
                LoadProducts();
                UpdateDashboard();
                UpdateDash();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Restock Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            AddProductForm addForm = new AddProductForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadData("SELECT * FROM [Manage Products]");
                UpdateDashboard();
            }
        }

        private void UpdateDashboard()
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    OleDbCommand cmdTotal = new OleDbCommand("SELECT COUNT(*) FROM [Manage Products]", conn);
                    lblTotalProducts.Text = cmdTotal.ExecuteScalar().ToString();

                    OleDbCommand cmdLowStock = new OleDbCommand("SELECT COUNT(*) FROM [Manage Products] WHERE Stock < 10", conn);
                    lblLowStock.Text = cmdLowStock.ExecuteScalar().ToString();

                    OleDbCommand cmdValue = new OleDbCommand("SELECT SUM(Price * Stock) FROM [Manage Products]", conn);
                    object valResult = cmdValue.ExecuteScalar();
                    lblInventoryValue.Text = valResult != DBNull.Value ? "₱" + Convert.ToDecimal(valResult).ToString("N2") : "₱0.00";

                    OleDbCommand cmdSumStock = new OleDbCommand("SELECT SUM(Stock) FROM [Manage Products]", conn);
                    object stockResult = cmdSumStock.ExecuteScalar();
                    lblTotalItems.Text = stockResult != DBNull.Value ? stockResult.ToString() : "0";
                }
                catch (Exception ex) { }
            }
        }

        private void btnRemoveSale_Click(object sender, EventArgs e)
        {
            if (guna2DataGridView4.SelectedRows.Count > 0)
            {
                string id = guna2DataGridView4.SelectedRows[0].Cells["ProductID"].Value.ToString();
                if (MessageBox.Show("Delete this sale record?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    ExecuteQuery($"DELETE FROM [Sales] WHERE [Product ID] = {id}");
                    LoadSalesData();
                }
            }
            else { MessageBox.Show("Please select a sale record to remove."); }
        }

        private void btnEditSale_Click(object sender, EventArgs e)
        {
            if (guna2DataGridView4.SelectedRows.Count > 0)
            {
                string id = guna2DataGridView4.SelectedRows[0].Cells["ProductID"].Value.ToString();
                MessageBox.Show("Open Edit Form for Product ID: " + id);
            }
            else { MessageBox.Show("Please select a sale record to edit."); }
        }

        private void guna2Button2_Click(object sender, EventArgs e) { }

        private void btnClearTransaction_Clear(object sender, EventArgs e)
        {
            dgvTransactions.DataSource = null;
            dgvTransactions.Rows.Clear();
            MessageBox.Show("Transaction display cleared.");
        }

        private void btnClearCustomer_Click(object sender, EventArgs e)
        {
            dgvCustomers.DataSource = null;
            dgvCustomers.Rows.Clear();
            MessageBox.Show("Customer display cleared.");
        }

        private void pnlReports_Paint(object sender, PaintEventArgs e) { }
        private void pnlManageProducts_Paint(object sender, PaintEventArgs e) { }

        private void chart4_Click(object sender, EventArgs e)
        {
            LoadChartData();
        }

        public void LoadChartData()
        {
            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\richelle deniega\Documents\AGRISALES.mdb;";
            try
            {
                chart4.Series.Clear();
                var series = chart4.Series.Add("BestSellers");
                series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
                series.IsValueShownAsLabel = true;
                series.Label = "#VALX: #VAL";
                string query = "SELECT TOP 5 [ProductName], SUM([Quantity]) AS TotalSold " +
                               "FROM [Sales] GROUP BY [ProductName] ORDER BY SUM([Quantity]) DESC";

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            series.Points.AddXY(reader["ProductName"].ToString(), Convert.ToInt32(reader["TotalSold"]));
                    }
                }
                chart4.ChartAreas[0].AxisX.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
                chart4.ChartAreas[0].AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Pie Chart Error: " + ex.Message);
            }
        }

        public void LoadSalesTrend()
        {
            chart2.Series.Clear();
            chart2.Series.Add("Trend");
            chart2.Series["Trend"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut;
            chart2.Series["Trend"]["PieLabelStyle"] = "Outside";
            chart2.Series["Trend"].IsValueShownAsLabel = true;

            string query = "SELECT Int(CDbl([SaleDate])) AS DayOnly, SUM([Subtotal]) AS DailyTotal " +
                           "FROM [Sales] WHERE [SaleDate] IS NOT NULL " +
                           "GROUP BY Int(CDbl([SaleDate])) ORDER BY Int(CDbl([SaleDate])) ASC";

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime date = DateTime.FromOADate(Convert.ToDouble(reader["DayOnly"]));
                            double total = Convert.ToDouble(reader["DailyTotal"]);
                            int index = chart2.Series["Trend"].Points.AddXY(date.ToString("MMM dd"), total);
                            chart2.Series["Trend"].Points[index].Label = $"{date.ToString("MMM dd")}\n₱{total:N2}";
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Doughnut Chart Error: " + ex.Message);
                }
            }
        }

        public void CalculateTotals()
        {
            double total = 0;
            foreach (DataGridViewRow row in guna2DataGridView4.Rows)
                total += Convert.ToDouble(row.Cells["Subtotal"].Value);
            lblTotalSls.Text = "Total Sales: ₱" + total.ToString("N2");
        }

        public void UpdateDashboardTotals()
        {
            string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\richelle deniega\Documents\AGRISALES.mdb;";
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    conn.Open();
                    string salesQuery = "SELECT SUM([Subtotal]) FROM [Sales]";
                    using (OleDbCommand cmd = new OleDbCommand(salesQuery, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        decimal totalSales = (result == DBNull.Value || result == null) ? 0 : Convert.ToDecimal(result);
                        labelTotalSales.Text = "₱" + totalSales.ToString("N2");
                    }
                    string ordersQuery = "SELECT COUNT(*) FROM [Transaction]";
                    using (OleDbCommand cmd = new OleDbCommand(ordersQuery, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        int totalOrders = (result == DBNull.Value || result == null) ? 0 : Convert.ToInt32(result);
                        labelTtlOrdr.Text = totalOrders.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void UpdateDash()
        {
            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\richelle deniega\Documents\AGRISALES.mdb;";
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    OleDbCommand cmdSales = new OleDbCommand("SELECT SUM([Subtotal]) FROM [Sales]", conn);
                    object salesResult = cmdSales.ExecuteScalar();
                    labelSales.Text = salesResult != DBNull.Value ? "₱" + Convert.ToDecimal(salesResult).ToString("N2") : "₱0.00";

                    OleDbCommand cmdOrders = new OleDbCommand("SELECT COUNT(*) FROM [Transaction]", conn);
                    object orderResult = cmdOrders.ExecuteScalar();
                    lblTotalOr.Text = orderResult != DBNull.Value ? orderResult.ToString() : "0";

                    OleDbCommand cmdProducts = new OleDbCommand("SELECT COUNT(*) FROM [Manage Products]", conn);
                    lblTotalProducts.Text = cmdProducts.ExecuteScalar().ToString();

                    OleDbCommand cmdOutStock = new OleDbCommand("SELECT COUNT(*) FROM [Manage Products] WHERE [Stock] < 1", conn);
                    lblOut.Text = cmdOutStock.ExecuteScalar().ToString();

                    OleDbCommand cmdCustomers = new OleDbCommand("SELECT COUNT(*) FROM [Customers]", conn);
                    lblCust.Text = cmdCustomers.ExecuteScalar().ToString();

                    OleDbCommand cmdQtySold = new OleDbCommand("SELECT SUM([Quantity]) FROM [Sales]", conn);
                    object qtyResult = cmdQtySold.ExecuteScalar();
                    lblTotalProductSold.Text = qtyResult != DBNull.Value ? qtyResult.ToString() : "0";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dashboard Update Error: " + ex.Message);
                }
            }
        }

        private void UpdateDashboardLabels()
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string salesQuery = "SELECT SUM([Subtotal]) FROM [Sales]";
                    using (OleDbCommand cmd = new OleDbCommand(salesQuery, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        decimal totalSales = (result == DBNull.Value || result == null) ? 0 : Convert.ToDecimal(result);
                        lblTotalSls.Text = "₱" + totalSales.ToString("N2");
                    }
                    string ordersQuery = "SELECT COUNT(*) FROM [Transaction]";
                    using (OleDbCommand cmd = new OleDbCommand(ordersQuery, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblOrders.Text = result != DBNull.Value ? result.ToString() : "0";
                    }
                    string lowStockQuery = "SELECT COUNT(*) FROM [Manage Products] WHERE [Stock] < 10";
                    using (OleDbCommand cmd = new OleDbCommand(lowStockQuery, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        label4.Text = result != DBNull.Value ? result.ToString() : "0";
                    }
                    string custQuery = "SELECT COUNT(*) FROM [Customers]";
                    using (OleDbCommand cmd = new OleDbCommand(custQuery, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblTotalCstmrs.Text = result != DBNull.Value ? result.ToString() : "0";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dashboard Update Error: " + ex.Message);
                }
            }
        }

        private void lblTotalProductSold_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }

        private void guna2DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (guna2DataGridView1.Columns[e.ColumnIndex].Name == "Status")
            {
                var cellValue = guna2DataGridView1.Rows[e.RowIndex].Cells["Stock"].Value;
                if (cellValue != null && int.TryParse(cellValue.ToString(), out int stockValue))
                {
                    if (stockValue <= 0)
                    {
                        e.Value = "Out of Stock";
                        guna2DataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Red;
                        guna2DataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
                    }
                    else if (stockValue < 10)
                    {
                        e.Value = "Low Stock";
                        guna2DataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Orange;
                        guna2DataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                    }
                    else
                    {
                        e.Value = "Good";
                        guna2DataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                        guna2DataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            guna2TextBox2.Text = "";
            lblDashboardSign.Text = "TRANSACTIONS";
            pnlDashboard.Visible = false;
            pnlManageProducts.Visible = false;
            pnlReports.Visible = false;
            pnlSales.Visible = false;
            pnlCustomers.Visible = false;
            pnlTransactions.Visible = true;
            pnlTransactions.BringToFront();
            LoadPendingTransactions();
        }

        private void LoadPendingTransactions()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM [Transaction] WHERE [Status] = 'Pending' ORDER BY [Date] DESC";
                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPendingOrders.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading pending transactions: " + ex.Message);
            }
        }

        private void LoadOrderItems(int transactionID)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT [ProductName], [Quantity], [Unit], [Price], [Discount], [Subtotal] " +
                                   "FROM [Sales] WHERE [TransactionID] = '" + transactionID.ToString() + "'";

                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    DGVORDERITEMS.DataSource = null;
                    DGVORDERITEMS.DataSource = dt;

                    decimal subtotal = 0, discount = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["Subtotal"] != DBNull.Value)
                            subtotal += Convert.ToDecimal(row["Subtotal"]);
                        if (row["Discount"] != DBNull.Value)
                            discount += Convert.ToDecimal(row["Discount"]);
                    }

                    decimal total = subtotal - discount;
                    lblSubtotalVal.Text = "₱" + subtotal.ToString("N2");
                    lblDiscountVal.Text = "₱" + discount.ToString("N2");
                    lblTotalVal.Text = "₱" + total.ToString("N2");
                    selectedTotalAmount = total;
                    txtAmountPaid.Text = "";
                    lblChangeVal.Text = "₱0.00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("LoadOrderItems Error: " + ex.Message);
            }
        }

        private int selectedTransactionID = 0;
        private decimal selectedTotalAmount = 0;

        private void txtAmountPaid_TextChanged_1(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtAmountPaid.Text, out decimal amountPaid))
            {
                decimal change = amountPaid - selectedTotalAmount;
                lblChangeVal.Text = change >= 0 ? "₱" + change.ToString("N2") : "Insufficient";
                btnConfirmPayment.Enabled = change >= 0;
            }
            else
            {
                lblChangeVal.Text = "₱0.00";
                btnConfirmPayment.Enabled = false;
            }
        }

        private void btnConfirmPayment_Click_1(object sender, EventArgs e)
        {
            if (selectedTransactionID == 0)
            {
                MessageBox.Show("Please select a transaction first.");
                return;
            }

            if (!decimal.TryParse(txtAmountPaid.Text, out decimal amountPaid) || amountPaid < selectedTotalAmount)
            {
                MessageBox.Show("Insufficient payment amount!");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Confirm payment of ₱{amountPaid:N2} for Transaction ID {selectedTransactionID}?",
                "Confirm Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                decimal change = amountPaid - selectedTotalAmount;

                // Get discount total from grid before clearing
                decimal discountTotal = 0;
                foreach (DataGridViewRow row in DGVORDERITEMS.Rows)
                {
                    if (row.Cells["Discount"] != null && row.Cells["Discount"].Value != null
                        && row.Cells["Discount"].Value != DBNull.Value)
                    {
                        discountTotal += Convert.ToDecimal(row.Cells["Discount"].Value);
                    }
                }
                decimal subtotalBeforeDiscount = selectedTotalAmount + discountTotal;

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string updateQuery = "UPDATE [Transaction] SET " +
                                         "[Status] = 'Completed', [Change] = ? " +
                                         "WHERE [Transaction ID] = ?";
                    using (OleDbCommand cmd = new OleDbCommand(updateQuery, conn))
                    {
                        cmd.Parameters.Add("?", OleDbType.Currency).Value = change;
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = selectedTransactionID;
                        cmd.ExecuteNonQuery();
                    }

                    string updateSalesTotal = "UPDATE [Sales] SET [Total Amount] = [Subtotal] - [Discount] " +
                                              "WHERE [TransactionID] = '" + selectedTransactionID.ToString() + "'";
                    using (OleDbCommand cmd = new OleDbCommand(updateSalesTotal, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                int receiptTransID = selectedTransactionID;
                string receiptCustomer = lblSelectedCustomer.Text.Replace("Customer: ", "");
                string receiptDate = lblSelectedDate.Text.Replace("Date: ", "");
                decimal receiptSubtotal = subtotalBeforeDiscount;
                decimal receiptTotal = selectedTotalAmount;

                panelPaymentCashier.Visible = false;
                DGVORDERITEMS.DataSource = null;
                lblSelectedTransID.Text = "Transaction ID: -";
                lblSelectedCustomer.Text = "Customer: -";
                lblSelectedDate.Text = "Date: -";
                lblSubtotalVal.Text = "₱0.00";
                lblDiscountVal.Text = "₱0.00";
                lblTotalVal.Text = "₱0.00";
                lblChangeVal.Text = "₱0.00";
                txtAmountPaid.Text = "";
                selectedTransactionID = 0;
                selectedTotalAmount = 0;

                LoadPendingTransactions();
                UpdateDash();
                UpdateDashboardTotals();

                // ✅ Show completed receipt
                Receipt receiptForm = new Receipt(
                    receiptTransID,
                    receiptCustomer,
                    receiptDate,
                    amountPaid,
                    change,
                    receiptSubtotal,
                    receiptTotal
                );
                receiptForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Payment Error: " + ex.Message);
            }
        }

        private void btnCancelSelection_Click_1(object sender, EventArgs e)
        {
            panelPaymentCashier.Visible = false;
            DGVORDERITEMS.DataSource = null;
            selectedTransactionID = 0;
            selectedTotalAmount = 0;
            lblSelectedTransID.Text = "Transaction ID: -";
            lblSelectedCustomer.Text = "Customer: -";
            lblChangeVal.Text = "₱0.00";
            txtAmountPaid.Text = "";
        }

        private void btnRefreshPending_Click_1(object sender, EventArgs e)
        {
            LoadPendingTransactions();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                LoadData("SELECT * FROM [Manage Products]");
                LoadCategories();
                LoadCustomerData();
                LoadTransactionData();
                LoadSalesData();
                UpdateDashboard();
                UpdateDash();
                UpdateDashboardTotals();
                UpdateDashboardLabels();
                LoadChartData();
                LoadSalesTrend();
                LoadDailySalesTrend(); 

                if (pnlTransactions.Visible)
                    LoadPendingTransactions();

                MessageBox.Show("Data refreshed successfully!", "Refresh",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Refresh Error: " + ex.Message);
            }
        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {
            string keyword = guna2TextBox2.Text.Trim().ToLower();
            if (pnlManageProducts.Visible) SearchProducts(keyword);
            else if (pnlSales.Visible) SearchSales(keyword);
            else if (pnlCustomers.Visible) SearchCustomers(keyword);
            else if (pnlTransactions.Visible) SearchTransactions(keyword);
        }

        private void SearchProducts(string keyword)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    string query = string.IsNullOrEmpty(keyword)
                        ? @"SELECT ProductID, Product, Category, Price, Stock, Unit,
                            IIf(Stock <= 0, 'Out of Stock', IIf(Stock < 10, 'Low Stock', 'Good')) AS Status
                            FROM [Manage Products]"
                        : @"SELECT ProductID, Product, Category, Price, Stock, Unit,
                            IIf(Stock <= 0, 'Out of Stock', IIf(Stock < 10, 'Low Stock', 'Good')) AS Status
                            FROM [Manage Products]
                            WHERE LCase([Product]) LIKE '%" + keyword + @"%'
                            OR LCase([Category]) LIKE '%" + keyword + @"%'";

                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    guna2DataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Products Error: " + ex.Message);
            }
        }

        private void SearchSales(string keyword)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    string query = "SELECT * FROM [Sales] WHERE LCase([ProductName]) LIKE '%" + keyword + "%'";
                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    guna2DataGridView4.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Error: " + ex.Message);
            }
        }

        private void SearchCustomers(string keyword)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    string query = string.IsNullOrEmpty(keyword)
                        ? "SELECT * FROM [Customers]"
                        : "SELECT * FROM [Customers] WHERE LCase([Customer Name]) LIKE '%" + keyword + "%' " +
                          "OR LCase([Address]) LIKE '%" + keyword + "%'";

                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCustomers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Customers Error: " + ex.Message);
            }
        }

        private void SearchTransactions(string keyword)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    string query = "SELECT * FROM [Transaction] WHERE [Status] = 'Pending' " +
                                   "AND LCase([Customer Name]) LIKE '%" + keyword + "%'";
                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPendingOrders.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Error: " + ex.Message);
            }
        }

        private void guna2Button14_Click(object sender, EventArgs e)
        {
            DateTime dateFrom = dateTimePicker3.Value.Date;
            DateTime dateTo = dateTimePicker2.Value.Date;

            if (dateFrom > dateTo)
            {
                MessageBox.Show("Date From cannot be greater than Date To!",
                    "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadSalesReport(dateFrom, dateTo);
        }

        private void LoadSalesReport(DateTime dateFrom, DateTime dateTo)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT [ProductName] AS [Product Name], [Quantity] AS [Qty], " +
                                   "[Price], [Discount], [Subtotal], [SaleDate] AS [Sale Date] " +
                                   "FROM [Sales] WHERE [SaleDate] IS NOT NULL " +
                                   "AND [SaleDate] >= #" + dateFrom.ToString("MM/dd/yyyy") + "# " +
                                   "AND [SaleDate] <= #" + dateTo.ToString("MM/dd/yyyy") + " 23:59:59# " +
                                   "ORDER BY [SaleDate] DESC";

                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    guna2DataGridView3.DataSource = dt;
                    guna2DataGridView3.ColumnHeadersVisible = true;
                    guna2DataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    guna2DataGridView3.RowHeadersVisible = false;
                    guna2DataGridView3.EnableHeadersVisualStyles = false;
                    guna2DataGridView3.ColumnHeadersHeight = 30;
                    guna2DataGridView3.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
                    guna2DataGridView3.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
                    guna2DataGridView3.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    guna2DataGridView3.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataGridViewColumn col in guna2DataGridView3.Columns)
                        {
                            if (col.Name == "Price" || col.Name == "Discount" || col.Name == "Subtotal")
                            {
                                col.DefaultCellStyle.Format = "₱#,##0.00";
                                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }
                            else if (col.Name == "Qty")
                                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            else
                                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                        }
                    }

                    string salesQuery = "SELECT SUM([Subtotal]) FROM [Sales] WHERE [SaleDate] IS NOT NULL " +
                                        "AND [SaleDate] >= #" + dateFrom.ToString("MM/dd/yyyy") + "# " +
                                        "AND [SaleDate] <= #" + dateTo.ToString("MM/dd/yyyy") + " 23:59:59#";
                    using (OleDbCommand cmd = new OleDbCommand(salesQuery, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        decimal total = (result == DBNull.Value || result == null) ? 0 : Convert.ToDecimal(result);
                        textBox1.Text = "₱" + total.ToString("N2");
                    }

                    string ordersQuery = "SELECT COUNT(*) FROM (SELECT DISTINCT [TransactionID] FROM [Sales] " +
                                         "WHERE [SaleDate] IS NOT NULL " +
                                         "AND [SaleDate] >= #" + dateFrom.ToString("MM/dd/yyyy") + "# " +
                                         "AND [SaleDate] <= #" + dateTo.ToString("MM/dd/yyyy") + " 23:59:59#) AS T";
                    using (OleDbCommand cmd = new OleDbCommand(ordersQuery, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        textBox2.Text = (result == DBNull.Value || result == null) ? "0" : result.ToString();
                    }
                    LoadReportChart(dateFrom, dateTo, conn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Report Error: " + ex.Message);
            }
        }

        private void LoadReportChart(DateTime dateFrom, DateTime dateTo, OleDbConnection conn)
        {
            try
            {
                chart1.Series.Clear();
                chart1.Titles.Clear();
                chart1.Legends.Clear();
                chart1.BackColor = Color.White;
                chart1.ChartAreas[0].BackColor = Color.White;
                chart1.ChartAreas[0].AxisX.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
                chart1.ChartAreas[0].AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
                var series = chart1.Series.Add("Sales");
                series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
                series.IsValueShownAsLabel = true;
                series.Label = "#VALX\n₱#VAL{#,##0.00}";
                series["PieLabelStyle"] = "Outside";
                series.LegendText = "#VALX";

                int daysDiff = (dateTo - dateFrom).Days;
                string groupQuery;

                if (daysDiff <= 31)
                    groupQuery = "SELECT Int(CDbl([SaleDate])) AS Period, SUM([Subtotal]) AS Total " +
                                 "FROM [Sales] WHERE [SaleDate] IS NOT NULL " +
                                 "AND [SaleDate] >= #" + dateFrom.ToString("MM/dd/yyyy") + "# " +
                                 "AND [SaleDate] <= #" + dateTo.ToString("MM/dd/yyyy") + " 23:59:59# " +
                                 "GROUP BY Int(CDbl([SaleDate])) ORDER BY Int(CDbl([SaleDate])) ASC";
                else if (daysDiff <= 365)
                    groupQuery = "SELECT Format([SaleDate], 'yyyy-mm') AS Period, SUM([Subtotal]) AS Total " +
                                 "FROM [Sales] WHERE [SaleDate] IS NOT NULL " +
                                 "AND [SaleDate] >= #" + dateFrom.ToString("MM/dd/yyyy") + "# " +
                                 "AND [SaleDate] <= #" + dateTo.ToString("MM/dd/yyyy") + " 23:59:59# " +
                                 "GROUP BY Format([SaleDate], 'yyyy-mm') ORDER BY Format([SaleDate], 'yyyy-mm') ASC";
                else
                    groupQuery = "SELECT Format([SaleDate], 'yyyy') AS Period, SUM([Subtotal]) AS Total " +
                                 "FROM [Sales] WHERE [SaleDate] IS NOT NULL " +
                                 "AND [SaleDate] >= #" + dateFrom.ToString("MM/dd/yyyy") + "# " +
                                 "AND [SaleDate] <= #" + dateTo.ToString("MM/dd/yyyy") + " 23:59:59# " +
                                 "GROUP BY Format([SaleDate], 'yyyy') ORDER BY Format([SaleDate], 'yyyy') ASC";

                bool hasData = false;
                using (OleDbCommand cmd = new OleDbCommand(groupQuery, conn))
                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        hasData = true;
                        string label = daysDiff <= 31
                            ? DateTime.FromOADate(Convert.ToDouble(reader["Period"])).ToString("MMM dd")
                            : reader["Period"].ToString();
                        series.Points.AddXY(label, Convert.ToDouble(reader["Total"]));
                    }
                }

                if (!hasData)
                {
                    MessageBox.Show("No sales data found for the selected date range.", "No Data",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                chart1.Titles.Add("Sales Report: " + dateFrom.ToString("MMM dd, yyyy") +
                                   " – " + dateTo.ToString("MMM dd, yyyy"));
                chart1.Titles[0].Font = new Font("Arial", 10, FontStyle.Bold);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Chart Error: " + ex.Message);
            }
        }

        private void dgvPendingOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                DataGridViewRow row = dgvPendingOrders.Rows[e.RowIndex];
                object idVal = row.Cells[0].Value;
                if (idVal == null || idVal == DBNull.Value) return;

                int transID = Convert.ToInt32(idVal);
                string customerName = "";
                string dateStr = "";
                decimal totalAmt = 0;

                foreach (DataGridViewColumn col in dgvPendingOrders.Columns)
                {
                    string colName = col.Name.ToLower().Replace(" ", "");
                    object val = row.Cells[col.Index].Value;
                    if (val == null || val == DBNull.Value) continue;

                    if (colName == "customername") customerName = val.ToString();
                    else if (colName == "date") dateStr = Convert.ToDateTime(val).ToShortDateString();
                    else if (colName == "totalamount") totalAmt = Convert.ToDecimal(val);
                }

                lblSelectedTransID.Text = "Transaction ID: " + transID;
                lblSelectedCustomer.Text = "Customer: " + customerName;
                lblSelectedDate.Text = "Date: " + dateStr;
                selectedTransactionID = transID;
                selectedTotalAmount = totalAmt;

                LoadOrderItems(transID);
                panelPaymentCashier.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void DebugSalesForTransaction(int transactionID)
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();
                DataTable schema = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Columns,
                    new object[] { null, null, "Sales", null });
                string cols = "=== SALES COLUMNS ===\n";
                foreach (DataRow row in schema.Rows)
                    cols += row["COLUMN_NAME"] + " | Type: " + row["DATA_TYPE"] + "\n";

                string allRows = "\n=== ALL TransactionID values in Sales ===\n";
                using (OleDbCommand cmd = new OleDbCommand("SELECT [TransactionID] FROM [Sales]", conn))
                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        allRows += "TransactionID = [" + reader[0] + "] | Type = " + reader[0].GetType().Name + "\n";
                }
                MessageBox.Show(cols + allRows + "\nYou clicked TransactionID: " + transactionID);
            }
        }

        private void label14_Click(object sender, EventArgs e) { }

        private void btnRemovePending_Click(object sender, EventArgs e)
        {
            if (dgvPendingOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a transaction to remove.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                object idVal = dgvPendingOrders.SelectedRows[0].Cells[0].Value;
                if (idVal == null || idVal == DBNull.Value)
                {
                    MessageBox.Show("Invalid transaction selected.");
                    return;
                }

                int transID = Convert.ToInt32(idVal);
                string customerName = "";
                foreach (DataGridViewColumn col in dgvPendingOrders.Columns)
                {
                    string colName = col.Name.ToLower().Replace(" ", "");
                    if (colName == "customername")
                    {
                        object val = dgvPendingOrders.SelectedRows[0].Cells[col.Index].Value;
                        if (val != null && val != DBNull.Value)
                            customerName = val.ToString();
                        break;
                    }
                }

                DialogResult confirm = MessageBox.Show(
                    $"Are you sure you want to remove Transaction ID {transID}" +
                    (string.IsNullOrEmpty(customerName) ? "" : $" ({customerName})") + "?\n\n" +
                    "This will also delete all related order items in Sales.",
                    "Confirm Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes) return;

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string deleteSales = "DELETE FROM [Sales] WHERE [TransactionID] = '" + transID.ToString() + "'";
                    using (OleDbCommand cmd = new OleDbCommand(deleteSales, conn))
                        cmd.ExecuteNonQuery();

                    string deleteTransaction = "DELETE FROM [Transaction] WHERE [Transaction ID] = ?";
                    using (OleDbCommand cmd = new OleDbCommand(deleteTransaction, conn))
                    {
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = transID;
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"Transaction ID {transID} has been removed successfully.",
                    "Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                panelPaymentCashier.Visible = false;
                DGVORDERITEMS.DataSource = null;
                lblSelectedTransID.Text = "Transaction ID: -";
                lblSelectedCustomer.Text = "Customer: -";
                lblSelectedDate.Text = "Date: -";
                lblSubtotalVal.Text = "₱0.00";
                lblDiscountVal.Text = "₱0.00";
                lblTotalVal.Text = "₱0.00";
                lblChangeVal.Text = "₱0.00";
                txtAmountPaid.Text = "";
                selectedTransactionID = 0;
                selectedTotalAmount = 0;
                LoadPendingTransactions();
                UpdateDash();
                UpdateDashboardTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Remove Error: " + ex.Message);
            }
        }

        private void btnCash_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;
            UpdatePaymentMethod("Cash"); }
        private void BtnGcash_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = true;
            UpdatePaymentMethod("Gcash"); }

        private void UpdatePaymentMethod(string method)
        {
            if (selectedTransactionID == 0)
            {
                MessageBox.Show("Please select a transaction first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE [Transaction] SET [Payment Method] = ? WHERE [Transaction ID] = ?";
                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.Add("?", OleDbType.VarChar).Value = method;
                        cmd.Parameters.Add("?", OleDbType.Integer).Value = selectedTransactionID;
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadPendingTransactions();
                foreach (DataGridViewRow row in dgvPendingOrders.Rows)
                {
                    if (row.Cells[0].Value != null && Convert.ToInt32(row.Cells[0].Value) == selectedTransactionID)
                    {
                        row.Selected = true;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Payment Method Error: " + ex.Message);
            }
        }

        private void LoadCategoryComboBox()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT DISTINCT [Category] FROM [Manage Products] " +
                                   "WHERE [Category] IS NOT NULL ORDER BY [Category]";
                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboBox1.SelectedIndexChanged -= comboBox1_SelectedIndexChanged;
                    comboBox2.SelectedIndexChanged -= comboBox2_SelectedIndexChanged;

                    comboBox1.Items.Clear();
                    comboBox1.Items.Add("All Categories");
                    foreach (DataRow row in dt.Rows)
                        comboBox1.Items.Add(row["Category"].ToString());
                    comboBox1.SelectedIndex = 0;

                    LoadSubCategoryComboBox("All Categories");

                    comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
                    comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message);
            }
        }

        private void LoadSubCategoryComboBox(string selectedCategory)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string query = (selectedCategory == "All Categories" || string.IsNullOrEmpty(selectedCategory))
                        ? "SELECT DISTINCT [SubCategory] FROM [Manage Products] WHERE [SubCategory] IS NOT NULL ORDER BY [SubCategory]"
                        : "SELECT DISTINCT [SubCategory] FROM [Manage Products] WHERE [Category] = '" + selectedCategory +
                          "' AND [SubCategory] IS NOT NULL ORDER BY [SubCategory]";

                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboBox2.SelectedIndexChanged -= comboBox2_SelectedIndexChanged;
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("All SubCategories");
                    foreach (DataRow row in dt.Rows)
                        comboBox2.Items.Add(row["SubCategory"].ToString());
                    comboBox2.SelectedIndex = 0;
                    comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading subcategories: " + ex.Message);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCategory = comboBox1.SelectedItem?.ToString();
            LoadSubCategoryComboBox(selectedCategory);
            FilterProductsByCategory(selectedCategory, "All SubCategories");
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCategory = comboBox1.SelectedItem?.ToString();
            string selectedSubCategory = comboBox2.SelectedItem?.ToString();
            FilterProductsByCategory(selectedCategory, selectedSubCategory);
        }

        private void FilterProductsByCategory(string category, string subCategory)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    string query = "SELECT ProductID, Product, Category, Price, Stock, Unit, " +
                                   "IIf(Stock <= 0, 'Out of Stock', IIf(Stock < 10, 'Low Stock', 'Good')) AS Status " +
                                   "FROM [Manage Products] WHERE 1=1";

                    if (category != "All Categories" && !string.IsNullOrEmpty(category))
                        query += " AND [Category] = '" + category + "'";
                    if (subCategory != "All SubCategories" && !string.IsNullOrEmpty(subCategory))
                        query += " AND [SubCategory] = '" + subCategory + "'";

                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    guna2DataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Filter Error: " + ex.Message);
            }
        }
    }
}