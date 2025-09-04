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
            double valorHamburguer = 0, valorOpcao = 0, valorTotal = 0;


            if (cmbOpcaoHam.SelectedIndex == 0)
            {
                valorHamburguer = 30;
            }



            else if (cmbOpcaoHam.SelectedIndex == 1)
            {
                valorHamburguer = 20;
            }
            else if (cmbOpcaoHam.SelectedIndex == 2)
            {
                valorHamburguer = 30;
            }
            else if (cmbOpcaoHam.SelectedIndex == 3)
            {
                valorHamburguer = 40;
            }
            else if (cmbOpcaoHam.SelectedIndex == 4)
            {
                valorHamburguer = 50;
            }
            if (chkCostelaDesfiada.Checked == true)
            {
                valorOpcao = valorOpcao + 9;
            }
            if (chkFrangoDesfiado.Checked == true)
            {
                valorOpcao = valorOpcao + 6;
            }
            if (chkMolhoBarbecue.Checked == true)
            {
                valorOpcao = valorOpcao + 3;
            }
            if (chkQueijoSuico.Checked == true)
            {
                valorOpcao = valorOpcao + 7;
            }
            else
            {

            }
            valorTotal = valorHamburguer + valorOpcao;
            txtValorPedido.Text = Convert.ToString(valorHamburguer);
            txtValorOpcionais.Text = Convert.ToString(valorOpcao);
            txtTotal.Text = Convert.ToString(valorTotal);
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

        private void btnSair_Click(object sender, EventArgs e)
        {
            DialogResult sair = MessageBox.Show("Deseja sair?", "Sair", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (sair == DialogResult.No)
            {
                frmHamburgueria ped = new frmHamburgueria();
                ped.Show();
                this.Hide();

            }
            else
            {
                Application.Exit();
            }
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            if (txtPesquisar.Text != "")
            {
                try
                {
                    con.ConnectarBD();
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = "select * from tbPedido";
                    cmd.Connection = con.ConnectarBD();
                    MySqlDataAdapter da = new MySqlDataAdapter();
                    DataTable dt = new DataTable();
                    da.SelectCommand = cmd;
                    da.Fill(dt);
                    dgvPedido.DataSource = dt;
                    con.DesConnectarBD();
                }
                catch (Exception error)
                {
                    MessageBox.Show(error.Message);
                }


            }
            else
            {
                //DEIXA O DATAGRID LIMPO
                dgvPedido.DataSource = null;
            }

        }

        private void cmbOpcaoHam_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

