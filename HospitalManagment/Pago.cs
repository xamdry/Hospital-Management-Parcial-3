using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace HospitalManagment
{
    public partial class Pago : Form
    {
        public Pago()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-ANDRY;Initial Catalog=hospitaldb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("insert into paytab values(@trs,@metododepago,@pacientenombre,@total)", con);
            cmd.Parameters.AddWithValue("@TRS", int.Parse(textBox1.Text));
            cmd.Parameters.AddWithValue("@MetododePago", textBox2.Text);
            cmd.Parameters.AddWithValue("@PacienteNombre", textBox3.Text);
            cmd.Parameters.AddWithValue("@Total", textBox4.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Se Guardado el Registro Exitosamente");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-ANDRY;Initial Catalog=hospitaldb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from paytab", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MessageBox.Show("Se Anadio el Registro Exitosamente");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-ANDRY;Initial Catalog=hospitaldb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("update paytab set metododepago=@metododepago,pacientenombre=@pacientenombre,total=@total where trs=@trs", con);
            cmd.Parameters.AddWithValue("@TRS", int.Parse(textBox1.Text));
            cmd.Parameters.AddWithValue("@MetododePago", textBox2.Text);
            cmd.Parameters.AddWithValue("@PacienteNombre", textBox3.Text);
            cmd.Parameters.AddWithValue("@Total", textBox4.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Se actualizo el Registro Exitosamente");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-ANDRY;Initial Catalog=hospitaldb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("delete paytab where trs=@trs", con);
            cmd.Parameters.AddWithValue("@TRS", int.Parse(textBox1.Text));

            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Seguro deseas eliminar la base de datos?");
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-ANDRY;Initial Catalog=hospitaldb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from paytab", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void Pago_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-ANDRY;Initial Catalog=hospitaldb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("select * from paytab", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}
