using System;
using System.Drawing;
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
            dgvLowStock.CellFormatting += DgvLowStock_CellFormatting;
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

        private void DgvLowStock_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;

            string colName = dgvLowStock.Columns[e.ColumnIndex].Name;

            if (colName == "StockQuantity" && int.TryParse(e.Value.ToString(), out int qty))
            {
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (qty <= 10)
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226); // Aciq qirmizi
                    e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                }
                else if (qty <= 25)
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 243, 199); // Aciq narinci
                    e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                }
                else
                {
                    e.CellStyle.BackColor = Color.FromArgb(220, 252, 231); // Aciq yasil
                    e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
                }
            }
            else if (colName == "Price")
            {
                e.CellStyle.ForeColor = Color.FromArgb(37, 99, 235);
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
            else if (colName == "Name")
            {
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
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

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}