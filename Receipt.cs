using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Sample
{
    public partial class Receipt : Form
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\richelle deniega\Documents\AGRISALES.mdb;";

        private int _transactionID;
        private string _customerName;
        private string _date;
        private decimal _cash;
        private decimal _change;
        private decimal _subtotal;
        private decimal _total;
        private DataTable _orderItems;

        public Receipt(int transactionID, string customerName, string date, decimal cash, decimal change, decimal subtotal, decimal total)
        {
            InitializeComponent();

            Label lblStatus = new Label
            {
                Name = "lblStatus",
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Location = new Point(40, 10), 
                Text = ""
            };
            this.Controls.Add(lblStatus);
            lblStatus.BringToFront();

            _transactionID = transactionID;
            _customerName = customerName;
            _date = date;
            _cash = cash;
            _change = change;
            _subtotal = subtotal;
            _total = total;

            this.Load += Receipt_Load;
        }

        private void Receipt_Load(object sender, EventArgs e)
        {
            LoadReceiptData();
        }

        private void LoadReceiptData()
        {
            lblRetailerName.Text = _customerName;
            lblDate.Text = "Date: " + _date;
            lblSubtotalVal.Text = "₱" + _subtotal.ToString("N2");
            lblTotalVal.Text = "₱" + _total.ToString("N2");

            if (_cash > 0)
            {
                lblCashVal.Text = "₱" + _cash.ToString("N2");
                lblChangeVal.Text = "₱" + _change.ToString("N2");

                if (this.Controls.Find("lblStatus", true).Length > 0)
                {
                    var lbl = this.Controls.Find("lblStatus", true)[0];
                    lbl.Text = "✔ PAYMENT COMPLETED";
                    lbl.ForeColor = Color.Green;
                }
            }
            else
            {
                lblCashVal.Text = "Pending";
                lblChangeVal.Text = "Pending";

                if (this.Controls.Find("lblStatus", true).Length > 0)
                {
                    var lbl = this.Controls.Find("lblStatus", true)[0];
                    lbl.Text = "⏳ PENDING — Awaiting Payment";
                    lbl.ForeColor = Color.DarkOrange;
                }
            }

            LoadOrderItemsToFlowPanel();
        }

        private void LoadOrderItemsToFlowPanel()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();
                flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
                flowLayoutPanel1.WrapContents = false;
                flowLayoutPanel1.AutoScroll = true;

                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT [ProductName], [Quantity], [Unit], [Price], [Discount], [Subtotal] " +
                                   "FROM [Sales] WHERE [TransactionID] = '" + _transactionID.ToString() + "'";

                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    _orderItems = new DataTable();
                    da.Fill(_orderItems);
                }

                Panel headerRow = CreateItemRow("Product", "Qty", "Unit", "Price", "Disc.", "Subtotal", isHeader: true);
                flowLayoutPanel1.Controls.Add(headerRow);
                flowLayoutPanel1.Controls.Add(CreateDivider());

                if (_orderItems != null && _orderItems.Rows.Count > 0)
                {
                    foreach (DataRow row in _orderItems.Rows)
                    {
                        string product = row["ProductName"].ToString();
                        string qty = row["Quantity"].ToString();
                        string unit = row["Unit"].ToString();
                        string price = "₱" + Convert.ToDecimal(row["Price"]).ToString("N2");
                        string disc = "₱" + Convert.ToDecimal(row["Discount"]).ToString("N2");
                        string subtotal = "₱" + Convert.ToDecimal(row["Subtotal"]).ToString("N2");

                        Panel itemRow = CreateItemRow(product, qty, unit, price, disc, subtotal, isHeader: false);
                        flowLayoutPanel1.Controls.Add(itemRow);
                    }
                }
                else
                {
                    Label noItems = new Label
                    {
                        Text = "No items found.",
                        ForeColor = Color.Gray,
                        Font = new Font("Arial", 9, FontStyle.Italic),
                        AutoSize = true,
                        Padding = new Padding(5)
                    };
                    flowLayoutPanel1.Controls.Add(noItems);
                }

                flowLayoutPanel1.Controls.Add(CreateDivider());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Receipt Load Error: " + ex.Message);
            }
        }

        private Panel CreateItemRow(string col1, string col2, string col3, string col4, string col5, string col6, bool isHeader)
        {
            Panel row = new Panel
            {
                Width = flowLayoutPanel1.Width - 10,
                Height = 26,
                BackColor = isHeader ? Color.FromArgb(240, 240, 240) : Color.White
            };

            int[] widths = { 150, 40, 50, 75, 60, 75 };
            string[] texts = { col1, col2, col3, col4, col5, col6 };
            int xPos = 0;

            for (int i = 0; i < texts.Length; i++)
            {
                Label lbl = new Label
                {
                    Text = texts[i],
                    Width = widths[i],
                    Height = 24,
                    Left = xPos,
                    Top = 3,
                    Font = isHeader ? new Font("Arial", 8, FontStyle.Bold) : new Font("Arial", 8, FontStyle.Regular),
                    ForeColor = Color.Black,
                    TextAlign = i == 0 ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleRight
                };
                row.Controls.Add(lbl);
                xPos += widths[i];
            }

            return row;
        }

        private Panel CreateDivider()
        {
            return new Panel
            {
                Width = flowLayoutPanel1.Width - 10,
                Height = 2,
                BackColor = Color.DarkGray
            };
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += PrintReceiptPage;

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = pd;
            preview.Width = 800;
            preview.Height = 600;
            preview.ShowDialog();
        }

        private void PrintReceiptPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font fontTitle = new Font("Arial", 14, FontStyle.Bold);
            Font fontHeader = new Font("Arial", 9, FontStyle.Bold);
            Font fontNormal = new Font("Arial", 9, FontStyle.Regular);
            Font fontBold = new Font("Arial", 9, FontStyle.Bold);

            int x = 40;
            int y = 20;
            int lineHeight = 22;
            int pageWidth = 500;

            g.DrawString("AGRISALES", fontTitle, Brushes.Black, x, y);
            y += lineHeight + 4;

            g.DrawString("Customer Name: " + _customerName, fontHeader, Brushes.Black, x, y);
            y += lineHeight;
            g.DrawString("Date: " + _date, fontNormal, Brushes.Black, x, y);
            y += lineHeight;
            g.DrawString("Transaction ID: " + _transactionID, fontNormal, Brushes.Black, x, y);
            y += lineHeight;

            g.DrawLine(Pens.Black, x, y, x + pageWidth, y);
            y += 8;

            g.DrawString("Product", fontHeader, Brushes.Black, x, y);
            g.DrawString("Qty", fontHeader, Brushes.Black, x + 190, y);
            g.DrawString("Unit", fontHeader, Brushes.Black, x + 240, y);
            g.DrawString("Price", fontHeader, Brushes.Black, x + 295, y);
            g.DrawString("Disc.", fontHeader, Brushes.Black, x + 370, y);
            g.DrawString("Subtotal", fontHeader, Brushes.Black, x + 430, y);
            y += lineHeight;

            g.DrawLine(Pens.Black, x, y, x + pageWidth, y);
            y += 6;

            if (_orderItems != null)
            {
                foreach (DataRow row in _orderItems.Rows)
                {
                    string product = row["ProductName"].ToString();
                    string qty = row["Quantity"].ToString();
                    string unit = row["Unit"].ToString();
                    string price = "₱" + Convert.ToDecimal(row["Price"]).ToString("N2");
                    string disc = "₱" + Convert.ToDecimal(row["Discount"]).ToString("N2");
                    string subtotal = "₱" + Convert.ToDecimal(row["Subtotal"]).ToString("N2");

                    g.DrawString(product, fontNormal, Brushes.Black, x, y);
                    g.DrawString(qty, fontNormal, Brushes.Black, x + 190, y);
                    g.DrawString(unit, fontNormal, Brushes.Black, x + 240, y);
                    g.DrawString(price, fontNormal, Brushes.Black, x + 295, y);
                    g.DrawString(disc, fontNormal, Brushes.Black, x + 370, y);
                    g.DrawString(subtotal, fontNormal, Brushes.Black, x + 430, y);
                    y += lineHeight;
                }
            }

            g.DrawLine(Pens.Black, x, y, x + pageWidth, y);
            y += 8;

            g.DrawString("SubTotal:", fontBold, Brushes.Black, x + 370, y);
            g.DrawString("₱" + _subtotal.ToString("N2"), fontNormal, Brushes.Black, x + 430, y);
            y += lineHeight;

            g.DrawString("Total:", fontBold, Brushes.Black, x + 370, y);
            g.DrawString("₱" + _total.ToString("N2"), fontBold, Brushes.Black, x + 430, y);
            y += lineHeight;

            g.DrawString("Cash:", fontBold, Brushes.Black, x + 370, y);
            g.DrawString("₱" + _cash.ToString("N2"), fontNormal, Brushes.Black, x + 430, y);
            y += lineHeight;

            g.DrawString("Change:", fontBold, Brushes.Black, x + 370, y);
            g.DrawString("₱" + _change.ToString("N2"), fontNormal, Brushes.Black, x + 430, y);
            y += lineHeight + 10;

            g.DrawLine(Pens.Black, x, y, x + pageWidth, y);
            y += 8;
            g.DrawString("Thank you for your purchase!", fontNormal, Brushes.Black, x + 130, y);
        }

        private void lblCashVal_Click(object sender, EventArgs e) { }
    }
}