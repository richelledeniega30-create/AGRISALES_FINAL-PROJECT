namespace Sample
{
    partial class AddProductSupplier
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddProductSupplier));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            txtSupplierName = new TextBox();
            txtSupplierID = new TextBox();
            txtProductID = new TextBox();
            txtProductName = new TextBox();
            cmbCategory = new ComboBox();
            comboBox3 = new ComboBox();
            cmbUnit = new ComboBox();
            comboBoxType = new ComboBox();
            cmbAvailability = new ComboBox();
            numStock = new NumericUpDown();
            btnSave = new Guna.UI2.WinForms.Guna2Button();
            guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            labelSub = new Label();
            ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
            SuspendLayout();
            // 
            // guna2Panel1
            // 
            guna2Panel1.BackgroundImage = (Image)resources.GetObject("guna2Panel1.BackgroundImage");
            guna2Panel1.BackgroundImageLayout = ImageLayout.Stretch;
            guna2Panel1.CustomizableEdges = customizableEdges1;
            guna2Panel1.Dock = DockStyle.Left;
            guna2Panel1.Location = new Point(0, 0);
            guna2Panel1.Name = "guna2Panel1";
            guna2Panel1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2Panel1.Size = new Size(415, 642);
            guna2Panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(433, 27);
            label1.Name = "label1";
            label1.Size = new Size(145, 31);
            label1.TabIndex = 1;
            label1.Text = "Add Product";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(433, 201);
            label2.Name = "label2";
            label2.Size = new Size(96, 23);
            label2.TabIndex = 2;
            label2.Text = "Product ID:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(433, 153);
            label3.Name = "label3";
            label3.Size = new Size(98, 23);
            label3.TabIndex = 3;
            label3.Text = "Supplier ID:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(433, 244);
            label4.Name = "label4";
            label4.Size = new Size(125, 23);
            label4.TabIndex = 4;
            label4.Text = "Product Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(433, 288);
            label5.Name = "label5";
            label5.Size = new Size(85, 23);
            label5.TabIndex = 5;
            label5.Text = "Category:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(437, 380);
            label7.Name = "label7";
            label7.Size = new Size(46, 23);
            label7.TabIndex = 7;
            label7.Text = "Unit:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(437, 429);
            label8.Name = "label8";
            label8.Size = new Size(57, 23);
            label8.TabIndex = 8;
            label8.Text = "Stock:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(437, 473);
            label9.Name = "label9";
            label9.Size = new Size(117, 23);
            label9.TabIndex = 9;
            label9.Text = "Supplier Type:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(437, 519);
            label10.Name = "label10";
            label10.Size = new Size(149, 23);
            label10.TabIndex = 10;
            label10.Text = "Availability Status:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(433, 106);
            label11.Name = "label11";
            label11.Size = new Size(127, 23);
            label11.TabIndex = 11;
            label11.Text = "Supplier Name:";
            // 
            // txtSupplierName
            // 
            txtSupplierName.Location = new Point(566, 105);
            txtSupplierName.Name = "txtSupplierName";
            txtSupplierName.Size = new Size(211, 27);
            txtSupplierName.TabIndex = 12;
            // 
            // txtSupplierID
            // 
            txtSupplierID.Location = new Point(537, 153);
            txtSupplierID.Name = "txtSupplierID";
            txtSupplierID.Size = new Size(211, 27);
            txtSupplierID.TabIndex = 13;
            // 
            // txtProductID
            // 
            txtProductID.Location = new Point(537, 198);
            txtProductID.Name = "txtProductID";
            txtProductID.Size = new Size(211, 27);
            txtProductID.TabIndex = 14;
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(555, 244);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(211, 27);
            txtProductName.TabIndex = 15;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Vegetable", "Fruits", "Feeds", "Livestock Product", "Seeds", "Fertilizer", "Grains", "Aquaculture/Fishery" });
            cmbCategory.Location = new Point(524, 288);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(151, 28);
            cmbCategory.TabIndex = 16;
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Items.AddRange(new object[] { "Poultry", "Swine/Hog", "Gamefowl", "Aquatic", "Root Crops", "Leafy Greens", "Fruiting Vegetable", "Beans", "Bulb", "Cruciferous", "Meat ", "Dairy & Eggs", "Live Animals" });
            comboBox3.Location = new Point(553, 335);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(151, 28);
            comboBox3.TabIndex = 61;
            // 
            // cmbUnit
            // 
            cmbUnit.FormattingEnabled = true;
            cmbUnit.Items.AddRange(new object[] { "Pack", "Piece", "Kilo", "Sack", "Bottle" });
            cmbUnit.Location = new Point(489, 380);
            cmbUnit.Name = "cmbUnit";
            cmbUnit.Size = new Size(151, 28);
            cmbUnit.TabIndex = 18;
            // 
            // comboBoxType
            // 
            comboBoxType.FormattingEnabled = true;
            comboBoxType.Items.AddRange(new object[] { "Farmer", "Manufacturer" });
            comboBoxType.Location = new Point(560, 473);
            comboBoxType.Name = "comboBoxType";
            comboBoxType.Size = new Size(151, 28);
            comboBoxType.TabIndex = 19;
            // 
            // cmbAvailability
            // 
            cmbAvailability.FormattingEnabled = true;
            cmbAvailability.Items.AddRange(new object[] { "In Stock", "Low Stock", "Out of Stock" });
            cmbAvailability.Location = new Point(592, 519);
            cmbAvailability.Name = "cmbAvailability";
            cmbAvailability.Size = new Size(151, 28);
            cmbAvailability.TabIndex = 20;
            // 
            // numStock
            // 
            numStock.Location = new Point(500, 429);
            numStock.Name = "numStock";
            numStock.Size = new Size(150, 27);
            numStock.TabIndex = 21;
            // 
            // btnSave
            // 
            btnSave.BorderRadius = 10;
            btnSave.CustomizableEdges = customizableEdges3;
            btnSave.DisabledState.BorderColor = Color.DarkGray;
            btnSave.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSave.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSave.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSave.FillColor = Color.DarkSeaGreen;
            btnSave.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.Black;
            btnSave.Location = new Point(710, 581);
            btnSave.Name = "btnSave";
            btnSave.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnSave.Size = new Size(85, 36);
            btnSave.TabIndex = 22;
            btnSave.Text = "Save";
            // 
            // guna2Button2
            // 
            guna2Button2.BackColor = Color.Transparent;
            guna2Button2.BorderRadius = 10;
            guna2Button2.CustomizableEdges = customizableEdges5;
            guna2Button2.DisabledState.BorderColor = Color.DarkGray;
            guna2Button2.DisabledState.CustomBorderColor = Color.DarkGray;
            guna2Button2.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            guna2Button2.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            guna2Button2.FillColor = SystemColors.ActiveBorder;
            guna2Button2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2Button2.ForeColor = Color.Black;
            guna2Button2.Location = new Point(619, 581);
            guna2Button2.Name = "guna2Button2";
            guna2Button2.ShadowDecoration.CustomizableEdges = customizableEdges6;
            guna2Button2.Size = new Size(85, 36);
            guna2Button2.TabIndex = 23;
            guna2Button2.Text = "Cancel";
            // 
            // labelSub
            // 
            labelSub.AutoSize = true;
            labelSub.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSub.Location = new Point(433, 335);
            labelSub.Name = "labelSub";
            labelSub.Size = new Size(114, 23);
            labelSub.TabIndex = 60;
            labelSub.Text = "SubCategory:";
            // 
            // AddProductSupplier
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            ClientSize = new Size(802, 642);
            Controls.Add(labelSub);
            Controls.Add(guna2Button2);
            Controls.Add(btnSave);
            Controls.Add(numStock);
            Controls.Add(cmbAvailability);
            Controls.Add(comboBoxType);
            Controls.Add(cmbUnit);
            Controls.Add(comboBox3);
            Controls.Add(cmbCategory);
            Controls.Add(txtProductName);
            Controls.Add(txtProductID);
            Controls.Add(txtSupplierID);
            Controls.Add(txtSupplierName);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(guna2Panel1);
            Name = "AddProductSupplier";
            Text = "y6";
            Load += AddProductSupplier_Load;
            ((System.ComponentModel.ISupportInitialize)numStock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private TextBox txtSupplierName;
        private TextBox txtSupplierID;
        private TextBox txtProductID;
        private TextBox txtProductName;
        private ComboBox cmbCategory;
        // new SubCategory combobox field
        private ComboBox comboBox3;
        private ComboBox cmbUnit;
        private ComboBox comboBoxType;
        private ComboBox cmbAvailability;
        private NumericUpDown numStock;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        private Label labelSub;
    }
}