using System;
using System.Linq;
using System.Windows.Forms;
using WarehouseApp.Business;

namespace WarehouseApp.UI
{
    public partial class Form1 : Form
    {
        private readonly WarehouseService _service = new WarehouseService();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            var products = _service.GetProducts();
            int totalQty = products.Sum(p => p.StockQuantity);
            lblStats.Text = $"Umumi mehsul cesidi: {products.Count}  |  Anbardaki cemi say: {totalQty} eded";

            dgvLowStock.DataSource = products;
            if (dgvLowStock.Columns["CategoryId"] != null) dgvLowStock.Columns["CategoryId"].Visible = false;
            if (dgvLowStock.Columns["DisplayText"] != null) dgvLowStock.Columns["DisplayText"].Visible = false;
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            new Form2().ShowDialog();
            RefreshDashboard();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            new Form3().ShowDialog();
            RefreshDashboard();
        }

        private void btnMovements_Click(object sender, EventArgs e)
        {
            new Form4().ShowDialog();
            RefreshDashboard();
        }
    }
}