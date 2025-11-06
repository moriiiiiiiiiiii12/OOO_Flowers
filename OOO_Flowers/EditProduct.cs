using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOO_Flowers
{
    public partial class EditProduct : Form
    {
        public EditProduct()
        {
            InitializeComponent();
        }

        private void btnAuthoriz_Click(object sender, EventArgs e)
        {
            Aurthoriz authoriz = new Aurthoriz();
            authoriz.Show();
            this.Hide();
        }

        private void EditProduct_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "flowersDataSet._Product_". При необходимости она может быть перемещена или удалена.
            this.product_TableAdapter.Fill(this.flowersDataSet._Product_);

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            this.productBindingSource.EndEdit();
            this.product_TableAdapter.Update(this.flowersDataSet._Product_);
        }
    }
}
