namespace WarehouseApp.UI
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.lblCat = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblBarcode = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.SuspendLayout();

            this.lblCat.AutoSize = true;
            this.lblCat.Location = new System.Drawing.Point(20, 15);
            this.lblCat.Text = "Kateqoriya:";

            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Location = new System.Drawing.Point(20, 35);
            this.cmbCategory.Size = new System.Drawing.Size(140, 21);

            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(175, 15);
            this.lblName.Text = "Mehsul Adi:";

            this.txtName.Location = new System.Drawing.Point(175, 35);
            this.txtName.Size = new System.Drawing.Size(150, 20);

            this.lblBarcode.AutoSize = true;
            this.lblBarcode.Location = new System.Drawing.Point(340, 15);
            this.lblBarcode.Text = "Barkod:";

            this.txtBarcode.Location = new System.Drawing.Point(340, 35);
            this.txtBarcode.Size = new System.Drawing.Size(100, 20);

            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(455, 15);
            this.lblPrice.Text = "Qiymet (AZN):";

            this.txtPrice.Location = new System.Drawing.Point(455, 35);
            this.txtPrice.Size = new System.Drawing.Size(80, 20);

            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(550, 15);
            this.lblStock.Text = "Ilkin Stok:";

            this.txtStock.Location = new System.Drawing.Point(550, 35);
            this.txtStock.Size = new System.Drawing.Size(70, 20);
            this.txtStock.Text = "0";

            this.btnAdd.Location = new System.Drawing.Point(635, 33);
            this.btnAdd.Size = new System.Drawing.Size(110, 25);
            this.btnAdd.Text = "Mehsul Yarat";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.Location = new System.Drawing.Point(20, 75);
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.Size = new System.Drawing.Size(725, 250);

            this.ClientSize = new System.Drawing.Size(765, 345);
            this.Controls.Add(this.lblCat);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblBarcode);
            this.Controls.Add(this.txtBarcode);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.txtStock);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvProducts);
            this.Name = "Form3";
            this.Text = "Mehsullar ve Anbar Qaligi";
            this.Load += new System.EventHandler(this.Form3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Label lblCat;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblBarcode;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblStock;
    }
}