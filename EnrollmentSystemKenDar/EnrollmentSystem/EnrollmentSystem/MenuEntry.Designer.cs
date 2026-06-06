namespace EnrollmentSystem
{
    partial class MenuEntry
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
            this.cardContainer = new System.Windows.Forms.TableLayoutPanel();
            this.studentCard = new System.Windows.Forms.Panel();
            this.studentCardLabel = new System.Windows.Forms.Label();
            this.studentCardDescription = new System.Windows.Forms.Label();
            this.StudentEntryButton = new System.Windows.Forms.Button();
            this.subjectCard = new System.Windows.Forms.Panel();
            this.subjectCardLabel = new System.Windows.Forms.Label();
            this.subjectCardDescription = new System.Windows.Forms.Label();
            this.SubjectEntryButton = new System.Windows.Forms.Button();
            this.scheduleCard = new System.Windows.Forms.Panel();
            this.scheduleCardLabel = new System.Windows.Forms.Label();
            this.scheduleCardDescription = new System.Windows.Forms.Label();
            this.SubjectScheduleEntryButton = new System.Windows.Forms.Button();
            this.StudentEnrollmentEntryButton = new System.Windows.Forms.Button();
            this.gradeCard = new System.Windows.Forms.Panel();
            this.gradeCardLabel = new System.Windows.Forms.Label();
            this.gradeCardDescription = new System.Windows.Forms.Label();
            this.StudentGradeEntryButton = new System.Windows.Forms.Button();
            this.enrollmentCard = new System.Windows.Forms.Panel();
            this.enrollmentCardLabel = new System.Windows.Forms.Label();
            this.enrollmentCardDescription = new System.Windows.Forms.Label();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.ExitButton = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.mainPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.cardContainer.SuspendLayout();
            this.studentCard.SuspendLayout();
            this.subjectCard.SuspendLayout();
            this.scheduleCard.SuspendLayout();
            this.gradeCard.SuspendLayout();
            this.enrollmentCard.SuspendLayout();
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
            this.mainPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(842, 673);
            this.mainPanel.TabIndex = 0;
            // 
            // contentPanel
            // 
            this.contentPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.contentPanel.Controls.Add(this.cardContainer);
            this.contentPanel.Location = new System.Drawing.Point(0, 92);
            this.contentPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new System.Windows.Forms.Padding(30, 8, 30, 8);
            this.contentPanel.Size = new System.Drawing.Size(842, 527);
            this.contentPanel.TabIndex = 8;
            // 
            // cardContainer
            // 
            this.cardContainer.ColumnCount = 2;
            this.cardContainer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.cardContainer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.cardContainer.Controls.Add(this.studentCard, 0, 0);
            this.cardContainer.Controls.Add(this.subjectCard, 1, 0);
            this.cardContainer.Controls.Add(this.scheduleCard, 0, 1);
            this.cardContainer.Controls.Add(this.enrollmentCard, 1, 1);
            this.cardContainer.Controls.Add(this.gradeCard, 0, 2);
            this.cardContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardContainer.Location = new System.Drawing.Point(30, 8);
            this.cardContainer.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cardContainer.Name = "cardContainer";
            this.cardContainer.RowCount = 3;
            this.cardContainer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.cardContainer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.cardContainer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.cardContainer.Size = new System.Drawing.Size(782, 511);
            this.cardContainer.TabIndex = 0;
            // 
            // studentCard
            // 
            this.studentCard.BackColor = System.Drawing.Color.White;
            this.studentCard.Controls.Add(this.studentCardLabel);
            this.studentCard.Controls.Add(this.studentCardDescription);
            this.studentCard.Controls.Add(this.StudentEntryButton);
            this.studentCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.studentCard.Location = new System.Drawing.Point(11, 12);
            this.studentCard.Margin = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.studentCard.Name = "studentCard";
            this.studentCard.Padding = new System.Windows.Forms.Padding(15, 16, 15, 16);
            this.studentCard.Size = new System.Drawing.Size(369, 146);
            this.studentCard.TabIndex = 0;
            // 
            // studentCardLabel
            // 
            this.studentCardLabel.AutoSize = true;
            this.studentCardLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentCardLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.studentCardLabel.Location = new System.Drawing.Point(15, 16);
            this.studentCardLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.studentCardLabel.Name = "studentCardLabel";
            this.studentCardLabel.Size = new System.Drawing.Size(157, 25);
            this.studentCardLabel.TabIndex = 0;
            this.studentCardLabel.Text = "STUDENT ENTRY";
            // 
            // studentCardDescription
            // 
            this.studentCardDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.studentCardDescription.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentCardDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.studentCardDescription.Location = new System.Drawing.Point(15, 53);
            this.studentCardDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.studentCardDescription.Name = "studentCardDescription";
            this.studentCardDescription.Size = new System.Drawing.Size(339, 41);
            this.studentCardDescription.TabIndex = 1;
            this.studentCardDescription.Text = "Add, edit, or remove student records. Manage personal information, contact detail" +
    "s, and academic status.";
            // 
            // StudentEntryButton
            // 
            this.StudentEntryButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.StudentEntryButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(255)))));
            this.StudentEntryButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StudentEntryButton.FlatAppearance.BorderSize = 0;
            this.StudentEntryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StudentEntryButton.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentEntryButton.ForeColor = System.Drawing.Color.White;
            this.StudentEntryButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.StudentEntryButton.Location = new System.Drawing.Point(15, 89);
            this.StudentEntryButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.StudentEntryButton.Name = "StudentEntryButton";
            this.StudentEntryButton.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.StudentEntryButton.Size = new System.Drawing.Size(339, 41);
            this.StudentEntryButton.TabIndex = 2;
            this.StudentEntryButton.Text = "  Manage Students";
            this.StudentEntryButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.StudentEntryButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.StudentEntryButton.UseVisualStyleBackColor = false;
            this.StudentEntryButton.Click += new System.EventHandler(this.StudentEntryButton_Click);
            // 
            // subjectCard
            // 
            this.subjectCard.BackColor = System.Drawing.Color.White;
            this.subjectCard.Controls.Add(this.subjectCardLabel);
            this.subjectCard.Controls.Add(this.subjectCardDescription);
            this.subjectCard.Controls.Add(this.SubjectEntryButton);
            this.subjectCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.subjectCard.Location = new System.Drawing.Point(402, 12);
            this.subjectCard.Margin = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.subjectCard.Name = "subjectCard";
            this.subjectCard.Padding = new System.Windows.Forms.Padding(15, 16, 15, 16);
            this.subjectCard.Size = new System.Drawing.Size(369, 146);
            this.subjectCard.TabIndex = 1;
            // 
            // subjectCardLabel
            // 
            this.subjectCardLabel.AutoSize = true;
            this.subjectCardLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subjectCardLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.subjectCardLabel.Location = new System.Drawing.Point(15, 16);
            this.subjectCardLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.subjectCardLabel.Name = "subjectCardLabel";
            this.subjectCardLabel.Size = new System.Drawing.Size(149, 25);
            this.subjectCardLabel.TabIndex = 0;
            this.subjectCardLabel.Text = "SUBJECT ENTRY";
            // 
            // subjectCardDescription
            // 
            this.subjectCardDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.subjectCardDescription.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subjectCardDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.subjectCardDescription.Location = new System.Drawing.Point(15, 53);
            this.subjectCardDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.subjectCardDescription.Name = "subjectCardDescription";
            this.subjectCardDescription.Size = new System.Drawing.Size(339, 41);
            this.subjectCardDescription.TabIndex = 1;
            this.subjectCardDescription.Text = "Create and modify subject offerings. Define course codes, descriptions, credit ho" +
    "urs, and prerequisites.";
            // 
            // SubjectEntryButton
            // 
            this.SubjectEntryButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SubjectEntryButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(255)))));
            this.SubjectEntryButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SubjectEntryButton.FlatAppearance.BorderSize = 0;
            this.SubjectEntryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SubjectEntryButton.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubjectEntryButton.ForeColor = System.Drawing.Color.White;
            this.SubjectEntryButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SubjectEntryButton.Location = new System.Drawing.Point(15, 89);
            this.SubjectEntryButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.SubjectEntryButton.Name = "SubjectEntryButton";
            this.SubjectEntryButton.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.SubjectEntryButton.Size = new System.Drawing.Size(339, 41);
            this.SubjectEntryButton.TabIndex = 2;
            this.SubjectEntryButton.Text = "  Manage Subjects";
            this.SubjectEntryButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SubjectEntryButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.SubjectEntryButton.UseVisualStyleBackColor = false;
            this.SubjectEntryButton.Click += new System.EventHandler(this.SubjectEntryButton_Click);
            // 
            // scheduleCard
            // 
            this.scheduleCard.BackColor = System.Drawing.Color.White;
            this.scheduleCard.Controls.Add(this.scheduleCardLabel);
            this.scheduleCard.Controls.Add(this.scheduleCardDescription);
            this.scheduleCard.Controls.Add(this.SubjectScheduleEntryButton);
            this.scheduleCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scheduleCard.Location = new System.Drawing.Point(11, 182);
            this.scheduleCard.Margin = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.scheduleCard.Name = "scheduleCard";
            this.scheduleCard.Padding = new System.Windows.Forms.Padding(15, 16, 15, 16);
            this.scheduleCard.Size = new System.Drawing.Size(369, 146);
            this.scheduleCard.TabIndex = 2;
            // 
            // scheduleCardLabel
            // 
            this.scheduleCardLabel.AutoSize = true;
            this.scheduleCardLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.scheduleCardLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.scheduleCardLabel.Location = new System.Drawing.Point(15, 16);
            this.scheduleCardLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.scheduleCardLabel.Name = "scheduleCardLabel";
            this.scheduleCardLabel.Size = new System.Drawing.Size(246, 25);
            this.scheduleCardLabel.TabIndex = 0;
            this.scheduleCardLabel.Text = "SUBJECT SCHEDULE ENTRY";
            // 
            // scheduleCardDescription
            // 
            this.scheduleCardDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.scheduleCardDescription.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.scheduleCardDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.scheduleCardDescription.Location = new System.Drawing.Point(15, 53);
            this.scheduleCardDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.scheduleCardDescription.Name = "scheduleCardDescription";
            this.scheduleCardDescription.Size = new System.Drawing.Size(339, 41);
            this.scheduleCardDescription.TabIndex = 1;
            this.scheduleCardDescription.Text = "Create and manage subject schedules. Assign classrooms, time slots, and instructo" +
    "rs to specific subjects.";
            // 
            // SubjectScheduleEntryButton
            // 
            this.SubjectScheduleEntryButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SubjectScheduleEntryButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(255)))));
            this.SubjectScheduleEntryButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SubjectScheduleEntryButton.FlatAppearance.BorderSize = 0;
            this.SubjectScheduleEntryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SubjectScheduleEntryButton.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubjectScheduleEntryButton.ForeColor = System.Drawing.Color.White;
            this.SubjectScheduleEntryButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SubjectScheduleEntryButton.Location = new System.Drawing.Point(15, 89);
            this.SubjectScheduleEntryButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.SubjectScheduleEntryButton.Name = "SubjectScheduleEntryButton";
            this.SubjectScheduleEntryButton.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.SubjectScheduleEntryButton.Size = new System.Drawing.Size(339, 41);
            this.SubjectScheduleEntryButton.TabIndex = 2;
            this.SubjectScheduleEntryButton.Text = "  Manage Schedules";
            this.SubjectScheduleEntryButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SubjectScheduleEntryButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.SubjectScheduleEntryButton.UseVisualStyleBackColor = false;
            this.SubjectScheduleEntryButton.Click += new System.EventHandler(this.SubjectScheduleEntryButton_Click);
            // 
            // StudentEnrollmentEntryButton
            // 
            this.StudentEnrollmentEntryButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.StudentEnrollmentEntryButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(255)))));
            this.StudentEnrollmentEntryButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StudentEnrollmentEntryButton.FlatAppearance.BorderSize = 0;
            this.StudentEnrollmentEntryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StudentEnrollmentEntryButton.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentEnrollmentEntryButton.ForeColor = System.Drawing.Color.White;
            this.StudentEnrollmentEntryButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.StudentEnrollmentEntryButton.Location = new System.Drawing.Point(15, 89);
            this.StudentEnrollmentEntryButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.StudentEnrollmentEntryButton.Name = "StudentEnrollmentEntryButton";
            this.StudentEnrollmentEntryButton.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.StudentEnrollmentEntryButton.Size = new System.Drawing.Size(339, 41);
            this.StudentEnrollmentEntryButton.TabIndex = 2;
            this.StudentEnrollmentEntryButton.Text = "  Process Enrollments";
            this.StudentEnrollmentEntryButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.StudentEnrollmentEntryButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.StudentEnrollmentEntryButton.UseVisualStyleBackColor = false;
            this.StudentEnrollmentEntryButton.Click += new System.EventHandler(this.StudentEnrollmentEntryButton_Click);
            // 
            // gradeCard
            // 
            this.gradeCard.BackColor = System.Drawing.Color.White;
            this.gradeCard.Controls.Add(this.gradeCardLabel);
            this.gradeCard.Controls.Add(this.gradeCardDescription);
            this.gradeCard.Controls.Add(this.StudentGradeEntryButton);
            this.gradeCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gradeCard.Location = new System.Drawing.Point(11, 352);
            this.gradeCard.Margin = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.gradeCard.Name = "gradeCard";
            this.gradeCard.Padding = new System.Windows.Forms.Padding(15, 16, 15, 16);
            this.gradeCard.Size = new System.Drawing.Size(369, 147);
            this.gradeCard.TabIndex = 4;
            // 
            // gradeCardLabel
            // 
            this.gradeCardLabel.AutoSize = true;
            this.gradeCardLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gradeCardLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.gradeCardLabel.Location = new System.Drawing.Point(15, 16);
            this.gradeCardLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.gradeCardLabel.Name = "gradeCardLabel";
            this.gradeCardLabel.Size = new System.Drawing.Size(224, 25);
            this.gradeCardLabel.TabIndex = 0;
            this.gradeCardLabel.Text = "STUDENT GRADE ENTRY";
            // 
            // gradeCardDescription
            // 
            this.gradeCardDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gradeCardDescription.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gradeCardDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.gradeCardDescription.Location = new System.Drawing.Point(15, 53);
            this.gradeCardDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.gradeCardDescription.Name = "gradeCardDescription";
            this.gradeCardDescription.Size = new System.Drawing.Size(339, 41);
            this.gradeCardDescription.TabIndex = 1;
            this.gradeCardDescription.Text = "Input and manage student grades for enrolled subjects. View academic performance." +
    "";
            // 
            // StudentGradeEntryButton
            // 
            this.StudentGradeEntryButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.StudentGradeEntryButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(98)))), ((int)(((byte)(255)))));
            this.StudentGradeEntryButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StudentGradeEntryButton.FlatAppearance.BorderSize = 0;
            this.StudentGradeEntryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StudentGradeEntryButton.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentGradeEntryButton.ForeColor = System.Drawing.Color.White;
            this.StudentGradeEntryButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.StudentGradeEntryButton.Location = new System.Drawing.Point(15, 90);
            this.StudentGradeEntryButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.StudentGradeEntryButton.Name = "StudentGradeEntryButton";
            this.StudentGradeEntryButton.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.StudentGradeEntryButton.Size = new System.Drawing.Size(339, 41);
            this.StudentGradeEntryButton.TabIndex = 2;
            this.StudentGradeEntryButton.Text = "  Manage Grades";
            this.StudentGradeEntryButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.StudentGradeEntryButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.StudentGradeEntryButton.UseVisualStyleBackColor = false;
            this.StudentGradeEntryButton.Click += new System.EventHandler(this.StudentGradeEntryButton_Click);
            // 
            // enrollmentCard
            // 
            this.enrollmentCard.BackColor = System.Drawing.Color.White;
            this.enrollmentCard.Controls.Add(this.enrollmentCardLabel);
            this.enrollmentCard.Controls.Add(this.enrollmentCardDescription);
            this.enrollmentCard.Controls.Add(this.StudentEnrollmentEntryButton);
            this.enrollmentCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.enrollmentCard.Location = new System.Drawing.Point(402, 182);
            this.enrollmentCard.Margin = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.enrollmentCard.Name = "enrollmentCard";
            this.enrollmentCard.Padding = new System.Windows.Forms.Padding(15, 16, 15, 16);
            this.enrollmentCard.Size = new System.Drawing.Size(369, 146);
            this.enrollmentCard.TabIndex = 3;
            // 
            // enrollmentCardLabel
            // 
            this.enrollmentCardLabel.AutoSize = true;
            this.enrollmentCardLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.enrollmentCardLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.enrollmentCardLabel.Location = new System.Drawing.Point(15, 16);
            this.enrollmentCardLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.enrollmentCardLabel.Name = "enrollmentCardLabel";
            this.enrollmentCardLabel.Size = new System.Drawing.Size(284, 25);
            this.enrollmentCardLabel.TabIndex = 0;
            this.enrollmentCardLabel.Text = "STUDENT ENROLLMENT ENTRY";
            // 
            // enrollmentCardDescription
            // 
            this.enrollmentCardDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.enrollmentCardDescription.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.enrollmentCardDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.enrollmentCardDescription.Location = new System.Drawing.Point(15, 53);
            this.enrollmentCardDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.enrollmentCardDescription.Name = "enrollmentCardDescription";
            this.enrollmentCardDescription.Size = new System.Drawing.Size(339, 41);
            this.enrollmentCardDescription.TabIndex = 1;
            this.enrollmentCardDescription.Text = "Process student enrollments. Register students for classes, manage course selecti" +
    "ons, and update enrollment status.";
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.headerPanel.Controls.Add(this.titleLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(842, 98);
            this.headerPanel.TabIndex = 7;
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.titleLabel.Location = new System.Drawing.Point(193, 28);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(400, 41);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "Student Enrollment System";
            // 
            // footerPanel
            // 
            this.footerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.footerPanel.Controls.Add(this.ExitButton);
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Location = new System.Drawing.Point(0, 613);
            this.footerPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Size = new System.Drawing.Size(842, 38);
            this.footerPanel.TabIndex = 9;
            this.footerPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.footerPanel_Paint);
            // 
            // ExitButton
            // 
            this.ExitButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.ExitButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.ExitButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ExitButton.FlatAppearance.BorderSize = 0;
            this.ExitButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitButton.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExitButton.ForeColor = System.Drawing.Color.White;
            this.ExitButton.Location = new System.Drawing.Point(754, 2);
            this.ExitButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.Size = new System.Drawing.Size(88, 36);
            this.ExitButton.TabIndex = 1;
            this.ExitButton.Text = "Exit";
            this.ExitButton.UseVisualStyleBackColor = false;
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 651);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 10, 0);
            this.statusStrip.Size = new System.Drawing.Size(842, 22);
            this.statusStrip.TabIndex = 10;
            this.statusStrip.Text = "statusStrip1";
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(39, 17);
            this.statusLabel.Text = "Ready";
            // 
            // MenuEntry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(842, 673);
            this.Controls.Add(this.mainPanel);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MinimumSize = new System.Drawing.Size(754, 591);
            this.Name = "MenuEntry";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Student Enrollment System";
            this.Load += new System.EventHandler(this.LoginController_Load);
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            this.cardContainer.ResumeLayout(false);
            this.studentCard.ResumeLayout(false);
            this.studentCard.PerformLayout();
            this.subjectCard.ResumeLayout(false);
            this.subjectCard.PerformLayout();
            this.scheduleCard.ResumeLayout(false);
            this.scheduleCard.PerformLayout();
            this.gradeCard.ResumeLayout(false);
            this.gradeCard.PerformLayout();
            this.enrollmentCard.ResumeLayout(false);
            this.enrollmentCard.PerformLayout();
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
        private System.Windows.Forms.TableLayoutPanel cardContainer;
        private System.Windows.Forms.Panel studentCard;
        private System.Windows.Forms.Label studentCardLabel;
        private System.Windows.Forms.Label studentCardDescription;
        private System.Windows.Forms.Button StudentEntryButton;
        private System.Windows.Forms.Panel subjectCard;
        private System.Windows.Forms.Label subjectCardLabel;
        private System.Windows.Forms.Label subjectCardDescription;
        private System.Windows.Forms.Button SubjectEntryButton;
        private System.Windows.Forms.Panel scheduleCard;
        private System.Windows.Forms.Label scheduleCardLabel;
        private System.Windows.Forms.Label scheduleCardDescription;
        private System.Windows.Forms.Button SubjectScheduleEntryButton;
        private System.Windows.Forms.Panel enrollmentCard;
        private System.Windows.Forms.Label enrollmentCardLabel;
        private System.Windows.Forms.Label enrollmentCardDescription;
        private System.Windows.Forms.Button StudentEnrollmentEntryButton;
        private System.Windows.Forms.Panel gradeCard; // New
        private System.Windows.Forms.Label gradeCardLabel; // New
        private System.Windows.Forms.Label gradeCardDescription; // New
        private System.Windows.Forms.Button StudentGradeEntryButton; // New
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Panel footerPanel;
        private System.Windows.Forms.Button ExitButton;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    }
}