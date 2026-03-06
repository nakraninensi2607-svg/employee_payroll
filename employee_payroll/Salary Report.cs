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
    public partial class Salary_Report : Form
    {

        string conStr = "User Id=system;Password=Nensi;Data Source=localhost:1521/XE;";
        public Salary_Report()
        {
            InitializeComponent();
        }

        private void Salary_Report_Load(object sender, EventArgs e)
        {
            LoadSalaryReport();
          ;

            if (!dataGridView1.Columns.Contains("btnEdit"))
            {
                DataGridViewButtonColumn editBtn = new DataGridViewButtonColumn();
                editBtn.Name = "btnEdit";
                editBtn.HeaderText = "Edit";
                editBtn.Text = "Edit";
                editBtn.UseColumnTextForButtonValue = true;
                dataGridView1.Columns.Add(editBtn);
            }

            if (!dataGridView1.Columns.Contains("btnDel"))
            {
                DataGridViewButtonColumn delBtn = new DataGridViewButtonColumn();
                delBtn.Name = "btnDel";
                delBtn.HeaderText = "Delete";
                delBtn.Text = "Delete";
                delBtn.UseColumnTextForButtonValue = true;
                dataGridView1.Columns.Add(delBtn);
            }
        }
        
        private void LoadSalaryReport()
        {
            try
            {
            

                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = "SELECT EMPLOYEE_NAME, BASIC_SALARY, PRESENT_DAYS, GROSS_SALARY, NET_SALARY FROM SALARY";

                    using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridView1.DataSource = dt; 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            Registration loginForm = new Registration();
            loginForm.Show();   // Login screen open
            this.Hide();        // Current form hide
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.RowIndex < 0) return;

            // EDIT
            if (dataGridView1.Columns[e.ColumnIndex].Name == "btnEdit")
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                string name = row.Cells["EMPLOYEE_NAME"].Value.ToString();
                string basic = row.Cells["BASIC_SALARY"].Value.ToString();
                string present = row.Cells["PRESENT_DAYS"].Value.ToString();
                string gross = row.Cells["GROSS_SALARY"].Value.ToString();
                string net = row.Cells["NET_SALARY"].Value.ToString();

                MessageBox.Show("Employee: " + name +
                                "\nBasic Salary: " + basic +
                                "\nPresent Days: " + present +
                                "\nGross Salary: " + gross +
                                "\nNet Salary: " + net);
            }

            // DELETE
            if (dataGridView1.Columns[e.ColumnIndex].Name == "btnDel")
            {
                if (MessageBox.Show("Delete this record?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    string empName = dataGridView1.Rows[e.RowIndex].Cells["EMPLOYEE_NAME"].Value.ToString();

                    using (OracleConnection con = new OracleConnection(conStr))
                    {
                        con.Open();

                        string q = "DELETE FROM SALARY WHERE EMPLOYEE_NAME = :name";

                        OracleCommand cmd = new OracleCommand(q, con);
                        cmd.Parameters.Add("name", empName);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Record Deleted");

                        LoadSalaryReport();
                    }
                }
            }
        }
    }
    }


