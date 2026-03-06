using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace employee_payroll
{
    public partial class Attendence : Form
    {
        OracleConnection con = new OracleConnection(
            "DATA SOURCE=localhost:1521/XE;USER ID=system;PASSWORD=Nensi");

        public Attendence()
        {
            InitializeComponent();
            LoadMonths();
            LoadEmployeeNames();
        }

        private void LoadMonths()
        {
            cmbMonth.Items.Clear();
            string[] months = { "January","February","March","April","May","June",
                                "July","August","September","October","November","December" };
            cmbMonth.Items.AddRange(months);
            cmbMonth.SelectedIndex = 0;
        }

        private void LoadEmployeeNames()
        {
            try
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("SELECT employee_name FROM Regist", con);
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbEmpName.DataSource = dt;
                cmbEmpName.DisplayMember = "employee_name";
                cmbEmpName.ValueMember = "employee_name";
                cmbEmpName.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void txtWorkingDays_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtPresentDays_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtOvertime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbEmpName.SelectedIndex == -1 || string.IsNullOrEmpty(txtWorkingDays.Text))
            {
                MessageBox.Show("Select employee and enter working days");
                return;
            }

            try
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "INSERT INTO days(employee_id, employee_name, month, working_days, present_days, overtime) " +
                    "VALUES(atten_seq.NEXTVAL, :name, :month, :work, :present, :ot)", con);

                cmd.Parameters.Add(":name", cmbEmpName.Text);
                cmd.Parameters.Add(":month", cmbMonth.Text);
                cmd.Parameters.Add(":work", txtWorkingDays.Text);
                cmd.Parameters.Add(":present", txtPresentDays.Text);
                cmd.Parameters.Add(":ot", txtOvertime.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Attendance saved successfully!");
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving attendance: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtWorkingDays.Clear();
            txtPresentDays.Clear();
            txtOvertime.Clear();
            cmbEmpName.SelectedIndex = -1;
            cmbMonth.SelectedIndex = 0;
            cmbEmpName.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}