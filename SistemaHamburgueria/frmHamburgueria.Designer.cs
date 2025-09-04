namespace SistemaHamburgueria
{
    partial class frmHamburgueria
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnNovo = new System.Windows.Forms.Button();
            this.cmbOpcaoHam = new System.Windows.Forms.ComboBox();
            this.lblPedido = new System.Windows.Forms.Label();
            this.lblOpcionais = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblPesquisar = new System.Windows.Forms.Label();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.dgvPedido = new System.Windows.Forms.DataGridView();
            this.chkQueijoSuico = new System.Windows.Forms.CheckBox();
            this.chkCostelaDesfiada = new System.Windows.Forms.CheckBox();
            this.chkFrangoDesfiado = new System.Windows.Forms.CheckBox();
            this.chkMolhoBarbecue = new System.Windows.Forms.CheckBox();
            this.grpOpcionais = new System.Windows.Forms.GroupBox();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.txtValorPedido = new System.Windows.Forms.TextBox();
            this.txtValorOpcionais = new System.Windows.Forms.TextBox();
            this.txtPesquisar = new System.Windows.Forms.TextBox();
            this.btnSair = new System.Windows.Forms.Button();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnSalvar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedido)).BeginInit();
            this.grpOpcionais.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnNovo
            // 
            this.btnNovo.Font = new System.Drawing.Font("Dubai", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNovo.Location = new System.Drawing.Point(264, 388);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(84, 37);
            this.btnNovo.TabIndex = 0;
            this.btnNovo.Text = "Novo";
            this.btnNovo.UseVisualStyleBackColor = true;
            this.btnNovo.Click += new System.EventHandler(this.btnNovo_Click);
            // 
            // cmbOpcaoHam
            // 
            this.cmbOpcaoHam.Font = new System.Drawing.Font("Dubai", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbOpcaoHam.FormattingEnabled = true;
            this.cmbOpcaoHam.Location = new System.Drawing.Point(12, 36);
            this.cmbOpcaoHam.Name = "cmbOpcaoHam";
            this.cmbOpcaoHam.Size = new System.Drawing.Size(221, 35);
            this.cmbOpcaoHam.TabIndex = 4;
            this.cmbOpcaoHam.Text = "OPÇÕES DE HAMBÚRGUER";
            this.cmbOpcaoHam.SelectedIndexChanged += new System.EventHandler(this.cmbOpcaoHam_SelectedIndexChanged);
            // 
            // lblPedido
            // 
            this.lblPedido.AutoSize = true;
            this.lblPedido.Font = new System.Drawing.Font("Dubai", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPedido.Location = new System.Drawing.Point(243, 9);
            this.lblPedido.Name = "lblPedido";
            this.lblPedido.Size = new System.Drawing.Size(124, 27);
            this.lblPedido.TabIndex = 5;
            this.lblPedido.Text = "Valor do pedido";
            // 
            // lblOpcionais
            // 
            this.lblOpcionais.AutoSize = true;
            this.lblOpcionais.Font = new System.Drawing.Font("Dubai", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOpcionais.Location = new System.Drawing.Point(415, 9);
            this.lblOpcionais.Name = "lblOpcionais";
            this.lblOpcionais.Size = new System.Drawing.Size(149, 27);
            this.lblOpcionais.TabIndex = 6;
            this.lblOpcionais.Text = "Valor dos opcionais";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Dubai", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(620, 9);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(105, 27);
            this.lblTotal.TabIndex = 7;
            this.lblTotal.Text = "Valor a pagar";
            // 
            // lblPesquisar
            // 
            this.lblPesquisar.AutoSize = true;
            this.lblPesquisar.Font = new System.Drawing.Font("Dubai", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPesquisar.Location = new System.Drawing.Point(509, 161);
            this.lblPesquisar.Name = "lblPesquisar";
            this.lblPesquisar.Size = new System.Drawing.Size(97, 27);
            this.lblPesquisar.TabIndex = 8;
            this.lblPesquisar.Text = "PESQUISAR";
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Font = new System.Drawing.Font("Dubai", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodigo.Location = new System.Drawing.Point(259, 161);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(60, 27);
            this.lblCodigo.TabIndex = 9;
            this.lblCodigo.Text = "Código";
            this.lblCodigo.Click += new System.EventHandler(this.label5_Click);
            // 
            // dgvPedido
            // 
            this.dgvPedido.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPedido.Location = new System.Drawing.Point(264, 232);
            this.dgvPedido.Name = "dgvPedido";
            this.dgvPedido.Size = new System.Drawing.Size(408, 150);
            this.dgvPedido.TabIndex = 10;
            // 
            // chkQueijoSuico
            // 
            this.chkQueijoSuico.AutoSize = true;
            this.chkQueijoSuico.Location = new System.Drawing.Point(6, 19);
            this.chkQueijoSuico.Name = "chkQueijoSuico";
            this.chkQueijoSuico.Size = new System.Drawing.Size(117, 31);
            this.chkQueijoSuico.TabIndex = 11;
            this.chkQueijoSuico.Text = "Queijo suiço";
            this.chkQueijoSuico.UseVisualStyleBackColor = true;
            // 
            // chkCostelaDesfiada
            // 
            this.chkCostelaDesfiada.AutoSize = true;
            this.chkCostelaDesfiada.Location = new System.Drawing.Point(6, 42);
            this.chkCostelaDesfiada.Name = "chkCostelaDesfiada";
            this.chkCostelaDesfiada.Size = new System.Drawing.Size(144, 31);
            this.chkCostelaDesfiada.TabIndex = 12;
            this.chkCostelaDesfiada.Text = "Costela desfiada";
            this.chkCostelaDesfiada.UseVisualStyleBackColor = true;
            // 
            // chkFrangoDesfiado
            // 
            this.chkFrangoDesfiado.AutoSize = true;
            this.chkFrangoDesfiado.Location = new System.Drawing.Point(6, 65);
            this.chkFrangoDesfiado.Name = "chkFrangoDesfiado";
            this.chkFrangoDesfiado.Size = new System.Drawing.Size(142, 31);
            this.chkFrangoDesfiado.TabIndex = 13;
            this.chkFrangoDesfiado.Text = "Frango desfiado";
            this.chkFrangoDesfiado.UseVisualStyleBackColor = true;
            // 
            // chkMolhoBarbecue
            // 
            this.chkMolhoBarbecue.AutoSize = true;
            this.chkMolhoBarbecue.Location = new System.Drawing.Point(6, 88);
            this.chkMolhoBarbecue.Name = "chkMolhoBarbecue";
            this.chkMolhoBarbecue.Size = new System.Drawing.Size(143, 31);
            this.chkMolhoBarbecue.TabIndex = 14;
            this.chkMolhoBarbecue.Text = "Molho barbecue";
            this.chkMolhoBarbecue.UseVisualStyleBackColor = true;
            // 
            // grpOpcionais
            // 
            this.grpOpcionais.Controls.Add(this.chkQueijoSuico);
            this.grpOpcionais.Controls.Add(this.chkMolhoBarbecue);
            this.grpOpcionais.Controls.Add(this.chkCostelaDesfiada);
            this.grpOpcionais.Controls.Add(this.chkFrangoDesfiado);
            this.grpOpcionais.Font = new System.Drawing.Font("Dubai", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpOpcionais.Location = new System.Drawing.Point(48, 232);
            this.grpOpcionais.Name = "grpOpcionais";
            this.grpOpcionais.Size = new System.Drawing.Size(200, 150);
            this.grpOpcionais.TabIndex = 15;
            this.grpOpcionais.TabStop = false;
            this.grpOpcionais.Text = "ESCOLHA OPCIONAIS";
            this.grpOpcionais.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new System.Drawing.Point(351, 165);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.ReadOnly = true;
            this.txtCodigo.Size = new System.Drawing.Size(100, 20);
            this.txtCodigo.TabIndex = 16;
            // 
            // txtTotal
            // 
            this.txtTotal.Location = new System.Drawing.Point(625, 51);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Size = new System.Drawing.Size(100, 20);
            this.txtTotal.TabIndex = 17;
            // 
            // txtValorPedido
            // 
            this.txtValorPedido.Location = new System.Drawing.Point(248, 51);
            this.txtValorPedido.Name = "txtValorPedido";
            this.txtValorPedido.Size = new System.Drawing.Size(119, 20);
            this.txtValorPedido.TabIndex = 18;
            // 
            // txtValorOpcionais
            // 
            this.txtValorOpcionais.Location = new System.Drawing.Point(420, 51);
            this.txtValorOpcionais.Name = "txtValorOpcionais";
            this.txtValorOpcionais.Size = new System.Drawing.Size(144, 20);
            this.txtValorOpcionais.TabIndex = 19;
            // 
            // txtPesquisar
            // 
            this.txtPesquisar.Location = new System.Drawing.Point(625, 165);
            this.txtPesquisar.Name = "txtPesquisar";
            this.txtPesquisar.Size = new System.Drawing.Size(121, 20);
            this.txtPesquisar.TabIndex = 20;
            this.txtPesquisar.TextChanged += new System.EventHandler(this.txtPesquisar_TextChanged);
            // 
            // btnSair
            // 
            this.btnSair.Font = new System.Drawing.Font("Dubai", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSair.Location = new System.Drawing.Point(588, 388);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(84, 37);
            this.btnSair.TabIndex = 21;
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // btnCalcular
            // 
            this.btnCalcular.Font = new System.Drawing.Font("Dubai", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcular.Location = new System.Drawing.Point(480, 388);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(84, 37);
            this.btnCalcular.TabIndex = 22;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnSalvar
            // 
            this.btnSalvar.Font = new System.Drawing.Font("Dubai", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalvar.Location = new System.Drawing.Point(367, 388);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(84, 37);
            this.btnSalvar.TabIndex = 23;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // frmHamburgueria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.RosyBrown;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.txtPesquisar);
            this.Controls.Add(this.txtValorOpcionais);
            this.Controls.Add(this.txtValorPedido);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.grpOpcionais);
            this.Controls.Add(this.dgvPedido);
            this.Controls.Add(this.lblCodigo);
            this.Controls.Add(this.lblPesquisar);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblOpcionais);
            this.Controls.Add(this.lblPedido);
            this.Controls.Add(this.cmbOpcaoHam);
            this.Controls.Add(this.btnNovo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmHamburgueria";
            this.Text = "frmHamburgueria";
            this.Load += new System.EventHandler(this.frmHamburgueria_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedido)).EndInit();
            this.grpOpcionais.ResumeLayout(false);
            this.grpOpcionais.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.ComboBox cmbOpcaoHam;
        private System.Windows.Forms.Label lblPedido;
        private System.Windows.Forms.Label lblOpcionais;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblPesquisar;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.DataGridView dgvPedido;
        private System.Windows.Forms.CheckBox chkQueijoSuico;
        private System.Windows.Forms.CheckBox chkCostelaDesfiada;
        private System.Windows.Forms.CheckBox chkFrangoDesfiado;
        private System.Windows.Forms.CheckBox chkMolhoBarbecue;
        private System.Windows.Forms.GroupBox grpOpcionais;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.TextBox txtValorPedido;
        private System.Windows.Forms.TextBox txtValorOpcionais;
        private System.Windows.Forms.TextBox txtPesquisar;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnSalvar;
    }
}