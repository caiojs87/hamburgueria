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
            cmbOpcaoHam.Items.Add(" X-Burguer - R$ 30,00");
            cmbOpcaoHam.Items.Add(" X-Salada - R$ 20,00");
            cmbOpcaoHam.Items.Add(" X-Bacon - R$ 30,00");
            cmbOpcaoHam.Items.Add(" X Tudo - R$ 40,00");
            cmbOpcaoHam.Items.Add(" Cheeseburger Duplo - R$ 50,00");

        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            chkQueijoSuico.Checked = false;
            chkMolhoBarbecue.Checked = false;
            chkFrangoDesfiado.Checked = false;
            chkCostelaDesfiada.Checked = false;

            txtValorOpcionais.Clear();
            txtValorPedido.Clear();
            txtTotal.Clear();
            cmbOpcaoHam.SelectedIndex = 0;
        }
    }
}
