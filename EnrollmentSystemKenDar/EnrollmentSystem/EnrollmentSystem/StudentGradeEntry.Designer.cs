namespace EnrollmentSystem
{
    partial class StudentGradeEntry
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
            this.mainPanel = new System.Windows.Forms.Panel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.gradesGroupBox = new System.Windows.Forms.GroupBox();
            this.GradesDataGridView = new System.Windows.Forms.DataGridView();
            this.EDPCodeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SubjectCodeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DescriptionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GradeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RemarksColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.studentInfoPanel = new System.Windows.Forms.Panel();
            this.studentInfoTableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.labelIdNumber = new System.Windows.Forms.Label();
            this.IdNumberTextBox = new System.Windows.Forms.TextBox();
            this.labelName = new System.Windows.Forms.Label();
            this.NameLabel = new System.Windows.Forms.Label();
            this.labelCourse = new System.Windows.Forms.Label();
            this.CourseLabel = new System.Windows.Forms.Label();
            this.labelSchoolYear = new System.Windows.Forms.Label();
            this.SchoolYearComboBox = new System.Windows.Forms.ComboBox();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.SaveButton = new System.Windows.Forms.Button();
            this.CancelButton = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.mainPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.gradesGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GradesDataGridView)).BeginInit();
            this.studentInfoPanel.SuspendLayout();
            this.studentInfoTableLayout.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.footerPanel.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.mainPanel.Controls.Add(this.contentPanel);
            this.mainPanel.Controls.Add(this.headerPanel);
            this.mainPanel.Controls.Add(this.footerPanel);
            this.mainPanel.Controls.Add(this.statusStrip);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Margin = new System.Windows.Forms.Padding(2);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(850, 600);
            this.mainPanel.TabIndex = 0;
            // 
            // contentPanel
            // 
            this.contentPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.contentPanel.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.contentPanel.Controls.Add(this.gradesGroupBox);
            this.contentPanel.Controls.Add(this.studentInfoPanel);
            this.contentPanel.Location = new System.Drawing.Point(0, 75);
            this.contentPanel.Margin = new System.Windows.Forms.Padding(2);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new System.Windows.Forms.Padding(20);
            this.contentPanel.Size = new System.Drawing.Size(850, 466);
            this.contentPanel.TabIndex = 1;
            // 
            // gradesGroupBox
            // 
            this.gradesGroupBox.Controls.Add(this.GradesDataGridView);
            this.gradesGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gradesGroupBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gradesGroupBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.gradesGroupBox.Location = new System.Drawing.Point(20, 130);
            this.gradesGroupBox.Margin = new System.Windows.Forms.Padding(2);
            this.gradesGroupBox.Name = "gradesGroupBox";
            this.gradesGroupBox.Padding = new System.Windows.Forms.Padding(10);
            this.gradesGroupBox.Size = new System.Drawing.Size(810, 316);
            this.gradesGroupBox.TabIndex = 1;
            this.gradesGroupBox.TabStop = false;
            this.gradesGroupBox.Text = "Subject Grades";
            // 
            // GradesDataGridView
            // 
            this.GradesDataGridView.AllowUserToAddRows = false;
            this.GradesDataGridView.AllowUserToDeleteRows = false;
            this.GradesDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GradesDataGridView.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.GradesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GradesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.EDPCodeColumn,
            this.SubjectCodeColumn,
            this.DescriptionColumn,
            this.GradeColumn,
            this.RemarksColumn});
            this.GradesDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GradesDataGridView.Location = new System.Drawing.Point(10, 29);
            this.GradesDataGridView.Margin = new System.Windows.Forms.Padding(2);
            this.GradesDataGridView.Name = "GradesDataGridView";
            this.GradesDataGridView.RowHeadersWidth = 51;
            this.GradesDataGridView.RowTemplate.Height = 28;
            this.GradesDataGridView.Size = new System.Drawing.Size(790, 277);
            this.GradesDataGridView.TabIndex = 0;
            // 
            // EDPCodeColumn
            // 
            this.EDPCodeColumn.FillWeight = 80F;
            this.EDPCodeColumn.HeaderText = "EDP Code";
            this.EDPCodeColumn.MinimumWidth = 6;
            this.EDPCodeColumn.Name = "EDPCodeColumn";
            this.EDPCodeColumn.ReadOnly = true;
            // 
            // SubjectCodeColumn
            // 
            this.SubjectCodeColumn.FillWeight = 90F;
            this.SubjectCodeColumn.HeaderText = "Subject Code";
            this.SubjectCodeColumn.MinimumWidth = 6;
            this.SubjectCodeColumn.Name = "SubjectCodeColumn";
            this.SubjectCodeColumn.ReadOnly = true;
            // 
            // DescriptionColumn
            // 
            this.DescriptionColumn.FillWeight = 150F;
            this.DescriptionColumn.HeaderText = "Subject Description";
            this.DescriptionColumn.MinimumWidth = 6;
            this.DescriptionColumn.Name = "DescriptionColumn";
            this.DescriptionColumn.ReadOnly = true;
            // 
            // GradeColumn
            // 
            this.GradeColumn.FillWeight = 70F;
            this.GradeColumn.HeaderText = "Grade";
            this.GradeColumn.MinimumWidth = 6;
            this.GradeColumn.Name = "GradeColumn";
            // 
            // RemarksColumn
            // 
            this.RemarksColumn.FillWeight = 90F;
            this.RemarksColumn.HeaderText = "Remarks";
            this.RemarksColumn.MinimumWidth = 6;
            this.RemarksColumn.Name = "RemarksColumn";
            this.RemarksColumn.ReadOnly = true;
            // 
            // studentInfoPanel
            // 
            this.studentInfoPanel.Controls.Add(this.studentInfoTableLayout);
            this.studentInfoPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.studentInfoPanel.Location = new System.Drawing.Point(20, 20);
            this.studentInfoPanel.Margin = new System.Windows.Forms.Padding(2);
            this.studentInfoPanel.Name = "studentInfoPanel";
            this.studentInfoPanel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.studentInfoPanel.Size = new System.Drawing.Size(810, 110);
            this.studentInfoPanel.TabIndex = 0;
            // 
            // studentInfoTableLayout
            // 
            this.studentInfoTableLayout.BackColor = System.Drawing.SystemColors.Control;
            this.studentInfoTableLayout.ColumnCount = 4;
            this.studentInfoTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.studentInfoTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.studentInfoTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.studentInfoTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.studentInfoTableLayout.Controls.Add(this.labelIdNumber, 0, 0);
            this.studentInfoTableLayout.Controls.Add(this.IdNumberTextBox, 1, 0);
            this.studentInfoTableLayout.Controls.Add(this.labelName, 0, 1);
            this.studentInfoTableLayout.Controls.Add(this.NameLabel, 1, 1);
            this.studentInfoTableLayout.Controls.Add(this.labelCourse, 0, 2);
            this.studentInfoTableLayout.Controls.Add(this.CourseLabel, 1, 2);
            this.studentInfoTableLayout.Controls.Add(this.labelSchoolYear, 2, 0);
            this.studentInfoTableLayout.Controls.Add(this.SchoolYearComboBox, 3, 0);
            this.studentInfoTableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.studentInfoTableLayout.Location = new System.Drawing.Point(0, 0);
            this.studentInfoTableLayout.Name = "studentInfoTableLayout";
            this.studentInfoTableLayout.Padding = new System.Windows.Forms.Padding(5);
            this.studentInfoTableLayout.RowCount = 3;
            this.studentInfoTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.studentInfoTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.studentInfoTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.studentInfoTableLayout.Size = new System.Drawing.Size(810, 100);
            this.studentInfoTableLayout.TabIndex = 0;
            // 
            // labelIdNumber
            // 
            this.labelIdNumber.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.labelIdNumber.AutoSize = true;
            this.labelIdNumber.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelIdNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.labelIdNumber.Location = new System.Drawing.Point(33, 10);
            this.labelIdNumber.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelIdNumber.Name = "labelIdNumber";
            this.labelIdNumber.Size = new System.Drawing.Size(100, 19);
            this.labelIdNumber.TabIndex = 0;
            this.labelIdNumber.Text = "Student ID No:";
            // 
            // IdNumberTextBox
            // 
            this.IdNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.IdNumberTextBox.BackColor = System.Drawing.Color.White;
            this.IdNumberTextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IdNumberTextBox.Location = new System.Drawing.Point(137, 7);
            this.IdNumberTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.IdNumberTextBox.Name = "IdNumberTextBox";
            this.IdNumberTextBox.Size = new System.Drawing.Size(200, 26);
            this.IdNumberTextBox.TabIndex = 1;
            this.IdNumberTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.IdNumberTextBox_KeyPress);
            // 
            // labelName
            // 
            this.labelName.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.labelName.AutoSize = true;
            this.labelName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.labelName.Location = new System.Drawing.Point(33, 40);
            this.labelName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(100, 19);
            this.labelName.TabIndex = 2;
            this.labelName.Text = "Student Name:";
            // 
            // NameLabel
            // 
            this.NameLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.NameLabel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.NameLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.studentInfoTableLayout.SetColumnSpan(this.NameLabel, 3);
            this.NameLabel.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NameLabel.Location = new System.Drawing.Point(137, 39);
            this.NameLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.NameLabel.Name = "NameLabel";
            this.NameLabel.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.NameLabel.Size = new System.Drawing.Size(666, 21);
            this.NameLabel.TabIndex = 3;
            this.NameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelCourse
            // 
            this.labelCourse.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.labelCourse.AutoSize = true;
            this.labelCourse.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCourse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.labelCourse.Location = new System.Drawing.Point(78, 70);
            this.labelCourse.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelCourse.Name = "labelCourse";
            this.labelCourse.Size = new System.Drawing.Size(55, 19);
            this.labelCourse.TabIndex = 4;
            this.labelCourse.Text = "Course:";
            // 
            // CourseLabel
            // 
            this.CourseLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.CourseLabel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.CourseLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.studentInfoTableLayout.SetColumnSpan(this.CourseLabel, 3);
            this.CourseLabel.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CourseLabel.Location = new System.Drawing.Point(137, 70);
            this.CourseLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.CourseLabel.Name = "CourseLabel";
            this.CourseLabel.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.CourseLabel.Size = new System.Drawing.Size(666, 20);
            this.CourseLabel.TabIndex = 5;
            this.CourseLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelSchoolYear
            // 
            this.labelSchoolYear.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.labelSchoolYear.AutoSize = true;
            this.labelSchoolYear.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.labelSchoolYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.labelSchoolYear.Location = new System.Drawing.Point(435, 10);
            this.labelSchoolYear.Name = "labelSchoolYear";
            this.labelSchoolYear.Size = new System.Drawing.Size(82, 19);
            this.labelSchoolYear.TabIndex = 6;
            this.labelSchoolYear.Text = "School Year:";
            // 
            // SchoolYearComboBox
            // 
            this.SchoolYearComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.SchoolYearComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SchoolYearComboBox.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.SchoolYearComboBox.FormattingEnabled = true;
            this.SchoolYearComboBox.Location = new System.Drawing.Point(523, 8);
            this.SchoolYearComboBox.Name = "SchoolYearComboBox";
            this.SchoolYearComboBox.Size = new System.Drawing.Size(150, 27);
            this.SchoolYearComboBox.TabIndex = 2;
            this.SchoolYearComboBox.SelectedIndexChanged += new System.EventHandler(this.SchoolYearComboBox_SelectedIndexChanged);
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.headerPanel.Controls.Add(this.titleLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(2);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(850, 75);
            this.headerPanel.TabIndex = 0;
            // 
            // titleLabel
            // 
            this.titleLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.titleLabel.Location = new System.Drawing.Point(265, 17);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(304, 41);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Student Grade Entry";
            // 
            // footerPanel
            // 
            this.footerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.footerPanel.Controls.Add(this.SaveButton);
            this.footerPanel.Controls.Add(this.CancelButton);
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Location = new System.Drawing.Point(0, 530);
            this.footerPanel.Margin = new System.Windows.Forms.Padding(2);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Padding = new System.Windows.Forms.Padding(8);
            this.footerPanel.Size = new System.Drawing.Size(850, 48);
            this.footerPanel.TabIndex = 2;
            // 
            // SaveButton
            // 
            this.SaveButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.SaveButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.SaveButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SaveButton.FlatAppearance.BorderSize = 0;
            this.SaveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SaveButton.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SaveButton.ForeColor = System.Drawing.Color.White;
            this.SaveButton.Location = new System.Drawing.Point(314, 12);
            this.SaveButton.Margin = new System.Windows.Forms.Padding(2);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(90, 34);
            this.SaveButton.TabIndex = 5;
            this.SaveButton.Text = "Save";
            this.SaveButton.UseVisualStyleBackColor = false;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // CancelButton
            // 
            this.CancelButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.CancelButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.CancelButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CancelButton.FlatAppearance.BorderSize = 0;
            this.CancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CancelButton.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancelButton.ForeColor = System.Drawing.Color.White;
            this.CancelButton.Location = new System.Drawing.Point(436, 12);
            this.CancelButton.Margin = new System.Windows.Forms.Padding(2);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(90, 34);
            this.CancelButton.TabIndex = 6;
            this.CancelButton.Text = "Cancel";
            this.CancelButton.UseVisualStyleBackColor = false;
            this.CancelButton.Click += new System.EventHandler(this.CancelButton_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 578);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 10, 0);
            this.statusStrip.Size = new System.Drawing.Size(850, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 3;
            this.statusStrip.Text = "statusStrip1";
            // 
            // statusLabel
            // 
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(39, 17);
            this.statusLabel.Text = "Ready";
            // 
            // StudentGradeEntry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 600);
            this.Controls.Add(this.mainPanel);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(700, 500);
            this.Name = "StudentGradeEntry";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Student Grade Entry";
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            this.gradesGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.GradesDataGridView)).EndInit();
            this.studentInfoPanel.ResumeLayout(false);
            this.studentInfoTableLayout.ResumeLayout(false);
            this.studentInfoTableLayout.PerformLayout();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.footerPanel.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Panel footerPanel;
        private System.Windows.Forms.Button SaveButton;
        private System.Windows.Forms.Button CancelButton;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.Panel studentInfoPanel;
        private System.Windows.Forms.TableLayoutPanel studentInfoTableLayout;
        private System.Windows.Forms.Label labelIdNumber;
        private System.Windows.Forms.TextBox IdNumberTextBox;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label NameLabel;
        private System.Windows.Forms.Label labelCourse;
        private System.Windows.Forms.Label CourseLabel;
        private System.Windows.Forms.GroupBox gradesGroupBox;
        private System.Windows.Forms.DataGridView GradesDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn EDPCodeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubjectCodeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DescriptionColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GradeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RemarksColumn;
        private System.Windows.Forms.Label labelSchoolYear;
        private System.Windows.Forms.ComboBox SchoolYearComboBox;
    }
}