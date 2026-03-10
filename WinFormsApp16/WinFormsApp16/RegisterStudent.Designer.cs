namespace WinFormsApp16
{
    partial class RegisterStudent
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
            lblRegister = new Label();
            lblFirstname = new Label();
            lbllastname = new Label();
            lblCourse = new Label();
            lblSection = new Label();
            lblAge = new Label();
            cmbCourse = new ComboBox();
            cmbSection = new ComboBox();
            txtFirstname = new TextBox();
            txtLastname = new TextBox();
            txtAge = new TextBox();
            btnSave = new Button();
            SuspendLayout();
            // 
            // lblRegister
            // 
            lblRegister.AutoSize = true;
            lblRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRegister.Location = new Point(180, 28);
            lblRegister.Name = "lblRegister";
            lblRegister.Size = new Size(275, 21);
            lblRegister.TabIndex = 0;
            lblRegister.Text = "REGISTER STUDENT INFORMATION";
            // 
            // lblFirstname
            // 
            lblFirstname.AutoSize = true;
            lblFirstname.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFirstname.Location = new Point(63, 61);
            lblFirstname.Name = "lblFirstname";
            lblFirstname.Size = new Size(93, 21);
            lblFirstname.TabIndex = 1;
            lblFirstname.Text = "First name:";
            // 
            // lbllastname
            // 
            lbllastname.AutoSize = true;
            lbllastname.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lbllastname.Location = new Point(71, 90);
            lbllastname.Name = "lbllastname";
            lbllastname.Size = new Size(91, 21);
            lbllastname.TabIndex = 2;
            lbllastname.Text = "Last name:";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCourse.Location = new Point(97, 119);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(66, 21);
            lblCourse.TabIndex = 3;
            lblCourse.Text = "Course:";
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSection.Location = new Point(91, 145);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(71, 21);
            lblSection.TabIndex = 4;
            lblSection.Text = "Section:";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAge.Location = new Point(112, 174);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(44, 21);
            lblAge.TabIndex = 5;
            lblAge.Text = "Age:";
            // 
            // cmbCourse
            // 
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(168, 117);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(247, 23);
            cmbCourse.TabIndex = 6;
            cmbCourse.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // cmbSection
            // 
            cmbSection.FormattingEnabled = true;
            cmbSection.Location = new Point(168, 143);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(247, 23);
            cmbSection.TabIndex = 7;
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(168, 59);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(247, 23);
            txtFirstname.TabIndex = 8;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(168, 88);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(247, 23);
            txtLastname.TabIndex = 9;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(168, 172);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(247, 23);
            txtAge.TabIndex = 10;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(162, 201);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(253, 39);
            btnSave.TabIndex = 11;
            btnSave.Text = "SAVE RECORD";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(499, 311);
            Controls.Add(btnSave);
            Controls.Add(txtAge);
            Controls.Add(txtLastname);
            Controls.Add(txtFirstname);
            Controls.Add(cmbSection);
            Controls.Add(cmbCourse);
            Controls.Add(lblAge);
            Controls.Add(lblSection);
            Controls.Add(lblCourse);
            Controls.Add(lbllastname);
            Controls.Add(lblFirstname);
            Controls.Add(lblRegister);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRegister;
        private Label lblFirstname;
        private Label lbllastname;
        private Label lblCourse;
        private Label lblSection;
        private Label lblAge;
        private ComboBox cmbCourse;
        private ComboBox cmbSection;
        private TextBox txtFirstname;
        private TextBox txtLastname;
        private TextBox txtAge;
        private Button btnSave;
    }
}