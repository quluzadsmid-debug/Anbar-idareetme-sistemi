using System;
using System.Drawing;
using System.Windows.Forms;
using WarehouseApp.Business;
using WarehouseApp.Entities;

namespace WarehouseApp.UI
{
    public partial class Form4 : Form
    {
        private readonly WarehouseService _service = new WarehouseService();

        public Form4()
        {
            InitializeComponent();
            dgvMovements.CellFormatting += DgvMovements_CellFormatting;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            cmbType.SelectedIndex = 0;
            LoadData();
        }

        private void LoadData()
        {
            cmbProduct.DataSource = _service.GetProducts();
            cmbProduct.DisplayMember = "DisplayText";
            cmbProduct.ValueMember = "Id";

            dgvMovements.DataSource = _service.GetMovements();
            if (dgvMovements.Columns["ProductId"] != null) dgvMovements.Columns["ProductId"].Visible = false;
        }

        private void DgvMovements_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;

            string colName = dgvMovements.Columns[e.ColumnIndex].Name;

            if (colName == "MovementType")
            {
                string val = e.Value.ToString();
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (val == "Medaxil")
                {
                    e.CellStyle.BackColor = Color.FromArgb(220, 252, 231); // Yasil
                    e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
                }
                else if (val == "Mexaric")
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226); // Qirmizi
                    e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                }
            }
            else if (colName == "Quantity")
            {
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtQuantity.Text, out int qty))
                {
                    MessageBox.Show("Sayi duzgun reqemle daxil edin.");
                    return;
                }

                var selectedProduct = (Product)cmbProduct.SelectedItem;
                string type = cmbType.SelectedItem.ToString();

                _service.ProcessMovement(selectedProduct, type, qty, txtNote.Text);
                MessageBox.Show($"{type} emeliyyati ugurla icra olundu!");
                txtQuantity.Clear();
                txtNote.Clear();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xeta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}