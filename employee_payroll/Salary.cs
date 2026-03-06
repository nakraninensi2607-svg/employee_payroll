using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace employee_payroll
{
    public partial class Salary : Form
    {
        OracleConnection con = new OracleConnection(
            "DATA SOURCE=localhost:1521/XE;USER ID=system;PASSWORD=Nensi");

        public Salary()
        {
            InitializeComponent();
        }

        private void Salary_Load(object sender, EventArgs e)
        {
            LoadEmployeeNames();

            // DataGridView Columns
            dataGridView1.ColumnCount = 5;
            dataGridView1.Columns[0].Name = "Employee Name";
            dataGridView1.Columns[1].Name = "Basic Salary";
            dataGridView1.Columns[2].Name = "Present Days";
            dataGridView1.Columns[3].Name = "Gross Salary";
            dataGridView1.Columns[4].Name = "Net Salary";
        }

        // 🔹 Load Employee Names From Regist Table
        private void LoadEmployeeNames()
        {
            try
            {
                con.Open();
                OracleDataAdapter da = new OracleDataAdapter(
                    "SELECT employee_name FROM regist", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbEmployee.DataSource = dt;
                cmbEmployee.DisplayMember = "employee_name";
                cmbEmployee.ValueMember = "employee_name"; // must exist in DataTable
                cmbEmployee.SelectedIndex = -1; // empty selection
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading employees: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        // 🔹 CALCULATE SALARY BUTTON

        // 🔹 SAVE SALARY BUTTON


        private void btnCalculate_Click(object sender, EventArgs e)
        {

            try
            {
                double basicSalary = Convert.ToDouble(txtBasicSalary.Text);
                double totalDays = Convert.ToDouble(txtTotalDays.Text);
                double presentDays = Convert.ToDouble(txtPresentDays.Text);
                double overtimeHours = Convert.ToDouble(txtOvertimeHours.Text);
                double overtimeRate = Convert.ToDouble(txtOvertimeRate.Text);
                double allowances = Convert.ToDouble(txtAllowances.Text);
                double deductions = Convert.ToDouble(txtDeductions.Text);

                double perDaySalary = basicSalary / totalDays;
                double presentSalary = perDaySalary * presentDays;
                double overtimeAmount = overtimeHours * overtimeRate;

                double grossSalary = presentSalary + overtimeAmount + allowances;
                double netSalary = grossSalary - deductions;

                txtGrossSalary.Text = grossSalary.ToString("0.00");
                txtNetSalary.Text = netSalary.ToString("0.00");
            }
            catch
            {
                MessageBox.Show("Please enter valid numbers");
            }
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (cmbEmployee.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an employee.");
                return;
            }

            try
            {
                con.Open();

                OracleCommand cmd = new OracleCommand(
                    "INSERT INTO salary " +
                    "(salary_id, employee_name, basic_salary, present_days, gross_salary, net_salary) " +
                    "VALUES (salary_seq.NEXTVAL, :emp, :basic, :present, :gross, :net)", con);
                // fatch the value
                cmd.Parameters.Add(":emp", OracleDbType.Varchar2).Value = cmbEmployee.Text;
                cmd.Parameters.Add(":basic", OracleDbType.Double).Value = Convert.ToDouble(txtBasicSalary.Text);
                cmd.Parameters.Add(":present", OracleDbType.Int32).Value = Convert.ToInt32(txtPresentDays.Text);
                cmd.Parameters.Add(":gross", OracleDbType.Double).Value = Convert.ToDouble(txtGrossSalary.Text);
                cmd.Parameters.Add(":net", OracleDbType.Double).Value = Convert.ToDouble(txtNetSalary.Text);

                cmd.ExecuteNonQuery();

                // Add to DataGridView
                dataGridView1.Rows.Add(
                    cmbEmployee.Text,
                    txtBasicSalary.Text,
                    txtPresentDays.Text,
                    txtGrossSalary.Text,
                    txtNetSalary.Text
                );

                MessageBox.Show("Salary Saved Successfully ✅");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving salary: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbEmployee.SelectedIndex = -1;
            txtBasicSalary.Clear();
            txtTotalDays.Clear();
            txtPresentDays.Clear();
            txtOvertimeHours.Clear();
            txtOvertimeRate.Clear();
            txtAllowances.Clear();
            txtDeductions.Clear();
            txtGrossSalary.Clear();
            txtNetSalary.Clear();
        }

        

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
