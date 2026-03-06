namespace employee_payroll
{
    partial class Salary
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
            groupBox2 = new GroupBox();
            label10 = new Label();
            txtNetSalary = new TextBox();
            label9 = new Label();
            txtOvertimeHours = new TextBox();
            label6 = new Label();
            txtAllowances = new TextBox();
            txtOvertimeRate = new TextBox();
            txtGrossSalary = new TextBox();
            txtDeductions = new TextBox();
            label7 = new Label();
            label5 = new Label();
            label8 = new Label();
            groupBox1 = new GroupBox();
            cmbEmployee = new ComboBox();
            txtPresentDays = new TextBox();
            label2 = new Label();
            txtTotalDays = new TextBox();
            txtBasicSalary = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            btnCalculate = new Button();
            btnSave = new Button();
            btnClear = new Button();
            btnClose = new Button();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(txtNetSalary);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(txtOvertimeHours);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(txtAllowances);
            groupBox2.Controls.Add(txtOvertimeRate);
            groupBox2.Controls.Add(txtGrossSalary);
            groupBox2.Controls.Add(txtDeductions);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label8);
            groupBox2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(5, 219);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(741, 205);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Salary Calculation";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label10.ForeColor = Color.SteelBlue;
            label10.Location = new Point(383, 59);
            label10.Name = "label10";
            label10.Size = new Size(94, 23);
            label10.TabIndex = 18;
            label10.Text = "Net Salary";
            // 
            // txtNetSalary
            // 
            txtNetSalary.Location = new Point(561, 54);
            txtNetSalary.Name = "txtNetSalary";
            txtNetSalary.Size = new Size(125, 31);
            txtNetSalary.TabIndex = 17;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label9.ForeColor = Color.SteelBlue;
            label9.Location = new Point(391, 155);
            label9.Name = "label9";
            label9.Size = new Size(100, 23);
            label9.TabIndex = 16;
            label9.Text = "Deductions";
            // 
            // txtOvertimeHours
            // 
            txtOvertimeHours.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            txtOvertimeHours.ForeColor = Color.SteelBlue;
            txtOvertimeHours.Location = new Point(199, 50);
            txtOvertimeHours.Name = "txtOvertimeHours";
            txtOvertimeHours.Size = new Size(125, 30);
            txtOvertimeHours.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label6.ForeColor = Color.SteelBlue;
            label6.Location = new Point(31, 102);
            label6.Name = "label6";
            label6.Size = new Size(126, 23);
            label6.TabIndex = 10;
            label6.Text = "Overtime Rate";
            // 
            // txtAllowances
            // 
            txtAllowances.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            txtAllowances.ForeColor = Color.SteelBlue;
            txtAllowances.Location = new Point(180, 155);
            txtAllowances.Name = "txtAllowances";
            txtAllowances.Size = new Size(125, 30);
            txtAllowances.TabIndex = 11;
            // 
            // txtOvertimeRate
            // 
            txtOvertimeRate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            txtOvertimeRate.ForeColor = Color.SteelBlue;
            txtOvertimeRate.Location = new Point(199, 102);
            txtOvertimeRate.Name = "txtOvertimeRate";
            txtOvertimeRate.Size = new Size(125, 30);
            txtOvertimeRate.TabIndex = 9;
            // 
            // txtGrossSalary
            // 
            txtGrossSalary.Location = new Point(561, 107);
            txtGrossSalary.Name = "txtGrossSalary";
            txtGrossSalary.Size = new Size(125, 31);
            txtGrossSalary.TabIndex = 13;
            // 
            // txtDeductions
            // 
            txtDeductions.Location = new Point(561, 156);
            txtDeductions.Name = "txtDeductions";
            txtDeductions.Size = new Size(125, 31);
            txtDeductions.TabIndex = 15;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label7.ForeColor = Color.SteelBlue;
            label7.Location = new Point(32, 150);
            label7.Name = "label7";
            label7.Size = new Size(99, 23);
            label7.TabIndex = 12;
            label7.Text = "Allowances";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label5.ForeColor = Color.SteelBlue;
            label5.Location = new Point(35, 50);
            label5.Name = "label5";
            label5.Size = new Size(137, 23);
            label5.TabIndex = 8;
            label5.Text = "Overtime Hours";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label8.ForeColor = Color.SteelBlue;
            label8.Location = new Point(383, 115);
            label8.Name = "label8";
            label8.Size = new Size(108, 23);
            label8.TabIndex = 14;
            label8.Text = "Gross Salary";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbEmployee);
            groupBox1.Controls.Add(txtPresentDays);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtTotalDays);
            groupBox1.Controls.Add(txtBasicSalary);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(5, 10);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(741, 203);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Employee Details";
            // 
            // cmbEmployee
            // 
            cmbEmployee.FormattingEnabled = true;
            cmbEmployee.Location = new Point(180, 62);
            cmbEmployee.Name = "cmbEmployee";
            cmbEmployee.Size = new Size(151, 33);
            cmbEmployee.TabIndex = 7;
            // 
            // txtPresentDays
            // 
            txtPresentDays.Location = new Point(509, 81);
            txtPresentDays.Name = "txtPresentDays";
            txtPresentDays.Size = new Size(125, 31);
            txtPresentDays.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label2.ForeColor = Color.SteelBlue;
            label2.Location = new Point(13, 110);
            label2.Name = "label2";
            label2.Size = new Size(105, 23);
            label2.TabIndex = 2;
            label2.Text = "Basic Salary";
            // 
            // txtTotalDays
            // 
            txtTotalDays.Location = new Point(509, 138);
            txtTotalDays.Name = "txtTotalDays";
            txtTotalDays.Size = new Size(125, 31);
            txtTotalDays.TabIndex = 5;
            // 
            // txtBasicSalary
            // 
            txtBasicSalary.Location = new Point(180, 115);
            txtBasicSalary.Name = "txtBasicSalary";
            txtBasicSalary.Size = new Size(125, 31);
            txtBasicSalary.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label4.ForeColor = Color.SteelBlue;
            label4.Location = new Point(324, 125);
            label4.Name = "label4";
            label4.Size = new Size(167, 23);
            label4.TabIndex = 6;
            label4.Text = "Total Working Days";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label3.ForeColor = Color.SteelBlue;
            label3.Location = new Point(370, 72);
            label3.Name = "label3";
            label3.Size = new Size(113, 23);
            label3.TabIndex = 4;
            label3.Text = "present Days";
            label3.Click += label3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label1.ForeColor = Color.SteelBlue;
            label1.Location = new Point(0, 67);
            label1.Name = "label1";
            label1.Size = new Size(140, 23);
            label1.TabIndex = 0;
            label1.Text = "Employee Name";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5 });
            dataGridView1.Location = new Point(12, 430);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(908, 197);
            dataGridView1.TabIndex = 9;
            // 
            // Column1
            // 
            Column1.HeaderText = "Employee Name";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Basic Salary";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Present Days";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Gross Salary";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.HeaderText = "Net Salary";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.Width = 125;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.SteelBlue;
            btnCalculate.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCalculate.ForeColor = Color.Azure;
            btnCalculate.Location = new Point(782, 135);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(131, 58);
            btnCalculate.TabIndex = 11;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SteelBlue;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSave.ForeColor = Color.Azure;
            btnSave.Location = new Point(782, 219);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(131, 50);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click_1;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.SteelBlue;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClear.ForeColor = Color.Azure;
            btnClear.Location = new Point(776, 287);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(137, 57);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.SteelBlue;
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClose.ForeColor = Color.Azure;
            btnClose.Location = new Point(776, 360);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(137, 58);
            btnClose.TabIndex = 14;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // Salary
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1186, 705);
            Controls.Add(btnClose);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(btnCalculate);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            IsMdiContainer = true;
            Name = "Salary";
            Text = "Salary";
            WindowState = FormWindowState.Maximized;
            Load += Salary_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private Label label10;
        private TextBox txtNetSalary;
        private Label label9;
        private TextBox txtOvertimeHours;
        private Label label6;
        private TextBox txtAllowances;
        private TextBox txtOvertimeRate;
        private TextBox txtGrossSalary;
        private TextBox txtDeductions;
        private Label label7;
        private Label label5;
        private Label label8;
        private GroupBox groupBox1;
        private ComboBox cmbEmployee;
        private TextBox txtPresentDays;
        private Label label2;
        private TextBox txtTotalDays;
        private TextBox txtBasicSalary;
        private Label label4;
        private Label label3;
        private Label label1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private Button btnCalculate;
        private Button btnSave;
        private Button btnClear;
        private Button btnClose;
    }
}