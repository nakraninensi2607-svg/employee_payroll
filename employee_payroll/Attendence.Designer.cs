namespace employee_payroll
{
    partial class Attendence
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
            label1 = new Label();
            txtEmpId = new TextBox();
            cmbEmpName = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            cmbMonth = new ComboBox();
            txtWorkingDays = new TextBox();
            txtPresentDays = new TextBox();
            txtOvertime = new TextBox();
            btnSave = new Button();
            btnClear = new Button();
            btnExit = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label1.ForeColor = Color.SteelBlue;
            label1.Location = new Point(84, 78);
            label1.Name = "label1";
            label1.Size = new Size(111, 23);
            label1.TabIndex = 0;
            label1.Text = "Employee ID";
            // 
            // txtEmpId
            // 
            txtEmpId.Location = new Point(298, 74);
            txtEmpId.Name = "txtEmpId";
            txtEmpId.Size = new Size(125, 27);
            txtEmpId.TabIndex = 1;
            // 
            // cmbEmpName
            // 
            cmbEmpName.FormattingEnabled = true;
            cmbEmpName.Location = new Point(298, 122);
            cmbEmpName.Name = "cmbEmpName";
            cmbEmpName.Size = new Size(151, 28);
            cmbEmpName.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label2.ForeColor = Color.SteelBlue;
            label2.Location = new Point(83, 125);
            label2.Name = "label2";
            label2.Size = new Size(140, 23);
            label2.TabIndex = 3;
            label2.Text = "Employee Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label3.ForeColor = Color.SteelBlue;
            label3.Location = new Point(83, 187);
            label3.Name = "label3";
            label3.Size = new Size(63, 23);
            label3.TabIndex = 4;
            label3.Text = "Month";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label4.ForeColor = Color.SteelBlue;
            label4.Location = new Point(83, 234);
            label4.Name = "label4";
            label4.Size = new Size(167, 23);
            label4.TabIndex = 5;
            label4.Text = "Total Working Days";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label5.ForeColor = Color.SteelBlue;
            label5.Location = new Point(83, 285);
            label5.Name = "label5";
            label5.Size = new Size(112, 23);
            label5.TabIndex = 6;
            label5.Text = "Present Days";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label6.ForeColor = Color.SteelBlue;
            label6.Location = new Point(83, 346);
            label6.Name = "label6";
            label6.Size = new Size(137, 23);
            label6.TabIndex = 7;
            label6.Text = "Overtime Hours";
            // 
            // cmbMonth
            // 
            cmbMonth.FormattingEnabled = true;
            cmbMonth.Items.AddRange(new object[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" });
            cmbMonth.Location = new Point(298, 179);
            cmbMonth.Name = "cmbMonth";
            cmbMonth.Size = new Size(151, 28);
            cmbMonth.TabIndex = 8;
            // 
            // txtWorkingDays
            // 
            txtWorkingDays.Location = new Point(298, 231);
            txtWorkingDays.Name = "txtWorkingDays";
            txtWorkingDays.Size = new Size(125, 27);
            txtWorkingDays.TabIndex = 9;
            txtWorkingDays.KeyPress += txtWorkingDays_KeyPress;
            // 
            // txtPresentDays
            // 
            txtPresentDays.Location = new Point(298, 278);
            txtPresentDays.Name = "txtPresentDays";
            txtPresentDays.Size = new Size(125, 27);
            txtPresentDays.TabIndex = 10;
            // 
            // txtOvertime
            // 
            txtOvertime.Location = new Point(298, 343);
            txtOvertime.Name = "txtOvertime";
            txtOvertime.Size = new Size(125, 27);
            txtOvertime.TabIndex = 11;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SteelBlue;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = SystemColors.ControlLightLight;
            btnSave.Location = new Point(584, 160);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(156, 59);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.SteelBlue;
            btnClear.Cursor = Cursors.Cross;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = SystemColors.ButtonFace;
            btnClear.Location = new Point(584, 252);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(156, 53);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.SteelBlue;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = SystemColors.ButtonHighlight;
            btnExit.Location = new Point(584, 340);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(156, 48);
            btnExit.TabIndex = 14;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.SteelBlue;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Black", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Location = new Point(-4, 1);
            button1.Name = "button1";
            button1.Size = new Size(801, 54);
            button1.TabIndex = 35;
            button1.Text = "Employee Payroll Management System";
            button1.UseVisualStyleBackColor = false;
            // 
            // Attendence
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(txtOvertime);
            Controls.Add(txtPresentDays);
            Controls.Add(txtWorkingDays);
            Controls.Add(cmbMonth);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cmbEmpName);
            Controls.Add(txtEmpId);
            Controls.Add(label1);
            Name = "Attendence";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtEmpId;
        private ComboBox cmbEmpName;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private ComboBox cmbMonth;
        private TextBox txtWorkingDays;
        private TextBox txtPresentDays;
        private TextBox txtOvertime;
        private Button btnSave;
        private Button btnClear;
        private Button btnExit;
        private Button button1;
    }
}