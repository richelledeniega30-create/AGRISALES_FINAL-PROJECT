namespace Sample
{
    partial class Receipt_Form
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
            txtReceipt = new RichTextBox();
            SuspendLayout();
            // 
            // txtReceipt
            // 
            txtReceipt.Location = new Point(41, 89);
            txtReceipt.Name = "txtReceipt";
            txtReceipt.ReadOnly = true;
            txtReceipt.Size = new Size(457, 374);
            txtReceipt.TabIndex = 0;
            txtReceipt.Text = "";
            // 
            // Receipt_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(652, 630);
            Controls.Add(txtReceipt);
            Name = "Receipt_Form";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Receipt_Form";
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox txtReceipt;
    }
}