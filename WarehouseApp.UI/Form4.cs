using System;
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
    }
}