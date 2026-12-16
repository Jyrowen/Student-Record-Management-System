namespace Week3_Prototype
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblCourse;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Label lblStatus;

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtCourse;
        private System.Windows.Forms.TextBox txtYear;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;

        private System.Windows.Forms.DataGridView dgvStudents;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new System.Windows.Forms.Label();
            lblName = new System.Windows.Forms.Label();
            lblCourse = new System.Windows.Forms.Label();
            lblYear = new System.Windows.Forms.Label();
            lblStatus = new System.Windows.Forms.Label();

            txtName = new System.Windows.Forms.TextBox();
            txtCourse = new System.Windows.Forms.TextBox();
            txtYear = new System.Windows.Forms.TextBox();

            btnAdd = new System.Windows.Forms.Button();
            btnRead = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();

            dgvStudents = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font(
                "Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(24, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Student Records";

            // lblName
            lblName.AutoSize = true;
            lblName.Location = new System.Drawing.Point(24, 80);
            lblName.Name = "lblName";
            lblName.Text = "Full Name";

            // lblCourse
            lblCourse.AutoSize = true;
            lblCourse.Location = new System.Drawing.Point(24, 124);
            lblCourse.Name = "lblCourse";
            lblCourse.Text = "Course";

            // lblYear
            lblYear.AutoSize = true;
            lblYear.Location = new System.Drawing.Point(24, 168);
            lblYear.Name = "lblYear";
            lblYear.Text = "Year Level (1-4)";

            // txtName
            txtName.Location = new System.Drawing.Point(190, 76);
            txtName.Name = "txtName";
            txtName.Size = new System.Drawing.Size(540, 27);
            txtName.MaxLength = 100;
            txtName.TabIndex = 0;
            txtName.Anchor = System.Windows.Forms.AnchorStyles.Top |
                             System.Windows.Forms.AnchorStyles.Left |
                             System.Windows.Forms.AnchorStyles.Right;

            // txtCourse
            txtCourse.Location = new System.Drawing.Point(190, 120);
            txtCourse.Name = "txtCourse";
            txtCourse.Size = new System.Drawing.Size(540, 27);
            txtCourse.MaxLength = 20;
            txtCourse.TabIndex = 1;
            txtCourse.Anchor = System.Windows.Forms.AnchorStyles.Top |
                               System.Windows.Forms.AnchorStyles.Left |
                               System.Windows.Forms.AnchorStyles.Right;

            // txtYear
            txtYear.Location = new System.Drawing.Point(190, 164);
            txtYear.Name = "txtYear";
            txtYear.Size = new System.Drawing.Size(540, 27);
            txtYear.TabIndex = 2;
            txtYear.Anchor = System.Windows.Forms.AnchorStyles.Top |
                             System.Windows.Forms.AnchorStyles.Left |
                             System.Windows.Forms.AnchorStyles.Right;

            // btnAdd
            btnAdd.Location = new System.Drawing.Point(24, 216);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(166, 38);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            // btnRead
            btnRead.Location = new System.Drawing.Point(204, 216);
            btnRead.Name = "btnRead";
            btnRead.Size = new System.Drawing.Size(166, 38);
            btnRead.TabIndex = 4;
            btnRead.Text = "Read";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += btnRead_Click;

            // btnUpdate
            btnUpdate.Location = new System.Drawing.Point(384, 216);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(166, 38);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.Location = new System.Drawing.Point(564, 216);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(166, 38);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            // dgvStudents
            dgvStudents.Location = new System.Drawing.Point(24, 274);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new System.Drawing.Size(706, 190);
            dgvStudents.TabIndex = 7;
            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.MultiSelect = false;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.BackgroundColor = System.Drawing.Color.White;
            dgvStudents.Anchor = System.Windows.Forms.AnchorStyles.Top |
                                 System.Windows.Forms.AnchorStyles.Bottom |
                                 System.Windows.Forms.AnchorStyles.Left |
                                 System.Windows.Forms.AnchorStyles.Right;
            dgvStudents.CellClick += dgvStudents_CellClick;

            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Location = new System.Drawing.Point(24, 484);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Status: Ready";
            lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
            lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Bottom |
                               System.Windows.Forms.AnchorStyles.Left;

            // Form1
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(754, 520);
            MinimumSize = new System.Drawing.Size(770, 559);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Name = "Form1";
            Text = "Student Record Management System";

            Controls.Add(lblTitle);
            Controls.Add(lblName);
            Controls.Add(lblCourse);
            Controls.Add(lblYear);
            Controls.Add(lblStatus);

            Controls.Add(txtName);
            Controls.Add(txtCourse);
            Controls.Add(txtYear);

            Controls.Add(btnAdd);
            Controls.Add(btnRead);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(dgvStudents);

            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}