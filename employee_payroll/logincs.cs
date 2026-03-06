using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace employee_payroll
{
    public partial class logincs : Form
    {
        public logincs()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            OracleConnection con = new OracleConnection(
           "DATA SOURCE=localhost:1521/XE;USER ID=system;PASSWORD=Nensi");
            try
            {
                con.Open();

                OracleCommand cmd = new OracleCommand(
                "SELECT * FROM Regist WHERE employee_name=:name AND password=:pass", con);

                cmd.Parameters.Add(":name", txtName.Text);
                cmd.Parameters.Add(":password", txtPassword.Text);

                OracleDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    MessageBox.Show("Login Successful");

                    Form1 f = new Form1();
                    f.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();

            Form1 frm = new Form1();
            frm.ShowDialog();

            this.Show();
        }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Registration registration = new Registration();
            registration.Show();
            this.Hide();
        }
    }
}

