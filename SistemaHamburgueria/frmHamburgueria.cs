using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaHamburgueria
{
    public partial class frmHamburgueria : Form
    {
        public frmHamburgueria()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            cmbOpcaoHam.SelectedIndex = -1;
            txtValorPedido.Clear();
            txtValorOpcionais.Clear();
            chkCostelaDesfiada.Checked = false;
            chkFrangoDesfiado.Checked = false;
            chkMolhoBarbecue.Checked = false;
            chkQueijoSuico.Checked = false;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {

        }

        private void frmHamburgueria_Load(object sender, EventArgs e)
        {
            chkCostelaDesfiada.Checked = false;
            chkFrangoDesfiado.Checked = false;
            chkMolhoBarbecue.Checked = false;
            chkQueijoSuico.Checked = false;

            txtValorOpcionais.Clear();
            txtTotal.Clear();
            txtValorPedido.Clear();
            cmbOpcaoHam.SelectedIndex = 0;
        }
    }
}
