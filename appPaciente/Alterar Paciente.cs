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


namespace appPaciente
{
    public partial class Alterar_Paciente : Form
    {
        private MySqlConnection mCon;
        private MySqlDataAdapter mApater;
        private DataSet mDS;
        public Alterar_Paciente()
        {
            InitializeComponent();
            carregaCombo();
        }

        public void carregaCombo()
        {
            comboBox1.Items.Clear();
            mDS = new DataSet();
            mCon = new MySqlConnection("Persist Security Info=false;" + "server=127.0.0.1;database=bd_paciente;uid=root");
            mCon.Open();
            MySqlCommand SQL = new MySqlCommand("select pac_nome from tbl_paciente", mCon);
            MySqlDataReader MySqlDR = SQL.ExecuteReader();
            while (MySqlDR.Read())
            {
                comboBox1.Items.Add(MySqlDR["pac_nome"].ToString());
            }
            MySqlDR.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MySqlCommand SQL = new MySqlCommand("select * from tbl_paciente where pac_nome=@NomePesquisado", mCon);
            SQL.Parameters.AddWithValue("@NomePesquisado", comboBox1.Text);
            MySqlDataReader MySqlDR2 = SQL.ExecuteReader();
            MySqlDR2.Read();
            txtNome.Text = MySqlDR2["pac_nome"].ToString();
            txtTel.Text = MySqlDR2["pac_telefone"].ToString();
            txtRG.Text = MySqlDR2["pac_rg"].ToString();
            txtCPF.Text = MySqlDR2["pac_cpf"].ToString();
            groupBox1.Visible = true;
            MySqlDR2.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MySqlCommand SQL = new MySqlCommand(
"UPDATE tbl_paciente " +
"SET pac_nome = @nome, pac_rg = @rg, pac_cpf = @cpf, pac_telefone = @telefone " +
"WHERE pac_nome = @nomePesquisado", mCon);
            SQL.Parameters.AddWithValue("@NomePesquisado", comboBox1.Text);
            SQL.Parameters.AddWithValue("@nome", txtNome.Text);
            SQL.Parameters.AddWithValue("@rg", txtRG.Text);
            SQL.Parameters.AddWithValue("@cpf", txtCPF.Text);
            SQL.Parameters.AddWithValue("@telefone", txtTel.Text);

            SQL.ExecuteNonQuery();
            MessageBox.Show("Cadastro Alterado");
            comboBox1.Text = "";
            carregaCombo();
        }
    }
}
