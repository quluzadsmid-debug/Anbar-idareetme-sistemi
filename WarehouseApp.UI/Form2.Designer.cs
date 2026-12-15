namespace WarehouseApp.UI
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dgvCategories = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
            this.SuspendLayout();

            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(20, 15);
            this.lblName.Text = "Yeni Kateqoriya Adi:";

            this.txtName.Location = new System.Drawing.Point(20, 35);
            this.txtName.Size = new System.Drawing.Size(220, 20);

            this.btnAdd.Location = new System.Drawing.Point(255, 33);
            this.btnAdd.Size = new System.Drawing.Size(110, 25);
            this.btnAdd.Text = "Elave Et";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.dgvCategories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategories.Location = new System.Drawing.Point(20, 75);
            this.dgvCategories.ReadOnly = true;
            this.dgvCategories.Size = new System.Drawing.Size(345, 200);

            this.ClientSize = new System.Drawing.Size(385, 295);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvCategories);
            this.Name = "Form2";
            this.Text = "Kateqoriyalar";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dgvCategories;
    }
}