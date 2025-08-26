using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace appPaciente
{
    public partial class Inserir_Paciente : Form
    {
        private MySqlConnection mCon;
        private MySqlDataAdapter mApater;
        private DataSet mDS;
        public Inserir_Paciente()
        {
            InitializeComponent();
            mDS = new DataSet();
            mCon = new MySqlConnection("Persist Security Info=false;server=127.0.0.1;database=bd_paciente;uid=root");

            mCon.Open();
            exibe();
        }

        public void exibe()
        {
            if (mCon.State == ConnectionState.Open)
            {
                mDS.Clear();
                mApater = new MySqlDataAdapter("SELECT * FROM tbl_paciente", mCon);
                mApater.Fill(mDS, "dados");
                dataGridView1.DataSource = null;
                dataGridView1.Rows.Clear();
                dataGridView1.Columns.Clear();
                dataGridView1.Refresh();
                dataGridView1.DataSource = mDS;
                dataGridView1.DataMember = "dados";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MySqlCommand SQL = new MySqlCommand(
              "INSERT INTO tbl_paciente (pac_nome, pac_rg, pac_cpf, pac_telefone) " +
              "VALUES (@nome, @rg, @cpf, @telefone)", mCon);

            SQL.Parameters.AddWithValue("@nome", txtNome.Text);
            SQL.Parameters.AddWithValue("@rg", txtRG.Text);
            SQL.Parameters.AddWithValue("@cpf", txtCPF.Text);
            SQL.Parameters.AddWithValue("@telefone", txtTel.Text);



            SQL.ExecuteNonQuery();


            MessageBox.Show("Cadastro Realizado");
            exibe();
        }
    }
}
