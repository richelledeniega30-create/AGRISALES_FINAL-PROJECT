namespace Sample
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnAdmin = new Button();
            imageList1 = new ImageList(components);
            btnCustomerAccess = new Button();
            btnExit = new Button();
            piclogo = new PictureBox();
            label1 = new Label();
            btnSupplier = new Button();
            ((System.ComponentModel.ISupportInitialize)piclogo).BeginInit();
            SuspendLayout();
            // 
            // btnAdmin
            // 
            btnAdmin.BackColor = Color.Gainsboro;
            btnAdmin.Font = new Font("Sitka Banner", 13.7999992F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdmin.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdmin.ImageKey = "Admin";
            btnAdmin.ImageList = imageList1;
            btnAdmin.Location = new Point(427, 357);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(258, 69);
            btnAdmin.TabIndex = 2;
            btnAdmin.Text = "Retailer Login";
            btnAdmin.UseVisualStyleBackColor = false;
            btnAdmin.Click += btnAdmin_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "Admin");
            imageList1.Images.SetKeyName(1, "Customers");
            imageList1.Images.SetKeyName(2, "Customer");
            imageList1.Images.SetKeyName(3, "Exit");
            imageList1.Images.SetKeyName(4, "supplier");
            // 
            // btnCustomerAccess
            // 
            btnCustomerAccess.BackColor = Color.Bisque;
            btnCustomerAccess.Font = new Font("Sitka Banner", 13.7999992F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCustomerAccess.ImageAlign = ContentAlignment.MiddleLeft;
            btnCustomerAccess.ImageKey = "Customers";
            btnCustomerAccess.ImageList = imageList1;
            btnCustomerAccess.Location = new Point(427, 432);
            btnCustomerAccess.Name = "btnCustomerAccess";
            btnCustomerAccess.Size = new Size(258, 77);
            btnCustomerAccess.TabIndex = 3;
            btnCustomerAccess.Text = "Customer Access";
            btnCustomerAccess.UseVisualStyleBackColor = false;
            btnCustomerAccess.Click += btnCustomerAccess_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.DarkSalmon;
            btnExit.Font = new Font("Sitka Banner Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ImageAlign = ContentAlignment.MiddleLeft;
            btnExit.ImageKey = "Exit";
            btnExit.ImageList = imageList1;
            btnExit.Location = new Point(427, 598);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(258, 69);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // piclogo
            // 
            piclogo.Anchor = AnchorStyles.None;
            piclogo.BackColor = Color.Transparent;
            piclogo.Image = (Image)resources.GetObject("piclogo.Image");
            piclogo.Location = new Point(459, 194);
            piclogo.Name = "piclogo";
            piclogo.Size = new Size(200, 157);
            piclogo.SizeMode = PictureBoxSizeMode.Zoom;
            piclogo.TabIndex = 5;
            piclogo.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Sitka Banner", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.LemonChiffon;
            label1.Location = new Point(112, 113);
            label1.Name = "label1";
            label1.Size = new Size(981, 58);
            label1.TabIndex = 6;
            label1.Text = "AgriSales: Farm Product Monitoring and Inventory System";
            // 
            // btnSupplier
            // 
            btnSupplier.BackColor = Color.SeaShell;
            btnSupplier.Font = new Font("Sitka Banner", 13.7999992F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSupplier.ImageAlign = ContentAlignment.MiddleLeft;
            btnSupplier.ImageKey = "supplier";
            btnSupplier.ImageList = imageList1;
            btnSupplier.Location = new Point(427, 515);
            btnSupplier.Name = "btnSupplier";
            btnSupplier.Size = new Size(258, 77);
            btnSupplier.TabIndex = 7;
            btnSupplier.Text = "Supplier Login";
            btnSupplier.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1105, 790);
            Controls.Add(btnSupplier);
            Controls.Add(label1);
            Controls.Add(piclogo);
            Controls.Add(btnExit);
            Controls.Add(btnCustomerAccess);
            Controls.Add(btnAdmin);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)piclogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnAdmin;
        private Button btnCustomerAccess;
        private Button btnExit;
        private ImageList imageList1;
        private PictureBox piclogo;
        private Label label1;
        private Button btnSupplier;
    }
}
