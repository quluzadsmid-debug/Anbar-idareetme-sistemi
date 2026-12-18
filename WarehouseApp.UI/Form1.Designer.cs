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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altCellStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlStatsCard = new System.Windows.Forms.Panel();
            this.lblStats = new System.Windows.Forms.Label();
            this.btnCategories = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnMovements = new System.Windows.Forms.Button();
            this.lblLowStock = new System.Windows.Forms.Label();
            this.dgvLowStock = new System.Windows.Forms.DataGridView();
            this.btnExit = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlStatsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStock)).BeginInit();
            this.SuspendLayout();

            // Header Panel
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(820, 78);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(24, 14);
            this.lblTitle.Text = "ANBAR IDAREETME SISTEMI";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSubtitle.Location = new System.Drawing.Point(27, 46);
            this.lblSubtitle.Text = "Esas Idareetme Paneli";

            // Stats Card
            this.pnlStatsCard.BackColor = System.Drawing.Color.White;
            this.pnlStatsCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStatsCard.Location = new System.Drawing.Point(26, 98);
            this.pnlStatsCard.Size = new System.Drawing.Size(768, 52);
            this.pnlStatsCard.Controls.Add(this.lblStats);

            this.lblStats.AutoSize = true;
            this.lblStats.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStats.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblStats.Location = new System.Drawing.Point(18, 15);
            this.lblStats.Text = "Umumi mehsul cesidi: 0  |  Anbardaki cemi say: 0 eded";

            // Buttons
            this.btnCategories.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnCategories.FlatAppearance.BorderSize = 0;
            this.btnCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategories.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnCategories.ForeColor = System.Drawing.Color.White;
            this.btnCategories.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCategories.Location = new System.Drawing.Point(26, 168);
            this.btnCategories.Size = new System.Drawing.Size(242, 48);
            this.btnCategories.Text = "Kateqoriyalar";
            this.btnCategories.UseVisualStyleBackColor = false;
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);

            this.btnProducts.BackColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.btnProducts.FlatAppearance.BorderSize = 0;
            this.btnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProducts.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnProducts.ForeColor = System.Drawing.Color.White;
            this.btnProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProducts.Location = new System.Drawing.Point(289, 168);
            this.btnProducts.Size = new System.Drawing.Size(242, 48);
            this.btnProducts.Text = "Mehsullar (Anbar)";
            this.btnProducts.UseVisualStyleBackColor = false;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);

            this.btnMovements.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.btnMovements.FlatAppearance.BorderSize = 0;
            this.btnMovements.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMovements.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnMovements.ForeColor = System.Drawing.Color.White;
            this.btnMovements.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMovements.Location = new System.Drawing.Point(552, 168);
            this.btnMovements.Size = new System.Drawing.Size(242, 48);
            this.btnMovements.Text = "Medaxil / Mexaric";
            this.btnMovements.UseVisualStyleBackColor = false;
            this.btnMovements.Click += new System.EventHandler(this.btnMovements_Click);

            // Grid Title
            this.lblLowStock.AutoSize = true;
            this.lblLowStock.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLowStock.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblLowStock.Location = new System.Drawing.Point(26, 234);
            this.lblLowStock.Text = "Anbar Qaligi Xulasesi";

            // Modern DataGridView
            headerStyle.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            altCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);

            this.dgvLowStock.AllowUserToAddRows = false;
            this.dgvLowStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLowStock.BackgroundColor = System.Drawing.Color.White;
            this.dgvLowStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLowStock.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvLowStock.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvLowStock.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvLowStock.ColumnHeadersHeight = 36;
            this.dgvLowStock.DefaultCellStyle = cellStyle;
            this.dgvLowStock.AlternatingRowsDefaultCellStyle = altCellStyle;
            this.dgvLowStock.EnableHeadersVisualStyles = false;
            this.dgvLowStock.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvLowStock.Location = new System.Drawing.Point(26, 260);
            this.dgvLowStock.ReadOnly = true;
            this.dgvLowStock.RowHeadersVisible = false;
            this.dgvLowStock.RowTemplate.Height = 32;
            this.dgvLowStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLowStock.Size = new System.Drawing.Size(768, 235);

            // Exit Button
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(239, 68, 68);
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.Location = new System.Drawing.Point(674, 510);
            this.btnExit.Size = new System.Drawing.Size(120, 36);
            this.btnExit.Text = "Cixis";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // Form1
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(820, 565);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlStatsCard);
            this.Controls.Add(this.btnCategories);
            this.Controls.Add(this.btnProducts);
            this.Controls.Add(this.btnMovements);
            this.Controls.Add(this.lblLowStock);
            this.Controls.Add(this.dgvLowStock);
            this.Controls.Add(this.btnExit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ana Sehife - Anbar Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlStatsCard.ResumeLayout(false);
            this.pnlStatsCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStock)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlStatsCard;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Button btnCategories;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnMovements;
        private System.Windows.Forms.DataGridView dgvLowStock;
        private System.Windows.Forms.Label lblLowStock;
        private System.Windows.Forms.Button btnExit;
    }
}