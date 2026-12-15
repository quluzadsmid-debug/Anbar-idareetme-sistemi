namespace WarehouseApp.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStats = new System.Windows.Forms.Label();
            this.btnCategories = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnMovements = new System.Windows.Forms.Button();
            this.dgvLowStock = new System.Windows.Forms.DataGridView();
            this.lblLowStock = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStock)).BeginInit();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(25, 20);
            this.lblTitle.Text = "ANBAR IDAREETME SISTEMI";

            this.lblStats.AutoSize = true;
            this.lblStats.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblStats.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblStats.Location = new System.Drawing.Point(25, 55);
            this.lblStats.Text = "Umumi mehsul cesidi: 0 | Anbardaki cemi say: 0";

            this.btnCategories.Location = new System.Drawing.Point(25, 95);
            this.btnCategories.Size = new System.Drawing.Size(180, 45);
            this.btnCategories.Text = "1. Kateqoriyalar";
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);

            this.btnProducts.Location = new System.Drawing.Point(225, 95);
            this.btnProducts.Size = new System.Drawing.Size(180, 45);
            this.btnProducts.Text = "2. Mehsullar (Anbar)";
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);

            this.btnMovements.Location = new System.Drawing.Point(425, 95);
            this.btnMovements.Size = new System.Drawing.Size(200, 45);
            this.btnMovements.Text = "3. Medaxil / Mexaric";
            this.btnMovements.Click += new System.EventHandler(this.btnMovements_Click);

            this.lblLowStock.AutoSize = true;
            this.lblLowStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblLowStock.Location = new System.Drawing.Point(25, 160);
            this.lblLowStock.Text = "Anbar Qaligi Xulasesi";

            this.dgvLowStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLowStock.Location = new System.Drawing.Point(25, 185);
            this.dgvLowStock.ReadOnly = true;
            this.dgvLowStock.Size = new System.Drawing.Size(600, 180);

            this.ClientSize = new System.Drawing.Size(650, 390);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblStats);
            this.Controls.Add(this.btnCategories);
            this.Controls.Add(this.btnProducts);
            this.Controls.Add(this.btnMovements);
            this.Controls.Add(this.lblLowStock);
            this.Controls.Add(this.dgvLowStock);
            this.Name = "Form1";
            this.Text = "Ana Sehife - Anbar Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStock)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Button btnCategories;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnMovements;
        private System.Windows.Forms.DataGridView dgvLowStock;
        private System.Windows.Forms.Label lblLowStock;
    }
}