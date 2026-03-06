namespace employee_payroll
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }

        private void salaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Salary salaryForm = new Salary();
            salaryForm.Show();
        }

        private void attendenceToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Attendence attendenceForm = new Attendence();
            attendenceForm.Show(); // no MdiParent
        }

        private void salaryReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Salary_Report reportForm = new Salary_Report();
            reportForm.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

