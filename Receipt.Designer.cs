namespace Sample
{
    partial class Receipt
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            lblRetailerName = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            flpOrderItems = new Label();
            lblDate = new Label();
            lblSubtotalVal = new Label();
            lblTotalVal = new Label();
            lblCashVal = new Label();
            lblChangeVal = new Label();
            btnPrint = new Guna.UI2.WinForms.Guna2Button();
            btnClose = new Guna.UI2.WinForms.Guna2Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // lblRetailerName
            // 
            lblRetailerName.AutoSize = true;
            lblRetailerName.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRetailerName.Location = new Point(12, 20);
            lblRetailerName.Name = "lblRetailerName";
            lblRetailerName.Size = new Size(197, 31);
            lblRetailerName.TabIndex = 0;
            lblRetailerName.Text = "Customer's Name";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(21, 148);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(488, 432);
            flowLayoutPanel1.TabIndex = 2;
            // 
            // flpOrderItems
            // 
            flpOrderItems.AutoSize = true;
            flpOrderItems.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            flpOrderItems.Location = new Point(21, 106);
            flpOrderItems.Name = "flpOrderItems";
            flpOrderItems.Size = new Size(118, 25);
            flpOrderItems.TabIndex = 3;
            flpOrderItems.Text = "Order Items:";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDate.Location = new Point(21, 64);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(50, 23);
            lblDate.TabIndex = 1;
            lblDate.Text = "Date:";
            // 
            // lblSubtotalVal
            // 
            lblSubtotalVal.AutoSize = true;
            lblSubtotalVal.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtotalVal.Location = new Point(377, 583);
            lblSubtotalVal.Name = "lblSubtotalVal";
            lblSubtotalVal.Size = new Size(19, 23);
            lblSubtotalVal.TabIndex = 4;
            lblSubtotalVal.Text = "0";
            // 
            // lblTotalVal
            // 
            lblTotalVal.AutoSize = true;
            lblTotalVal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalVal.Location = new Point(362, 609);
            lblTotalVal.Name = "lblTotalVal";
            lblTotalVal.Size = new Size(24, 28);
            lblTotalVal.TabIndex = 5;
            lblTotalVal.Text = "0";
            // 
            // lblCashVal
            // 
            lblCashVal.AutoSize = true;
            lblCashVal.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCashVal.Location = new Point(99, 591);
            lblCashVal.Name = "lblCashVal";
            lblCashVal.Size = new Size(19, 23);
            lblCashVal.TabIndex = 6;
            lblCashVal.Text = "0";
            lblCashVal.Click += lblCashVal_Click;
            // 
            // lblChangeVal
            // 
            lblChangeVal.AutoSize = true;
            lblChangeVal.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChangeVal.Location = new Point(124, 623);
            lblChangeVal.Name = "lblChangeVal";
            lblChangeVal.Size = new Size(19, 23);
            lblChangeVal.TabIndex = 7;
            lblChangeVal.Text = "0";
            // 
            // btnPrint
            // 
            btnPrint.BorderRadius = 10;
            btnPrint.CustomizableEdges = customizableEdges1;
            btnPrint.DisabledState.BorderColor = Color.DarkGray;
            btnPrint.DisabledState.CustomBorderColor = Color.DarkGray;
            btnPrint.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnPrint.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnPrint.FillColor = Color.SeaGreen;
            btnPrint.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(417, 650);
            btnPrint.Name = "btnPrint";
            btnPrint.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnPrint.Size = new Size(106, 32);
            btnPrint.TabIndex = 8;
            btnPrint.Text = "Print";
            btnPrint.Click += btnPrint_Click;
            // 
            // btnClose
            // 
            btnClose.BorderRadius = 10;
            btnClose.CustomizableEdges = customizableEdges3;
            btnClose.DisabledState.BorderColor = Color.DarkGray;
            btnClose.DisabledState.CustomBorderColor = Color.DarkGray;
            btnClose.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnClose.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnClose.FillColor = Color.Crimson;
            btnClose.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(305, 650);
            btnClose.Name = "btnClose";
            btnClose.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnClose.Size = new Size(106, 32);
            btnClose.TabIndex = 9;
            btnClose.Text = "Close";
            btnClose.Click += btnClose_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(40, 591);
            label1.Name = "label1";
            label1.Size = new Size(54, 25);
            label1.TabIndex = 10;
            label1.Text = "Cash:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(40, 621);
            label2.Name = "label2";
            label2.Size = new Size(78, 25);
            label2.TabIndex = 11;
            label2.Text = "Change:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(283, 581);
            label3.Name = "label3";
            label3.Size = new Size(88, 25);
            label3.TabIndex = 12;
            label3.Text = "SubTotal:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(283, 609);
            label4.Name = "label4";
            label4.Size = new Size(59, 25);
            label4.TabIndex = 13;
            label4.Text = "Total:";
            // 
            // Receipt
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(545, 694);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnClose);
            Controls.Add(btnPrint);
            Controls.Add(lblChangeVal);
            Controls.Add(lblCashVal);
            Controls.Add(lblTotalVal);
            Controls.Add(lblSubtotalVal);
            Controls.Add(flpOrderItems);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(lblDate);
            Controls.Add(lblRetailerName);
            Name = "Receipt";
            Text = "Receipt";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRetailerName;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label flpOrderItems;
        private Label lblDate;
        private Label lblSubtotalVal;
        private Label lblTotalVal;
        private Label lblCashVal;
        private Label lblChangeVal;
        private Guna.UI2.WinForms.Guna2Button btnPrint;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}