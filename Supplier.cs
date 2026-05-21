using Microsoft.VisualBasic;
using System.Data;
using System.Data.OleDb;
using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Sample
{
    public partial class Supplier : Form
    {
        public int SupplierId { get; private set; }
        public string BusinessName { get; private set; } = string.Empty;
        public string SupplierType { get; private set; } = string.Empty;

        private readonly string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\richelle deniega\Documents\AGRISALES.mdb;";

        private DataGridView productsGrid;

        public Supplier()
        {
            InitializeComponent();

            try
            {
                WireSidebarButtons();
            }
            catch
            {
               
            }

            this.Load -= Supplier_Load;
            this.Load += Supplier_Load;
        }

        public Supplier(int supplierId, string businessName, string supplierType) : this()
        {
            SupplierId = supplierId;
            BusinessName = businessName ?? string.Empty;
            SupplierType = supplierType ?? string.Empty;
            this.Text = $"{BusinessName} - Supplier Dashboard";
        }

        private void ShowPanel(Control panel)
        {
            Control[] panels = new Control[] { pnlManageSuppliers, pnlProducts };

            foreach (var p in panels)
            {
                if (p == null) continue;

                bool isTarget = ReferenceEquals(p, panel);
                p.Visible = isTarget;

                if (isTarget)
                {
                    p.Dock = DockStyle.Fill;
                    p.BringToFront();
                }
            }

            this.Invalidate();
            this.Update();
            this.Refresh();

            if (ReferenceEquals(panel, pnlManageSuppliers))
            {
                LoadSuppliers();
            }
        }

        private void WireSidebarButtons()
        {
            try
            {
                if (guna2Button2 != null)
                {
                    guna2Button2.Click -= Guna2Button2_Click;
                    guna2Button2.Click += Guna2Button2_Click;
                }

                if (guna2Button3 != null)
                {
                    guna2Button3.Click -= Guna2Button3_Click;
                    guna2Button3.Click += Guna2Button3_Click;
                }

                if (guna2Button8 != null)
                {
                    guna2Button8.Click -= BtnLogout_Click;
                    guna2Button8.Click += BtnLogout_Click;
                }

                if (guna2Button12 != null)
                {
                    guna2Button12.Click -= AddProductButton_Click;
                    guna2Button12.Click += AddProductButton_Click;
                }

                if (guna2Button11 != null)
                {
                    guna2Button11.Click -= BtnEdit_Click;
                    guna2Button11.Click += BtnEdit_Click;
                }

                if (guna2Button9 != null)
                {
                    guna2Button9.Click -= BtnRemove_Click;
                    guna2Button9.Click += BtnRemove_Click;
                }

                if (btnRestock != null)
                {
                    btnRestock.Click -= BtnRestock_Click;
                    btnRestock.Click += BtnRestock_Click;
                }

                if (guna2DataGridView1 != null)
                {
                    guna2DataGridView1.CellDoubleClick -= Guna2DataGridView1_CellDoubleClick;
                    guna2DataGridView1.CellDoubleClick += Guna2DataGridView1_CellDoubleClick;
                }

                if (guna2TextBox3 != null)
                {
                    guna2TextBox3.TextChanged -= (s, e) => ApplySupplierFilter();
                    guna2TextBox3.TextChanged += (s, e) => ApplySupplierFilter();
                }

                if (comboBox1 != null)
                {
                    comboBox1.SelectedIndexChanged -= (s, e) => ApplySupplierFilter();
                    comboBox1.SelectedIndexChanged += (s, e) => ApplySupplierFilter();
                }

                if (guna2TextBox3 != null)
                {
                    guna2TextBox3.TextChanged -= (s, e) => ApplySupplierFilter();
                    guna2TextBox3.TextChanged += (s, e) => ApplySupplierFilter();
                }
                if (guna2TextBox1 != null)
                {
                    guna2TextBox1.TextChanged -= (s, e) => ApplyProductFilter();
                    guna2TextBox1.TextChanged += (s, e) => ApplyProductFilter();
                }

                if (comboBox2 != null)
                {
                    comboBox2.SelectedIndexChanged -= (s, e) => ApplyProductFilter();
                    comboBox2.SelectedIndexChanged += (s, e) => ApplyProductFilter();
                }

                if (comboBox3 != null)
                {
                    comboBox3.SelectedIndexChanged -= (s, e) => ApplyProductFilter();
                    comboBox3.SelectedIndexChanged += (s, e) => ApplyProductFilter();
                }
                if (comboBox1 != null && comboBox1.Items.Count == 0)
                {
                    comboBox1.Items.Add("All");
                    comboBox1.Items.Add("Manufacturer");
                    comboBox1.Items.Add("Farmer");
                    comboBox1.Text = "Supplier Type";
                }
            }
            catch
            {
                // safe no-op
            }
        }

        private void Guna2Button2_Click(object? s, EventArgs e) => ShowPanel(pnlManageSuppliers);
        private void Guna2Button3_Click(object? s, EventArgs e) => ShowPanel(pnlProducts);
        private DataTable _suppliersTable = new DataTable();

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void PopulateProductFilterCombos(DataTable dt)
        {
            try
            {
                string currentCategory = comboBox2?.Text ?? "";
                string currentSubCategory = comboBox3?.Text ?? "";

                if (comboBox2 != null)
                {
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("All");
                    foreach (DataRow row in dt.Rows)
                    {
                        string val = row["Category"]?.ToString() ?? "";
                        if (!string.IsNullOrWhiteSpace(val) && !comboBox2.Items.Contains(val))
                            comboBox2.Items.Add(val);
                    }
                    comboBox2.Text = comboBox2.Items.Contains(currentCategory) ? currentCategory : "All";
                }

                if (comboBox3 != null)
                {
                    comboBox3.Items.Clear();
                    comboBox3.Items.Add("All");
                    foreach (DataRow row in dt.Rows)
                    {
                        string val = row["SubCategory"]?.ToString() ?? "";
                        if (!string.IsNullOrWhiteSpace(val) && !comboBox3.Items.Contains(val))
                            comboBox3.Items.Add(val);
                    }
                    comboBox3.Text = comboBox3.Items.Contains(currentSubCategory) ? currentSubCategory : "All";
                }
            }
            catch { }
        }

        private void ApplyProductFilter()
        {
            try
            {
                if (productsGrid == null || productsGrid.DataSource is not DataTable dt) return;

                DataView dv = dt.DefaultView;

                string search = (guna2TextBox1?.Text ?? "").Replace("'", "''").Trim();
                string category = comboBox2?.Text?.Trim() ?? "";
                string subCategory = comboBox3?.Text?.Trim() ?? "";

                var filters = new System.Collections.Generic.List<string>();

                if (!string.IsNullOrEmpty(search))
                    filters.Add($"(ISNULL(ProductName, '') LIKE '%{search}%')");

                if (!string.IsNullOrEmpty(category) && category != "All")
                    filters.Add($"Category = '{category}'");

                if (!string.IsNullOrEmpty(subCategory) && subCategory != "All")
                    filters.Add($"SubCategory = '{subCategory}'");

                dv.RowFilter = filters.Count > 0 ? string.Join(" AND ", filters) : "";

                UpdateDashboardStatistics();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Product Filter Error: " + ex.Message);
            }
        }

        private void Supplier_Load(object? sender, EventArgs e)
        {
            try
            {
                if (pnlProducts != null)
                    ShowPanel(pnlProducts);
                else if (pnlManageSuppliers != null)
                    ShowPanel(pnlManageSuppliers);

                EnsureProductsGrid();

                if (productsGrid != null)
                {
                    productsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
                    productsGrid.ColumnHeadersHeight = 40;
                    productsGrid.RowTemplate.Height = 28;
                    productsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    productsGrid.MultiSelect = false;
                    productsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }

                if (comboBox2 != null) comboBox2.Visible = true;
                if (comboBox3 != null) comboBox3.Visible = true;

                LoadProducts();

                if (pnlManageSuppliers != null && pnlManageSuppliers.Visible)
                {
                    LoadSuppliers();
                }

                this.PerformLayout();
                productsGrid?.Refresh();
                guna2DataGridView1?.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing Supplier screen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnsureProductsGrid()
        {
            try
            {
                if (productsGrid != null) return;
                if (dgvProducts == null) return;

                productsGrid = new DataGridView
                {
                    Name = "productsGridRuntime",
                    Dock = DockStyle.Fill,
                    ReadOnly = false,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    BackgroundColor = System.Drawing.Color.White,
                    BorderStyle = BorderStyle.None,
                    AutoGenerateColumns = true
                };

                productsGrid.CellDoubleClick += ProductsGrid_CellDoubleClick;

                productsGrid.CellFormatting += ProductsGrid_CellFormatting;

                dgvProducts.Controls.Add(productsGrid);
                productsGrid.BringToFront();
            }
            catch { }
        }
        private void ProductsGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var grid = sender as DataGridView;
            if (grid == null) return;

            if (!grid.Columns.Contains("Stock")) return;
            int stockColIndex = grid.Columns["Stock"].Index;

            var stockCell = grid.Rows[e.RowIndex].Cells["Stock"];
            if (stockCell == null || stockCell.Value == null) return;

            if (!int.TryParse(stockCell.Value.ToString(), out int stockValue)) return;

            if (stockValue <= 0)
            {
                grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Red;
                grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
            }
            else if (stockValue <= 20)
            {
                grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Orange;
                grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
            }
            else
            {
                grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        private void ProductsGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OpenEditForSelectedRow();
            }
        }

        private DataGridView GetActiveGrid()
        {
            if (productsGrid != null && productsGrid.Parent != null && productsGrid.Visible) return productsGrid;
            if (guna2DataGridView1 != null && guna2DataGridView1.Parent != null && guna2DataGridView1.Visible) return guna2DataGridView1;
            return productsGrid ?? guna2DataGridView1;
        }

        private void AddProductButton_Click(object? sender, EventArgs e)
        {
            using (var addForm = new AddProductSupplier(SupplierId, BusinessName, SupplierType))
            {
                var dr = addForm.ShowDialog();

                if (dr == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void Guna2DataGridView1_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) OpenEditForSelectedRow();
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            OpenEditForSelectedRow();
        }

        private void OpenEditForSelectedRow()
        {
            var grid = GetActiveGrid();
            if (grid == null)
            {
                MessageBox.Show("Grid not available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to edit.", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = grid.SelectedRows[0];
            int pid;
            if (!int.TryParse(row.Cells["ProductID"]?.Value?.ToString(), out pid))
            {
                if (row.Cells.Count > 0 && !int.TryParse(row.Cells[0]?.Value?.ToString(), out pid))
                {
                    MessageBox.Show("Invalid Product selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            using (var editForm = new AddProductSupplier(SupplierId, BusinessName, SupplierType, pid))
            {
                var dr = editForm.ShowDialog();
                if (dr == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void BtnRemove_Click(object? sender, EventArgs e)
        {
            var grid = GetActiveGrid();
            if (grid == null)
            {
                MessageBox.Show("Grid not available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to remove.", "Remove", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = grid.SelectedRows[0];
            int pid;
            if (!int.TryParse(row.Cells["ProductID"]?.Value?.ToString(), out pid))
            {
                if (row.Cells.Count > 0 && !int.TryParse(row.Cells[0]?.Value?.ToString(), out pid))
                {
                    MessageBox.Show("Invalid Product selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            var confirm = MessageBox.Show("Are you sure you want to remove the selected product?", "Confirm Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    using (OleDbCommand cmd = new OleDbCommand("DELETE FROM [SupplierProduct] WHERE [ProductID] = ?", conn))
                    {
                        cmd.Parameters.AddWithValue("?", pid);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product removed.", "Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error removing product: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRestock_Click(object? sender, EventArgs e)
        {
            var grid = GetActiveGrid();
            if (grid == null)
            {
                MessageBox.Show("Grid not available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to restock.", "Restock", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = grid.SelectedRows[0];
            int pid;
            if (!int.TryParse(row.Cells["ProductID"]?.Value?.ToString(), out pid))
            {
                if (row.Cells.Count > 0 && !int.TryParse(row.Cells[0]?.Value?.ToString(), out pid))
                {
                    MessageBox.Show("Invalid Product selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string input = Interaction.InputBox("Enter quantity to add to stock (integer):", "Restock", "0");
            if (!int.TryParse(input, out int addQty) || addQty <= 0)
            {
                MessageBox.Show("Please enter a valid positive integer quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string q = "UPDATE [SupplierProduct] SET [Stock] = [Stock] + ?, [LastUpdate] = ? WHERE [ProductID] = ?";
                    using (OleDbCommand cmd = new OleDbCommand(q, conn))
                    {
                        var p1 = new OleDbParameter("?", OleDbType.Integer) { Value = addQty };
                        var p2 = new OleDbParameter("?", OleDbType.Date) { Value = DateTime.Now };
                        var p3 = new OleDbParameter("?", OleDbType.Integer) { Value = pid };

                        cmd.Parameters.Add(p1);
                        cmd.Parameters.Add(p2);
                        cmd.Parameters.Add(p3);

                        int affected = cmd.ExecuteNonQuery();
                        if (affected == 0)
                        {
                            MessageBox.Show("No rows updated. Verify the selected ProductID exists.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            int currentStock;
                            using (OleDbCommand stockCmd = new OleDbCommand(
                                "SELECT [Stock] FROM [SupplierProduct] WHERE [ProductID] = ?", conn))
                            {
                                stockCmd.Parameters.AddWithValue("?", pid);
                                currentStock = Convert.ToInt32(stockCmd.ExecuteScalar());
                            }
                            UpdateAvailabilityStatus(conn, pid, currentStock);
                        }
                    }
                }

                MessageBox.Show("Product restocked.", "Restock", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
            }
            catch (OleDbException ex)
            {
                MessageBox.Show("Error restocking product: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error restocking product: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                SyncAllAvailabilityStatuses();

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string q;
                    OleDbCommand cmd = conn.CreateCommand();

                    if (SupplierId > 0)
                    {
                        q = "SELECT [ProductID],[ProductName],[Category],[SubCategory],[Unit],[Stock],[LastUpdate],[SupplierType],[AvailabilityStatus],[SupplierName] FROM [SupplierProduct] WHERE [SupplierID] = ? ORDER BY [ProductID]";
                        cmd.CommandText = q;
                        cmd.Parameters.AddWithValue("?", SupplierId);
                    }
                    else
                    {
                        q = "SELECT [ProductID],[ProductName],[Category],[SubCategory],[Unit],[Stock],[LastUpdate],[SupplierType],[AvailabilityStatus],[SupplierName] FROM [SupplierProduct] ORDER BY [ProductID]";
                        cmd.CommandText = q;
                    }

                    using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (productsGrid != null)
                            productsGrid.DataSource = dt;

                        if (guna2DataGridView1 != null)
                            guna2DataGridView1.DataSource = dt.Copy();

                        Action<DataGridView> fixGrid = grid =>
                        {
                            if (grid == null) return;
                            if (grid.Columns.Contains("ProductID"))
                            {
                                grid.Columns["ProductID"].HeaderText = "Product ID";
                                grid.Columns["ProductID"].Width = 80;
                            }
                            if (grid.Columns.Contains("ProductName")) grid.Columns["ProductName"].HeaderText = "Name";
                            if (grid.Columns.Contains("Category")) grid.Columns["Category"].HeaderText = "Category";
                            if (grid.Columns.Contains("SubCategory")) grid.Columns["SubCategory"].HeaderText = "SubCategory";
                            if (grid.Columns.Contains("Unit")) grid.Columns["Unit"].HeaderText = "Unit";
                            if (grid.Columns.Contains("Stock")) grid.Columns["Stock"].HeaderText = "Stock";
                            if (grid.Columns.Contains("LastUpdate")) grid.Columns["LastUpdate"].HeaderText = "Last Update";
                            if (grid.Columns.Contains("AvailabilityStatus")) grid.Columns["AvailabilityStatus"].HeaderText = "Availability";

                            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                            grid.MultiSelect = false;
                            grid.RowTemplate.Height = 28;
                            try { grid.ColumnHeadersHeight = 40; } catch { }
                        };

                        fixGrid(productsGrid);
                        fixGrid(guna2DataGridView1);
                        UpdateDashboardStatistics();
                        PopulateProductFilterCombos(dt);
                        ApplyStockColorFormatting(productsGrid);
                        ApplyStockColorFormatting(guna2DataGridView1);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void UpdateAvailabilityStatus(OleDbConnection conn, int productId, int stock)
        {
            string status;
            if (stock <= 0)
                status = "Out of Stock";
            else if (stock <= 20)  
                status = "Low Stock";
            else
                status = "In Stock";

            string sql = "UPDATE [SupplierProduct] SET [AvailabilityStatus] = ? WHERE [ProductID] = ?";
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("?", status);
                cmd.Parameters.AddWithValue("?", productId);
                cmd.ExecuteNonQuery();
            }
        }

        private void SyncAllAvailabilityStatuses()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string fixNegative = "UPDATE [SupplierProduct] SET [Stock] = 0 WHERE [Stock] < 0";
                    using (OleDbCommand cmd = new OleDbCommand(fixNegative, conn))
                        cmd.ExecuteNonQuery();

                    string setOutOfStock = "UPDATE [SupplierProduct] SET [AvailabilityStatus] = 'Out of Stock' WHERE [Stock] = 0";
                    using (OleDbCommand cmd = new OleDbCommand(setOutOfStock, conn))
                        cmd.ExecuteNonQuery();

                    string setLowStock = "UPDATE [SupplierProduct] SET [AvailabilityStatus] = 'Low Stock' WHERE [Stock] >= 1 AND [Stock] <= 20";
                    using (OleDbCommand cmd = new OleDbCommand(setLowStock, conn))
                        cmd.ExecuteNonQuery();

                    string setInStock = "UPDATE [SupplierProduct] SET [AvailabilityStatus] = 'In Stock' WHERE [Stock] > 20";
                    using (OleDbCommand cmd = new OleDbCommand(setInStock, conn))
                        cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error syncing availability statuses: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSuppliers()
        {
            if (guna2DataGridView1 == null) return;

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string q = "SELECT [SupplierID],[UserID],[BusinessName],[SupplierType],[Category],[ContactPerson],[Phone],[Location] FROM [Supplier] ORDER BY [SupplierID]";
                    using (OleDbCommand cmd = new OleDbCommand(q, conn))
                    {
                        using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                        {
                            _suppliersTable = new DataTable();
                            da.Fill(_suppliersTable);

                            guna2DataGridView1.DataSource = _suppliersTable;

                            if (guna2DataGridView1.Columns.Contains("SupplierID"))
                            {
                                guna2DataGridView1.Columns["SupplierID"].HeaderText = "Supplier ID";
                                guna2DataGridView1.Columns["SupplierID"].Width = 80;
                            }
                            if (guna2DataGridView1.Columns.Contains("UserID"))
                                guna2DataGridView1.Columns["UserID"].HeaderText = "User ID";
                            if (guna2DataGridView1.Columns.Contains("BusinessName"))
                                guna2DataGridView1.Columns["BusinessName"].HeaderText = "Business Name";
                            if (guna2DataGridView1.Columns.Contains("SupplierType"))
                                guna2DataGridView1.Columns["SupplierType"].HeaderText = "Supplier Type";
                            if (guna2DataGridView1.Columns.Contains("Category"))
                                guna2DataGridView1.Columns["Category"].HeaderText = "Category";
                            if (guna2DataGridView1.Columns.Contains("ContactPerson"))
                                guna2DataGridView1.Columns["ContactPerson"].HeaderText = "Contact Person";
                            if (guna2DataGridView1.Columns.Contains("Phone"))
                                guna2DataGridView1.Columns["Phone"].HeaderText = "Phone";
                            if (guna2DataGridView1.Columns.Contains("Location"))
                                guna2DataGridView1.Columns["Location"].HeaderText = "Location";

                            guna2DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                            guna2DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                            guna2DataGridView1.MultiSelect = false;
                            try { guna2DataGridView1.ColumnHeadersHeight = 40; } catch { }
                            guna2DataGridView1.RowTemplate.Height = 28;
                        }
                    }
                }
                UpdateSupplierStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading suppliers: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateDashboardStatistics()
        {
            if (productsGrid == null) return;

            int totalProducts = 0;
            int lowStockCount = 0;
            int totalStockSum = 0;
            int lowStockThreshold = 20;

            foreach (DataGridViewRow row in productsGrid.Rows)
            {
                if (row.IsNewRow) continue;

                totalProducts++;

                if (row.Cells["Stock"].Value != null && int.TryParse(row.Cells["Stock"].Value.ToString(), out int stockValue))
                {
                    totalStockSum += Math.Max(0, stockValue);

                    if (stockValue < lowStockThreshold)
                    {
                        lowStockCount++;
                    }
                }
            }

            label21.Text = totalProducts.ToString();
            lblLowStockCount.Text = lowStockCount.ToString();
            lblTotalStockSum.Text = totalStockSum.ToString();
        }

        private void UpdateSupplierStatistics()
        {
            if (guna2DataGridView1 == null) return;

            int totalSuppliers = 0;
            int manufacturerCount = 0;
            int farmerCount = 0;

            foreach (DataGridViewRow row in guna2DataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                totalSuppliers++;

                if (row.Cells["SupplierType"].Value != null)
                {
                    string type = row.Cells["SupplierType"].Value.ToString();

                    if (type.Equals("Manufacturer", StringComparison.OrdinalIgnoreCase))
                        manufacturerCount++;
                    else if (type.Equals("Farmer", StringComparison.OrdinalIgnoreCase))
                        farmerCount++;
                }
            }

            lblTotalSuppliers.Text = totalSuppliers.ToString();
            lblManufacturers.Text = manufacturerCount.ToString();
            lblFarmers.Text = farmerCount.ToString();
        }

        private void ApplySupplierFilter()
        {
            try
            {
                if (_suppliersTable == null || _suppliersTable.Rows.Count == 0) return;

                if (guna2DataGridView1.DataSource != _suppliersTable)
                    guna2DataGridView1.DataSource = _suppliersTable;

                DataView dv = _suppliersTable.DefaultView;

                string searchText = (guna2TextBox3?.Text ?? "").Replace("'", "''").Trim();
                string selectedType = comboBox1?.Text?.Trim() ?? "";

                var filters = new System.Collections.Generic.List<string>();
                if (!string.IsNullOrEmpty(searchText))
                {
                    filters.Add(
                        $"(ISNULL(BusinessName, '')    LIKE '%{searchText}%' OR " +
                        $"ISNULL(SupplierType, '')     LIKE '%{searchText}%' OR " +
                        $"ISNULL(Category, '')         LIKE '%{searchText}%' OR " +
                        $"ISNULL(ContactPerson, '')    LIKE '%{searchText}%' OR " +
                        $"ISNULL(Phone, '')            LIKE '%{searchText}%' OR " +
                        $"ISNULL(Location, '')         LIKE '%{searchText}%')"
                    );
                }

                if (!string.IsNullOrEmpty(selectedType) &&
                    selectedType != "Supplier Type" &&
                    selectedType != "All")
                {
                    filters.Add($"SupplierType = '{selectedType.Replace("'", "''")}'");
                }

                dv.RowFilter = filters.Count > 0 ? string.Join(" AND ", filters) : "";

                UpdateSupplierStatistics();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Supplier Filter Error: " + ex.Message);
            }
        }
        private void ApplyStockColorFormatting(DataGridView grid)
        {
            if (grid == null) return;

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;

                var stockCell = row.Cells["Stock"];
                if (stockCell == null || stockCell.Value == null) continue;

                if (!int.TryParse(stockCell.Value.ToString(), out int stockValue)) continue;

                if (stockValue <= 0)
                {
                    row.DefaultCellStyle.BackColor = Color.Red;
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
                else if (stockValue <= 20)
                {
                    row.DefaultCellStyle.BackColor = Color.Orange;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }

        private void pnlManageSuppliers_Paint(object sender, PaintEventArgs e) { }

        private void label37_Click(object sender, EventArgs e) { }

        private void pnlReports_Paint(object sender, PaintEventArgs e) { }

        private void guna2Button2_Click_1(object sender, EventArgs e) { }
    }
}