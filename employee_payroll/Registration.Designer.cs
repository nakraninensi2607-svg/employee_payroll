namespace employee_payroll
{
    partial class Registration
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
            label7 = new Label();
            txtPassword = new TextBox();
            txtAddress = new TextBox();
            label6 = new Label();
            label5 = new Label();
            txtCity = new TextBox();
            txtArea = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            cmbDept = new ComboBox();
            txtSalary = new TextBox();
            txtName = new TextBox();
            btnSave = new Button();
            linkLabel1 = new LinkLabel();
            label8 = new Label();
            panel2 = new Panel();
            button1 = new Button();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label7.ForeColor = Color.SteelBlue;
            label7.Location = new Point(884, 377);
            label7.Name = "label7";
            label7.Size = new Size(85, 23);
            label7.TabIndex = 29;
            label7.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(995, 370);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(125, 27);
            txtPassword.TabIndex = 28;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(995, 323);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(125, 27);
            txtAddress.TabIndex = 27;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label6.ForeColor = Color.SteelBlue;
            label6.Location = new Point(884, 323);
            label6.Name = "label6";
            label6.Size = new Size(74, 23);
            label6.TabIndex = 26;
            label6.Text = "Address";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label5.ForeColor = Color.SteelBlue;
            label5.Location = new Point(884, 268);
            label5.Name = "label5";
            label5.Size = new Size(47, 23);
            label5.TabIndex = 25;
            label5.Text = "Area";
            // 
            // txtCity
            // 
            txtCity.Location = new Point(995, 432);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(125, 27);
            txtCity.TabIndex = 24;
            // 
            // txtArea
            // 
            txtArea.Location = new Point(995, 265);
            txtArea.Name = "txtArea";
            txtArea.Size = new Size(125, 27);
            txtArea.TabIndex = 23;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label4.ForeColor = Color.SteelBlue;
            label4.Location = new Point(527, 371);
            label4.Name = "label4";
            label4.Size = new Size(108, 23);
            label4.TabIndex = 22;
            label4.Text = "DepartMent";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label3.ForeColor = Color.SteelBlue;
            label3.Location = new Point(889, 432);
            label3.Name = "label3";
            label3.Size = new Size(42, 23);
            label3.TabIndex = 21;
            label3.Text = "City";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label2.ForeColor = Color.SteelBlue;
            label2.Location = new Point(527, 313);
            label2.Name = "label2";
            label2.Size = new Size(60, 23);
            label2.TabIndex = 20;
            label2.Text = "Salary";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label1.ForeColor = Color.SteelBlue;
            label1.Location = new Point(527, 261);
            label1.Name = "label1";
            label1.Size = new Size(57, 23);
            label1.TabIndex = 19;
            label1.Text = "Name";
            label1.Click += label1_Click;
            // 
            // cmbDept
            // 
            cmbDept.FormattingEnabled = true;
            cmbDept.Items.AddRange(new object[] { "IT", "Sales", "Purchase", "Financial" });
            cmbDept.Location = new Point(671, 369);
            cmbDept.Name = "cmbDept";
            cmbDept.Size = new Size(130, 28);
            cmbDept.TabIndex = 18;
            cmbDept.SelectedIndexChanged += cmbDept_SelectedIndexChanged;
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(671, 312);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(125, 27);
            txtSalary.TabIndex = 17;
            // 
            // txtName
            // 
            txtName.Location = new Point(671, 261);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 16;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SteelBlue;
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = SystemColors.ButtonHighlight;
            btnSave.Location = new Point(770, 491);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(109, 44);
            btnSave.TabIndex = 15;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkLabel1.Location = new Point(879, 566);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(60, 23);
            linkLabel1.TabIndex = 30;
            linkLabel1.TabStop = true;
            linkLabel1.Text = " Login";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(652, 566);
            label8.Name = "label8";
            label8.Size = new Size(221, 25);
            label8.TabIndex = 32;
            label8.Text = "Already have an Account ?";
            // 
            // panel2
            // 
            panel2.BackgroundImage = Properties.Resources.Screenshot_2026_03_02_112417;
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Location = new Point(331, 411);
            panel2.Name = "panel2";
            panel2.Size = new Size(281, 208);
            panel2.TabIndex = 33;
            // 
            // button1
            // 
            button1.BackColor = Color.SteelBlue;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Black", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Location = new Point(331, 168);
            button1.Name = "button1";
            button1.Size = new Size(801, 54);
            button1.TabIndex = 34;
            button1.Text = "Employee Payroll Management System";
            button1.UseVisualStyleBackColor = false;
            // 
            // Registration
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1321, 626);
            Controls.Add(button1);
            Controls.Add(panel2);
            Controls.Add(label8);
            Controls.Add(linkLabel1);
            Controls.Add(label7);
            Controls.Add(txtPassword);
            Controls.Add(txtAddress);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtCity);
            Controls.Add(txtArea);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbDept);
            Controls.Add(txtSalary);
            Controls.Add(txtName);
            Controls.Add(btnSave);
            Name = "Registration";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registration";
            WindowState = FormWindowState.Maximized;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label7;
        private TextBox txtPassword;
        private TextBox txtAddress;
        private Label label6;
        private Label label5;
        private TextBox txtCity;
        private TextBox txtArea;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox cmbDept;
        private TextBox txtSalary;
        private TextBox txtName;
        private Button btnSave;
        private LinkLabel linkLabel1;
        private Label label8;
        private Panel panel2;
        private Button button1;
    }
}