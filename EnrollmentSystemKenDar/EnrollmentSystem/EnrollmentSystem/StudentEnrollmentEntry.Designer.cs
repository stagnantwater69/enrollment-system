namespace EnrollmentSystem
{
    partial class StudentEnrollmentEntry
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
            this.subjectPanel = new System.Windows.Forms.Panel();
            this.labelSubjects = new System.Windows.Forms.Label();
            this.SubjectDataGridView = new System.Windows.Forms.DataGridView();
            this.EdpCodeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SubjectCodeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StartTimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EndTimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DaysColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RoomColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UnitsColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RemoveColumn = new System.Windows.Forms.DataGridViewButtonColumn();
            this.summaryPanel = new System.Windows.Forms.Panel();
            this.labelTotalUnits = new System.Windows.Forms.Label();
            this.TotalUnitsTextBox = new System.Windows.Forms.TextBox();
            this.labelEncodedBy = new System.Windows.Forms.Label();
            this.EncodedByTextBox = new System.Windows.Forms.TextBox();
            this.labelDate = new System.Windows.Forms.Label();
            this.DateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.formLayoutTable = new System.Windows.Forms.TableLayoutPanel();
            this.labelIdNumber = new System.Windows.Forms.Label();
            this.IdNumberTextBox = new System.Windows.Forms.TextBox();
            this.labelName = new System.Windows.Forms.Label();
            this.NameTextBox = new System.Windows.Forms.TextBox();
            this.labelCourse = new System.Windows.Forms.Label();
            this.CourseTextBox = new System.Windows.Forms.TextBox();
            this.labelYear = new System.Windows.Forms.Label();
            this.YearTextBox = new System.Windows.Forms.TextBox();
            this.labelEdpCode = new System.Windows.Forms.Label();
            this.EdpCodeTextBox = new System.Windows.Forms.TextBox();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.SaveButton = new System.Windows.Forms.Button();
            this.CancelButton = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.mainPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.subjectPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SubjectDataGridView)).BeginInit();
            this.summaryPanel.SuspendLayout();
            this.formLayoutTable.SuspendLayout();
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
            this.mainPanel.Size = new System.Drawing.Size(873, 609);
            this.mainPanel.TabIndex = 0;
            // 
            // contentPanel
            // 
            this.contentPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.contentPanel.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.contentPanel.Controls.Add(this.subjectPanel);
            this.contentPanel.Controls.Add(this.summaryPanel);
            this.contentPanel.Controls.Add(this.formLayoutTable);
            this.contentPanel.Location = new System.Drawing.Point(0, 65);
            this.contentPanel.Margin = new System.Windows.Forms.Padding(2);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new System.Windows.Forms.Padding(22, 24, 22, 24);
            this.contentPanel.Size = new System.Drawing.Size(873, 490);
            this.contentPanel.TabIndex = 1;
            // 
            // subjectPanel
            // 
            this.subjectPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.subjectPanel.BackColor = System.Drawing.SystemColors.Control;
            this.subjectPanel.Controls.Add(this.labelSubjects);
            this.subjectPanel.Controls.Add(this.SubjectDataGridView);
            this.subjectPanel.Location = new System.Drawing.Point(22, 205);
            this.subjectPanel.Margin = new System.Windows.Forms.Padding(2);
            this.subjectPanel.Name = "subjectPanel";
            this.subjectPanel.Padding = new System.Windows.Forms.Padding(15, 16, 15, 16);
            this.subjectPanel.Size = new System.Drawing.Size(829, 201);
            this.subjectPanel.TabIndex = 1;
            // 
            // labelSubjects
            // 
            this.labelSubjects.AutoSize = true;
            this.labelSubjects.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSubjects.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.labelSubjects.Location = new System.Drawing.Point(15, 16);
            this.labelSubjects.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelSubjects.Name = "labelSubjects";
            this.labelSubjects.Size = new System.Drawing.Size(72, 21);
            this.labelSubjects.TabIndex = 0;
            this.labelSubjects.Text = "Subjects";
            // 
            // SubjectDataGridView
            // 
            this.SubjectDataGridView.AllowUserToAddRows = false;
            this.SubjectDataGridView.AllowUserToDeleteRows = false;
            this.SubjectDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SubjectDataGridView.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.SubjectDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.SubjectDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.EdpCodeColumn,
            this.SubjectCodeColumn,
            this.StartTimeColumn,
            this.EndTimeColumn,
            this.DaysColumn,
            this.RoomColumn,
            this.UnitsColumn,
            this.RemoveColumn});
            this.SubjectDataGridView.Location = new System.Drawing.Point(15, 49);
            this.SubjectDataGridView.Margin = new System.Windows.Forms.Padding(2);
            this.SubjectDataGridView.Name = "SubjectDataGridView";
            this.SubjectDataGridView.ReadOnly = true;
            this.SubjectDataGridView.RowHeadersVisible = false;
            this.SubjectDataGridView.RowHeadersWidth = 51;
            this.SubjectDataGridView.RowTemplate.Height = 24;
            this.SubjectDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.SubjectDataGridView.Size = new System.Drawing.Size(799, 136);
            this.SubjectDataGridView.TabIndex = 6;
            // 
            // EdpCodeColumn
            // 
            this.EdpCodeColumn.HeaderText = "EDP Code";
            this.EdpCodeColumn.MinimumWidth = 6;
            this.EdpCodeColumn.Name = "EdpCodeColumn";
            this.EdpCodeColumn.ReadOnly = true;
            this.EdpCodeColumn.Width = 125;
            // 
            // SubjectCodeColumn
            // 
            this.SubjectCodeColumn.HeaderText = "Subject Code";
            this.SubjectCodeColumn.MinimumWidth = 6;
            this.SubjectCodeColumn.Name = "SubjectCodeColumn";
            this.SubjectCodeColumn.ReadOnly = true;
            this.SubjectCodeColumn.Width = 120;
            // 
            // StartTimeColumn
            // 
            this.StartTimeColumn.HeaderText = "Start Time";
            this.StartTimeColumn.MinimumWidth = 6;
            this.StartTimeColumn.Name = "StartTimeColumn";
            this.StartTimeColumn.ReadOnly = true;
            this.StartTimeColumn.Width = 125;
            // 
            // EndTimeColumn
            // 
            this.EndTimeColumn.HeaderText = "End Time";
            this.EndTimeColumn.MinimumWidth = 6;
            this.EndTimeColumn.Name = "EndTimeColumn";
            this.EndTimeColumn.ReadOnly = true;
            this.EndTimeColumn.Width = 125;
            // 
            // DaysColumn
            // 
            this.DaysColumn.HeaderText = "Days";
            this.DaysColumn.MinimumWidth = 6;
            this.DaysColumn.Name = "DaysColumn";
            this.DaysColumn.ReadOnly = true;
            this.DaysColumn.Width = 80;
            // 
            // RoomColumn
            // 
            this.RoomColumn.HeaderText = "Room";
            this.RoomColumn.MinimumWidth = 6;
            this.RoomColumn.Name = "RoomColumn";
            this.RoomColumn.ReadOnly = true;
            this.RoomColumn.Width = 80;
            // 
            // UnitsColumn
            // 
            this.UnitsColumn.HeaderText = "Units";
            this.UnitsColumn.MinimumWidth = 6;
            this.UnitsColumn.Name = "UnitsColumn";
            this.UnitsColumn.ReadOnly = true;
            this.UnitsColumn.Width = 60;
            // 
            // RemoveColumn
            // 
            this.RemoveColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RemoveColumn.HeaderText = "Action";
            this.RemoveColumn.MinimumWidth = 80;
            this.RemoveColumn.Name = "RemoveColumn";
            this.RemoveColumn.ReadOnly = true;
            this.RemoveColumn.Text = "Remove";
            this.RemoveColumn.UseColumnTextForButtonValue = true;
            this.RemoveColumn.Width = 80;
            // 
            // summaryPanel
            // 
            this.summaryPanel.BackColor = System.Drawing.SystemColors.Control;
            this.summaryPanel.Controls.Add(this.labelTotalUnits);
            this.summaryPanel.Controls.Add(this.TotalUnitsTextBox);
            this.summaryPanel.Controls.Add(this.labelEncodedBy);
            this.summaryPanel.Controls.Add(this.EncodedByTextBox);
            this.summaryPanel.Controls.Add(this.labelDate);
            this.summaryPanel.Controls.Add(this.DateTimePicker);
            this.summaryPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.summaryPanel.Location = new System.Drawing.Point(22, 417);
            this.summaryPanel.Margin = new System.Windows.Forms.Padding(2);
            this.summaryPanel.Name = "summaryPanel";
            this.summaryPanel.Padding = new System.Windows.Forms.Padding(15, 16, 15, 16);
            this.summaryPanel.Size = new System.Drawing.Size(829, 49);
            this.summaryPanel.TabIndex = 2;
            // 
            // labelTotalUnits
            // 
            this.labelTotalUnits.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTotalUnits.AutoSize = true;
            this.labelTotalUnits.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalUnits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.labelTotalUnits.Location = new System.Drawing.Point(649, 16);
            this.labelTotalUnits.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTotalUnits.Name = "labelTotalUnits";
            this.labelTotalUnits.Size = new System.Drawing.Size(77, 19);
            this.labelTotalUnits.TabIndex = 12;
            this.labelTotalUnits.Text = "Total Units:";
            this.labelTotalUnits.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TotalUnitsTextBox
            // 
            this.TotalUnitsTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.TotalUnitsTextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalUnitsTextBox.Location = new System.Drawing.Point(723, 14);
            this.TotalUnitsTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.TotalUnitsTextBox.Name = "TotalUnitsTextBox";
            this.TotalUnitsTextBox.ReadOnly = true;
            this.TotalUnitsTextBox.Size = new System.Drawing.Size(91, 26);
            this.TotalUnitsTextBox.TabIndex = 9;
            // 
            // labelEncodedBy
            // 
            this.labelEncodedBy.AutoSize = true;
            this.labelEncodedBy.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEncodedBy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.labelEncodedBy.Location = new System.Drawing.Point(15, 16);
            this.labelEncodedBy.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelEncodedBy.Name = "labelEncodedBy";
            this.labelEncodedBy.Size = new System.Drawing.Size(83, 19);
            this.labelEncodedBy.TabIndex = 13;
            this.labelEncodedBy.Text = "Encoded By:";
            this.labelEncodedBy.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // EncodedByTextBox
            // 
            this.EncodedByTextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EncodedByTextBox.Location = new System.Drawing.Point(98, 14);
            this.EncodedByTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.EncodedByTextBox.Name = "EncodedByTextBox";
            this.EncodedByTextBox.Size = new System.Drawing.Size(114, 26);
            this.EncodedByTextBox.TabIndex = 7;
            // 
            // labelDate
            // 
            this.labelDate.AutoSize = true;
            this.labelDate.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.labelDate.Location = new System.Drawing.Point(225, 16);
            this.labelDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelDate.Name = "labelDate";
            this.labelDate.Size = new System.Drawing.Size(41, 19);
            this.labelDate.TabIndex = 14;
            this.labelDate.Text = "Date:";
            this.labelDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // DateTimePicker
            // 
            this.DateTimePicker.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.DateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DateTimePicker.Location = new System.Drawing.Point(267, 14);
            this.DateTimePicker.Margin = new System.Windows.Forms.Padding(2);
            this.DateTimePicker.Name = "DateTimePicker";
            this.DateTimePicker.Size = new System.Drawing.Size(114, 26);
            this.DateTimePicker.TabIndex = 8;
            this.DateTimePicker.ValueChanged += new System.EventHandler(this.DateTimePicker_ValueChanged);
            // 
            // formLayoutTable
            // 
            this.formLayoutTable.BackColor = System.Drawing.SystemColors.Control;
            this.formLayoutTable.ColumnCount = 4;
            this.formLayoutTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.formLayoutTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.formLayoutTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.formLayoutTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.formLayoutTable.Controls.Add(this.labelIdNumber, 0, 0);
            this.formLayoutTable.Controls.Add(this.IdNumberTextBox, 1, 0);
            this.formLayoutTable.Controls.Add(this.labelName, 0, 1);
            this.formLayoutTable.Controls.Add(this.NameTextBox, 1, 1);
            this.formLayoutTable.Controls.Add(this.labelCourse, 0, 2);
            this.formLayoutTable.Controls.Add(this.CourseTextBox, 1, 2);
            this.formLayoutTable.Controls.Add(this.labelYear, 2, 2);
            this.formLayoutTable.Controls.Add(this.YearTextBox, 3, 2);
            this.formLayoutTable.Controls.Add(this.labelEdpCode, 0, 3);
            this.formLayoutTable.Controls.Add(this.EdpCodeTextBox, 1, 3);
            this.formLayoutTable.Dock = System.Windows.Forms.DockStyle.Top;
            this.formLayoutTable.Location = new System.Drawing.Point(22, 24);
            this.formLayoutTable.Margin = new System.Windows.Forms.Padding(2);
            this.formLayoutTable.Name = "formLayoutTable";
            this.formLayoutTable.Padding = new System.Windows.Forms.Padding(15, 16, 15, 16);
            this.formLayoutTable.RowCount = 4;
            this.formLayoutTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.formLayoutTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.formLayoutTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.formLayoutTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.formLayoutTable.Size = new System.Drawing.Size(829, 179);
            this.formLayoutTable.TabIndex = 0;
            // 
            // labelIdNumber
            // 
            this.labelIdNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labelIdNumber.AutoSize = true;
            this.labelIdNumber.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelIdNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.labelIdNumber.Location = new System.Drawing.Point(17, 27);
            this.labelIdNumber.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelIdNumber.Name = "labelIdNumber";
            this.labelIdNumber.Size = new System.Drawing.Size(108, 19);
            this.labelIdNumber.TabIndex = 0;
            this.labelIdNumber.Text = "ID Number:";
            this.labelIdNumber.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // IdNumberTextBox
            // 
            this.IdNumberTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.IdNumberTextBox.BackColor = System.Drawing.Color.White;
            this.IdNumberTextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IdNumberTextBox.Location = new System.Drawing.Point(129, 23);
            this.IdNumberTextBox.Margin = new System.Windows.Forms.Padding(2, 2, 15, 2);
            this.IdNumberTextBox.Name = "IdNumberTextBox";
            this.IdNumberTextBox.Size = new System.Drawing.Size(281, 26);
            this.IdNumberTextBox.TabIndex = 1;
            this.IdNumberTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.IdNumberTextBox_KeyPress);
            // 
            // labelName
            // 
            this.labelName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labelName.AutoSize = true;
            this.labelName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.labelName.Location = new System.Drawing.Point(17, 68);
            this.labelName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(108, 19);
            this.labelName.TabIndex = 2;
            this.labelName.Text = "Name:";
            this.labelName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // NameTextBox
            // 
            this.NameTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.NameTextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NameTextBox.Location = new System.Drawing.Point(129, 64);
            this.NameTextBox.Margin = new System.Windows.Forms.Padding(2, 2, 15, 2);
            this.NameTextBox.Name = "NameTextBox";
            this.NameTextBox.ReadOnly = true;
            this.NameTextBox.Size = new System.Drawing.Size(281, 26);
            this.NameTextBox.TabIndex = 2;
            // 
            // labelCourse
            // 
            this.labelCourse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labelCourse.AutoSize = true;
            this.labelCourse.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCourse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.labelCourse.Location = new System.Drawing.Point(17, 109);
            this.labelCourse.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelCourse.Name = "labelCourse";
            this.labelCourse.Size = new System.Drawing.Size(108, 19);
            this.labelCourse.TabIndex = 4;
            this.labelCourse.Text = "Course:";
            this.labelCourse.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // CourseTextBox
            // 
            this.CourseTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.CourseTextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CourseTextBox.Location = new System.Drawing.Point(129, 105);
            this.CourseTextBox.Margin = new System.Windows.Forms.Padding(2, 2, 15, 2);
            this.CourseTextBox.Name = "CourseTextBox";
            this.CourseTextBox.ReadOnly = true;
            this.CourseTextBox.Size = new System.Drawing.Size(281, 26);
            this.CourseTextBox.TabIndex = 3;
            // 
            // labelYear
            // 
            this.labelYear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labelYear.AutoSize = true;
            this.labelYear.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.labelYear.Location = new System.Drawing.Point(427, 109);
            this.labelYear.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelYear.Name = "labelYear";
            this.labelYear.Size = new System.Drawing.Size(86, 19);
            this.labelYear.TabIndex = 10;
            this.labelYear.Text = "Year Level:";
            this.labelYear.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // YearTextBox
            // 
            this.YearTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.YearTextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.YearTextBox.Location = new System.Drawing.Point(517, 105);
            this.YearTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.YearTextBox.Name = "YearTextBox";
            this.YearTextBox.ReadOnly = true;
            this.YearTextBox.Size = new System.Drawing.Size(91, 26);
            this.YearTextBox.TabIndex = 4;
            // 
            // labelEdpCode
            // 
            this.labelEdpCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labelEdpCode.AutoSize = true;
            this.labelEdpCode.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEdpCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.labelEdpCode.Location = new System.Drawing.Point(17, 150);
            this.labelEdpCode.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelEdpCode.Name = "labelEdpCode";
            this.labelEdpCode.Size = new System.Drawing.Size(108, 19);
            this.labelEdpCode.TabIndex = 6;
            this.labelEdpCode.Text = "EDP Code:";
            this.labelEdpCode.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // EdpCodeTextBox
            // 
            this.EdpCodeTextBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.EdpCodeTextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EdpCodeTextBox.Location = new System.Drawing.Point(129, 146);
            this.EdpCodeTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.EdpCodeTextBox.Name = "EdpCodeTextBox";
            this.EdpCodeTextBox.Size = new System.Drawing.Size(114, 26);
            this.EdpCodeTextBox.TabIndex = 5;
            this.EdpCodeTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.EdpCodeTextBox_KeyPress);
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.headerPanel.Controls.Add(this.titleLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(2);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(873, 65);
            this.headerPanel.TabIndex = 0;
            // 
            // titleLabel
            // 
            this.titleLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.titleLabel.Location = new System.Drawing.Point(293, 14);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(340, 37);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Student Enrollment Entry";
            // 
            // footerPanel
            // 
            this.footerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.footerPanel.Controls.Add(this.SaveButton);
            this.footerPanel.Controls.Add(this.CancelButton);
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Location = new System.Drawing.Point(0, 533);
            this.footerPanel.Margin = new System.Windows.Forms.Padding(2);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Padding = new System.Windows.Forms.Padding(8);
            this.footerPanel.Size = new System.Drawing.Size(873, 54);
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
            this.SaveButton.Location = new System.Drawing.Point(332, 20);
            this.SaveButton.Margin = new System.Windows.Forms.Padding(2);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(90, 33);
            this.SaveButton.TabIndex = 12;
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
            this.CancelButton.Location = new System.Drawing.Point(453, 20);
            this.CancelButton.Margin = new System.Windows.Forms.Padding(2);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(90, 34);
            this.CancelButton.TabIndex = 13;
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
            this.statusStrip.Location = new System.Drawing.Point(0, 587);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 10, 0);
            this.statusStrip.Size = new System.Drawing.Size(873, 22);
            this.statusStrip.TabIndex = 3;
            this.statusStrip.Text = "statusStrip1";
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(39, 17);
            this.statusLabel.Text = "Ready";
            // 
            // StudentEnrollmentEntry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(873, 609);
            this.Controls.Add(this.mainPanel);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "StudentEnrollmentEntry";
            this.Text = "Student Enrollment Entry";
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            this.subjectPanel.ResumeLayout(false);
            this.subjectPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SubjectDataGridView)).EndInit();
            this.summaryPanel.ResumeLayout(false);
            this.summaryPanel.PerformLayout();
            this.formLayoutTable.ResumeLayout(false);
            this.formLayoutTable.PerformLayout();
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
        private System.Windows.Forms.TableLayoutPanel formLayoutTable;
        private System.Windows.Forms.Label labelIdNumber;
        private System.Windows.Forms.TextBox IdNumberTextBox;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox NameTextBox;
        private System.Windows.Forms.Label labelCourse;
        private System.Windows.Forms.TextBox CourseTextBox;
        private System.Windows.Forms.Label labelYear;
        private System.Windows.Forms.TextBox YearTextBox;
        private System.Windows.Forms.Label labelEdpCode;
        private System.Windows.Forms.TextBox EdpCodeTextBox;
        private System.Windows.Forms.Panel subjectPanel;
        private System.Windows.Forms.Label labelSubjects;
        private System.Windows.Forms.DataGridView SubjectDataGridView;
        private System.Windows.Forms.Panel summaryPanel;
        private System.Windows.Forms.Label labelTotalUnits;
        private System.Windows.Forms.TextBox TotalUnitsTextBox;
        private System.Windows.Forms.Label labelEncodedBy;
        private System.Windows.Forms.TextBox EncodedByTextBox;
        private System.Windows.Forms.Label labelDate;
        private System.Windows.Forms.DateTimePicker DateTimePicker;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Panel footerPanel;
        private System.Windows.Forms.Button SaveButton;
        private System.Windows.Forms.Button CancelButton;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn EdpCodeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubjectCodeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn StartTimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn EndTimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DaysColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RoomColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn UnitsColumn;
        private System.Windows.Forms.DataGridViewButtonColumn RemoveColumn;
    }
}