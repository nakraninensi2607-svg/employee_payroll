using Microsoft.VisualBasic.Logging;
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
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string conStr = "User Id=system;Password=Nensi;Data Source=localhost:1521/XE;";

                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = @"INSERT INTO Regist
                             (EMPLOYEE_NAME, BASIC_SALARY,  DEPARTMENT, CITY, AREA, ADDRESS, PASSWORD)
                             VALUES
                             (:name, :salary, :deptartment, :city, :area, :address, :pass)";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add("employee_name", txtName.Text);
                        cmd.Parameters.Add("basic_salary", Convert.ToDecimal(txtSalary.Text));
                        cmd.Parameters.Add("department", cmbDept.Text); // ComboBox
                        cmd.Parameters.Add("city", txtCity.Text);
                        cmd.Parameters.Add("area", txtArea.Text);
                        cmd.Parameters.Add("address", txtAddress.Text);
                        cmd.Parameters.Add("password", txtPassword.Text);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Registration Successful!");

                            // Open Login form automatically
                            logincs login = new logincs();
                            login.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Registration Failed!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbDept_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
          
            logincs loginForm = new logincs();
            loginForm.Show();
            this.Hide();
        }
    }
    }

