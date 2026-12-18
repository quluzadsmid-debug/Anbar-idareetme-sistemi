namespace WarehouseApp.UI
{
    partial class Form4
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
            this.lblHeader = new System.Windows.Forms.Label();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblProd = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.dgvMovements = new System.Windows.Forms.DataGridView();
            this.btnExit = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).BeginInit();
            this.SuspendLayout();

            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(880, 60);
            this.pnlHeader.Controls.Add(this.lblHeader);

            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(22, 17);
            this.lblHeader.Text = "ANBAR HEREKETLERI (MEDAXIL / MEXARIC)";

            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Location = new System.Drawing.Point(22, 78);
            this.pnlCard.Size = new System.Drawing.Size(836, 78);
            this.pnlCard.Controls.Add(this.lblProd);
            this.pnlCard.Controls.Add(this.cmbProduct);
            this.pnlCard.Controls.Add(this.lblType);
            this.pnlCard.Controls.Add(this.cmbType);
            this.pnlCard.Controls.Add(this.lblQty);
            this.pnlCard.Controls.Add(this.txtQuantity);
            this.pnlCard.Controls.Add(this.lblNote);
            this.pnlCard.Controls.Add(this.txtNote);
            this.pnlCard.Controls.Add(this.btnSave);

            this.lblProd.AutoSize = true;
            this.lblProd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProd.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblProd.Location = new System.Drawing.Point(14, 12);
            this.lblProd.Text = "Mehsul secin";
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbProduct.Location = new System.Drawing.Point(14, 34);
            this.cmbProduct.Size = new System.Drawing.Size(260, 25);

            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblType.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblType.Location = new System.Drawing.Point(288, 12);
            this.lblType.Text = "Emeliyyat novu";
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbType.Items.AddRange(new object[] { "Medaxil", "Mexaric" });
            this.cmbType.Location = new System.Drawing.Point(288, 34);
            this.cmbType.Size = new System.Drawing.Size(120, 25);

            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQty.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblQty.Location = new System.Drawing.Point(422, 12);
            this.lblQty.Text = "Say";
            this.txtQuantity.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtQuantity.Location = new System.Drawing.Point(422, 34);
            this.txtQuantity.Size = new System.Drawing.Size(80, 24);

            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNote.Location = new System.Drawing.Point(516, 12);
            this.lblNote.Text = "Qeyd";
            this.txtNote.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNote.Location = new System.Drawing.Point(516, 34);
            this.txtNote.Size = new System.Drawing.Size(175, 24);

            this.btnSave.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Location = new System.Drawing.Point(704, 30);
            this.btnSave.Size = new System.Drawing.Size(118, 32);
            this.btnSave.Text = "Tesdiqle";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            headerStyle.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            altCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);

            this.dgvMovements.AllowUserToAddRows = false;
            this.dgvMovements.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMovements.BackgroundColor = System.Drawing.Color.White;
            this.dgvMovements.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMovements.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvMovements.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvMovements.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvMovements.ColumnHeadersHeight = 36;
            this.dgvMovements.DefaultCellStyle = cellStyle;
            this.dgvMovements.AlternatingRowsDefaultCellStyle = altCellStyle;
            this.dgvMovements.EnableHeadersVisualStyles = false;
            this.dgvMovements.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvMovements.Location = new System.Drawing.Point(22, 174);
            this.dgvMovements.ReadOnly = true;
            this.dgvMovements.RowHeadersVisible = false;
            this.dgvMovements.RowTemplate.Height = 32;
            this.dgvMovements.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMovements.Size = new System.Drawing.Size(836, 265);

            this.btnExit.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.Location = new System.Drawing.Point(738, 454);
            this.btnExit.Size = new System.Drawing.Size(120, 34);
            this.btnExit.Text = "Cixis";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(880, 505);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.dgvMovements);
            this.Controls.Add(this.btnExit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Anbar Hereketleri (Medaxil / Mexaric)";
            this.Load += new System.EventHandler(this.Form4_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView dgvMovements;
        private System.Windows.Forms.Label lblProd;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Button btnExit;
    }
}