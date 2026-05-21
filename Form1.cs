using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sample
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnSupplier.Click += btnSupplier_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CenterMyControls();
        }

        private void CenterMyControls()
        {
            int formWidth = this.ClientSize.Width;

            CenterControl(label1, formWidth);
            CenterControl(piclogo, formWidth);
            CenterControl(btnAdmin, formWidth);
            CenterControl(btnCustomerAccess, formWidth);
            CenterControl(btnExit, formWidth);
            CenterControl(btnSupplier, formWidth);
        }

        private void CenterControl(Control ctrl, int referenceWidth)
        {
            ctrl.Left = (referenceWidth - ctrl.Width) / 2;
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            ADMIN adminForm = new ADMIN();
            adminForm.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnCustomerAccess_Click(object sender, EventArgs e)
        {
            Customer_Access loginForm = new Customer_Access();
            loginForm.Show();
            this.Hide();
        }

        private void btnSupplier_Click(object sender, EventArgs e)
        {
            Supplier_Access supplierForm = new Supplier_Access();
            supplierForm.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}