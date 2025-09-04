using MySql.Data.MySqlClient;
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
        Conexao con = new Conexao();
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

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            //Verificar os campos
            if (txtValorPedido.Text == "")
            {
                MessageBox.Show("Campo Obrigatório");

            }
            else if (txtValorOpcionais.Text == "")
            {
                MessageBox.Show("Campo Obrigatório");
            }
            else if (txtTotal.Text == "")
            {
                MessageBox.Show("Campo Obrigatório");
                txtTotal.Focus();
            }
            else
            {
                //Tratamento de erros
                try
                {
                    //Inserindo dados no banco de dados
                    string sql = "insert into tbPedido(tipoHamburguer,valorHamburguer,valorOpcao,valorTotal) values (@hamburguer,@vhamburguer,@vopcao,@total)";
                    MySqlCommand cmd = new MySqlCommand(sql, con.ConnectarBD());
                    cmd.Parameters.Add("@hamburguer", MySqlDbType.Text).Value = cmbOpcaoHam.Text;
                    cmd.Parameters.Add("@vhamburguer", MySqlDbType.Text).Value = txtValorPedido.Text;
                    cmd.Parameters.Add("@vopcao", MySqlDbType.Text).Value = txtValorOpcionais.Text;
                    cmd.Parameters.Add("@total", MySqlDbType.Text).Value = txtTotal.Text;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Dados cadastrados com Sucesso !!!");
                    cmbOpcaoHam.Text = "";
                    txtValorPedido.Text = "";
                    txtValorOpcionais.Text = "";
                    txtTotal.Text = "";
                    cmbOpcaoHam.Focus();
                    con.DesConnectarBD();

                }
                catch (Exception erro)
                {
                    MessageBox.Show(erro.Message);
                }
            }
        }
    }
}

