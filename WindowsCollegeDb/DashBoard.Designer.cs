namespace WindowsCollegeDb
{
    partial class DashBoard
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
            this.Admin = new System.Windows.Forms.Button();
            this.Teacher = new System.Windows.Forms.Button();
            this.Student = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Admin
            // 
            this.Admin.Location = new System.Drawing.Point(337, 91);
            this.Admin.Name = "Admin";
            this.Admin.Size = new System.Drawing.Size(75, 23);
            this.Admin.TabIndex = 0;
            this.Admin.Text = "Admin";
            this.Admin.UseVisualStyleBackColor = true;
            this.Admin.Click += new System.EventHandler(this.btnAdmin);
            // 
            // Teacher
            // 
            this.Teacher.Location = new System.Drawing.Point(337, 183);
            this.Teacher.Name = "Teacher";
            this.Teacher.Size = new System.Drawing.Size(75, 23);
            this.Teacher.TabIndex = 1;
            this.Teacher.Text = "Teacher";
            this.Teacher.UseVisualStyleBackColor = true;
            this.Teacher.Click += new System.EventHandler(this.btnTeacher);
            // 
            // Student
            // 
            this.Student.Location = new System.Drawing.Point(337, 283);
            this.Student.Name = "Student";
            this.Student.Size = new System.Drawing.Size(75, 23);
            this.Student.TabIndex = 2;
            this.Student.Text = "Student";
            this.Student.UseVisualStyleBackColor = true;
            this.Student.Click += new System.EventHandler(this.btnStudent);
            // 
            // DashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Student);
            this.Controls.Add(this.Teacher);
            this.Controls.Add(this.Admin);
            this.Name = "DashBoard";
            this.Text = "DashBoard";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Admin;
        private System.Windows.Forms.Button Teacher;
        private System.Windows.Forms.Button Student;
    }
}

