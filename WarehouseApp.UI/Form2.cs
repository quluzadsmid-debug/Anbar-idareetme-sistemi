using System;
using System.Drawing;
using System.Windows.Forms;
using WarehouseApp.Business;

namespace WarehouseApp.UI
{
    public partial class Form2 : Form
    {
        private readonly WarehouseService _service = new WarehouseService();

        public Form2()
        {
            InitializeComponent();
            dgvCategories.CellFormatting += DgvCategories_CellFormatting;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            dgvCategories.DataSource = _service.GetCategories();
        }

        private void DgvCategories_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvCategories.Columns[e.ColumnIndex].Name;
            if (colName == "Id")
            {
                e.CellStyle.BackColor = Color.FromArgb(241, 245, 249);
                e.CellStyle.ForeColor = Color.FromArgb(100, 116, 139);
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else if (colName == "Name")
            {
                e.CellStyle.ForeColor = Color.FromArgb(37, 99, 235);
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _service.AddCategory(txtName.Text);
                MessageBox.Show("Kateqoriya elave edildi!");
                txtName.Clear();
                dgvCategories.DataSource = _service.GetCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}