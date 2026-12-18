using System;
using System.Drawing;
using System.Windows.Forms;
using WarehouseApp.Business;
using WarehouseApp.Entities;

namespace WarehouseApp.UI
{
    public partial class Form3 : Form
    {
        private readonly WarehouseService _service = new WarehouseService();

        public Form3()
        {
            InitializeComponent();
            dgvProducts.CellFormatting += DgvProducts_CellFormatting;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            cmbCategory.DataSource = _service.GetCategories();
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
            LoadProducts();
        }

        private void LoadProducts()
        {
            dgvProducts.DataSource = _service.GetProducts();
            if (dgvProducts.Columns["CategoryId"] != null) dgvProducts.Columns["CategoryId"].Visible = false;
            if (dgvProducts.Columns["DisplayText"] != null) dgvProducts.Columns["DisplayText"].Visible = false;
        }

        private void DgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;

            string colName = dgvProducts.Columns[e.ColumnIndex].Name;

            if (colName == "StockQuantity" && int.TryParse(e.Value.ToString(), out int qty))
            {
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (qty <= 10)
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                    e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                }
                else if (qty <= 25)
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);
                    e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                }
                else
                {
                    e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
                    e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
                }
            }
            else if (colName == "Price")
            {
                e.CellStyle.ForeColor = Color.FromArgb(14, 165, 233);
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
            else if (colName == "CategoryName")
            {
                e.CellStyle.BackColor = Color.FromArgb(241, 245, 249);
                e.CellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            }
            else if (colName == "Name")
            {
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtPrice.Text, out decimal price) || !int.TryParse(txtStock.Text, out int stock))
                {
                    MessageBox.Show("Qiymet ve stok sayini duzgun reqemle yazin.");
                    return;
                }

                _service.AddProduct(new Product
                {
                    CategoryId = (int)cmbCategory.SelectedValue,
                    Name = txtName.Text,
                    Barcode = txtBarcode.Text,
                    Price = price,
                    StockQuantity = stock
                });

                MessageBox.Show("Mehsul anbara elave edildi!");
                txtName.Clear();
                txtBarcode.Clear();
                txtPrice.Clear();
                txtStock.Text = "0";
                LoadProducts();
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