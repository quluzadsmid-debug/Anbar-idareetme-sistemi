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
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.dgvMovements = new System.Windows.Forms.DataGridView();
            this.lblProd = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblQty = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).BeginInit();
            this.SuspendLayout();

            this.lblProd.AutoSize = true;
            this.lblProd.Location = new System.Drawing.Point(20, 15);
            this.lblProd.Text = "Mehsul secin:";

            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.Location = new System.Drawing.Point(20, 35);
            this.cmbProduct.Size = new System.Drawing.Size(240, 21);

            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(275, 15);
            this.lblType.Text = "Emeliyyat novu:";

            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.Items.AddRange(new object[] { "Medaxil", "Mexaric" });
            this.cmbType.Location = new System.Drawing.Point(275, 35);
            this.cmbType.Size = new System.Drawing.Size(110, 21);

            this.lblQty.AutoSize = true;
            this.lblQty.Location = new System.Drawing.Point(400, 15);
            this.lblQty.Text = "Say:";

            this.txtQuantity.Location = new System.Drawing.Point(400, 35);
            this.txtQuantity.Size = new System.Drawing.Size(70, 20);

            this.lblNote.AutoSize = true;
            this.lblNote.Location = new System.Drawing.Point(485, 15);
            this.lblNote.Text = "Qeyd:";

            this.txtNote.Location = new System.Drawing.Point(485, 35);
            this.txtNote.Size = new System.Drawing.Size(150, 20);

            this.btnSave.Location = new System.Drawing.Point(650, 33);
            this.btnSave.Size = new System.Drawing.Size(110, 25);
            this.btnSave.Text = "Tesdiqle";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.dgvMovements.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMovements.Location = new System.Drawing.Point(20, 75);
            this.dgvMovements.ReadOnly = true;
            this.dgvMovements.Size = new System.Drawing.Size(740, 260);

            this.ClientSize = new System.Drawing.Size(780, 355);
            this.Controls.Add(this.lblProd);
            this.Controls.Add(this.cmbProduct);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.cmbType);
            this.Controls.Add(this.lblQty);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.txtNote);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dgvMovements);
            this.Name = "Form4";
            this.Text = "Anbar Hereketleri (Medaxil / Mexaric)";
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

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
    }
}