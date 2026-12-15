using System;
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
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            dgvCategories.DataSource = _service.GetCategories();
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
    }
}