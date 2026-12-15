using System;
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
    }
}