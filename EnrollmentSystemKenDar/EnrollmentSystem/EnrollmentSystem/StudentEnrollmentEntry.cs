using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace EnrollmentSystem
{
    public partial class StudentEnrollmentEntry : Form
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\School\APPSDEV\New folder\EnrollmentSystemKenDar\EnrollmentSystem\EnrollmentSystem\EnrollmentDataBase.mdf"";Integrated Security=True;Connect Timeout=30;Encrypt=False";
        private bool viewingExistingEnrollment = false;

        public StudentEnrollmentEntry()
        {
            InitializeComponent();
            DateTimePicker.Value = DateTime.Now;
            EncodedByTextBox.Text = Environment.UserName;

            // Register the new CellContentClick event
            this.SubjectDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.SubjectDataGridView_CellContentClick);

            // Ensure the old MouseClick event is not registered or remove it if it was
            // this.SubjectDataGridView.MouseClick -= new System.Windows.Forms.MouseEventHandler(this.SubjectDataGridView_MouseClick); 
        }

        private void IdNumberTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SearchStudent();
                e.Handled = true;
            }
        }

        private void SearchStudent()
        {
            viewingExistingEnrollment = false;
            EdpCodeTextBox.Enabled = true;
            SaveButton.Enabled = true;
            SubjectDataGridView.Rows.Clear();
            TotalUnitsTextBox.Clear();
            NameTextBox.Clear();
            CourseTextBox.Clear();
            YearTextBox.Clear();
            EdpCodeTextBox.Clear();


            if (string.IsNullOrWhiteSpace(IdNumberTextBox.Text))
            {
                MessageBox.Show("Please enter an ID number to search.", "Input Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool studentFound = false;
            string studentCourse = string.Empty;
            long studentIdToSearch;

            if (!long.TryParse(IdNumberTextBox.Text.Trim(), out studentIdToSearch))
            {
                MessageBox.Show("Invalid Student ID format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            using (SqlConnection myConnection = new SqlConnection(connectionString))
            {
                try
                {
                    myConnection.Open();
                    using (SqlCommand myCommand = new SqlCommand("SELECT STFSTUDLNAME, STFSTUDFNAME, STFSTUDMNAME, STFSTUDCOURSE, STFSTUDYEAR FROM STUDENTFILE WHERE STFSTUDID = @STFSTUDID", myConnection))
                    {
                        myCommand.Parameters.AddWithValue("@STFSTUDID", studentIdToSearch);
                        using (SqlDataReader myDataReader = myCommand.ExecuteReader())
                        {
                            if (myDataReader.Read())
                            {
                                NameTextBox.Text = $"{myDataReader["STFSTUDLNAME"]}, {myDataReader["STFSTUDFNAME"]} {myDataReader["STFSTUDMNAME"]}";
                                studentCourse = myDataReader["STFSTUDCOURSE"].ToString();
                                CourseTextBox.Text = studentCourse;
                                YearTextBox.Text = myDataReader["STFSTUDYEAR"].ToString();
                                studentFound = true;
                            }
                        }
                    }

                    if (studentFound)
                    {
                        string currentSchoolYear = DateTime.Now.Year.ToString() + "-" + (DateTime.Now.Year + 1).ToString();
                        bool isCurrentlyEnrolled = false;

                        string enrollmentCheckQuery = "SELECT COUNT(*) FROM EnrollmentHeaderFile WHERE ENRHFSTUDID = @StudentId AND ENRHFSTUDSCHLYR = @SchoolYear";
                        using (SqlCommand enrollmentCheckCmd = new SqlCommand(enrollmentCheckQuery, myConnection))
                        {
                            enrollmentCheckCmd.Parameters.AddWithValue("@StudentId", studentIdToSearch);
                            enrollmentCheckCmd.Parameters.AddWithValue("@SchoolYear", currentSchoolYear);
                            int enrollmentCount = (int)enrollmentCheckCmd.ExecuteScalar();
                            if (enrollmentCount > 0)
                            {
                                isCurrentlyEnrolled = true;
                            }
                        }

                        if (isCurrentlyEnrolled)
                        {
                            viewingExistingEnrollment = true;
                            MessageBox.Show($"Student {NameTextBox.Text} is already enrolled for school year {currentSchoolYear}.\nTheir enrolled subjects are now displayed.", "Already Enrolled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadEnrolledSubjects(studentIdToSearch, currentSchoolYear, studentCourse);
                            EdpCodeTextBox.Enabled = false;
                            SaveButton.Enabled = false;
                        }
                        else
                        {
                            EdpCodeTextBox.Focus();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Student ID not found!", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        IdNumberTextBox.SelectAll();
                        IdNumberTextBox.Focus();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Database error while searching student: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadEnrolledSubjects(long studentId, string schoolYear, string studentCourse)
        {
            SubjectDataGridView.Rows.Clear();

            string query = @"
                SELECT
                    edf.ENRDFSTUDEDPCODE,
                    ssf.SSFSUBJCODE,
                    ssf.SSFSTARTTIME,
                    ssf.SSFENDTIME,
                    ssf.SSFDAYS,
                    ssf.SSFROOM,
                    sf.SFSUBJUNITS
                FROM
                    EnrollmentDetailFile edf
                INNER JOIN
                    EnrollmentHeaderFile ehf ON edf.ENRDFSTUDID = ehf.ENRHFSTUDID
                INNER JOIN
                    SubjectSchedFile ssf ON edf.ENRDFSTUDEDPCODE = ssf.SSFEDPCODE
                INNER JOIN
                    SubjectFile sf ON ssf.SSFSUBJCODE = sf.SFSUBJCODE AND sf.SFSUBJCOURSECODE = @StudentCourse 
                WHERE
                    edf.ENRDFSTUDID = @StudentId AND ehf.ENRHFSTUDSCHLYR = @SchoolYear";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StudentId", studentId);
                        cmd.Parameters.AddWithValue("@SchoolYear", schoolYear);
                        cmd.Parameters.AddWithValue("@StudentCourse", studentCourse);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int rowIndex = SubjectDataGridView.Rows.Add();
                                DataGridViewRow dgvRow = SubjectDataGridView.Rows[rowIndex];

                                dgvRow.Cells["EdpCodeColumn"].Value = reader["ENRDFSTUDEDPCODE"].ToString();
                                dgvRow.Cells["SubjectCodeColumn"].Value = reader["SSFSUBJCODE"].ToString();

                                DateTime startTime = Convert.ToDateTime(reader["SSFSTARTTIME"]);
                                DateTime endTime = Convert.ToDateTime(reader["SSFENDTIME"]);
                                dgvRow.Cells["StartTimeColumn"].Value = startTime.ToString("hh:mm tt").ToUpper();
                                dgvRow.Cells["EndTimeColumn"].Value = endTime.ToString("hh:mm tt").ToUpper();

                                dgvRow.Cells["DaysColumn"].Value = reader["SSFDAYS"].ToString();
                                dgvRow.Cells["RoomColumn"].Value = reader["SSFROOM"].ToString();
                                dgvRow.Cells["UnitsColumn"].Value = Convert.ToSingle(reader["SFSUBJUNITS"]).ToString("0.0");
                            }
                        }
                    }
                    UpdateTotalUnits();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading enrolled subjects: {ex.Message}\n{ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void EdpCodeTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SearchAndAddSubjectByEdp();
                e.Handled = true;
            }
        }

        private bool AnyDayOverlap(string scheduleDays1, string scheduleDays2)
        {
            if (string.IsNullOrEmpty(scheduleDays1) || string.IsNullOrEmpty(scheduleDays2))
                return false;

            Func<string, List<string>> getDayParts = (dayString) =>
            {
                var parts = new List<string>();
                int i = 0;
                while (i < dayString.Length)
                {
                    if (dayString.Substring(i).ToUpper().StartsWith("TH")) { parts.Add("TH"); i += 2; }
                    else if (dayString.Substring(i).ToUpper().StartsWith("SU")) { parts.Add("SU"); i += 2; }
                    else { parts.Add(dayString[i].ToString().ToUpper()); i++; }
                }
                return parts;
            };

            var parts1 = getDayParts(scheduleDays1);
            var parts2 = getDayParts(scheduleDays2);

            return parts1.Intersect(parts2).Any();
        }

        private bool TimesOverlap(DateTime start1, DateTime end1, DateTime start2, DateTime end2)
        {
            return start1 < end2 && end1 > start2;
        }

        private DateTime ParseTimeDisplayString(string timeDisplay)
        {
            return DateTime.ParseExact(timeDisplay, "hh:mm tt", CultureInfo.InvariantCulture);
        }

        private void SearchAndAddSubjectByEdp()
        {
            if (viewingExistingEnrollment)
            {
                MessageBox.Show("Cannot add subjects as the student's current enrollment is being viewed.", "View Mode", MessageBoxButtons.OK, MessageBoxIcon.Information);
                EdpCodeTextBox.Clear();
                return;
            }

            if (string.IsNullOrWhiteSpace(EdpCodeTextBox.Text))
            {
                MessageBox.Show("Please enter an EDP code.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string newEdpCode = EdpCodeTextBox.Text.Trim();

            foreach (DataGridViewRow existingRowInGrid in SubjectDataGridView.Rows)
            {
                if (existingRowInGrid.IsNewRow) continue;
                if (existingRowInGrid.Cells["EdpCodeColumn"].Value != null && existingRowInGrid.Cells["EdpCodeColumn"].Value.ToString() == newEdpCode)
                {
                    MessageBox.Show("This subject (EDP Code) is already added to the list.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    EdpCodeTextBox.Clear();
                    EdpCodeTextBox.Focus();
                    return;
                }
            }

            DateTime newSubjectStartTime = DateTime.MinValue;
            DateTime newSubjectEndTime = DateTime.MinValue;
            string newSubjectDays = string.Empty;
            string foundSubjectCode = string.Empty;
            string foundRoom = string.Empty;
            float foundUnits = 0;
            bool subjectSchedFound = false;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string schedQuery = "SELECT SSFSUBJCODE, SSFSTARTTIME, SSFENDTIME, SSFDAYS, SSFROOM, SSFCLASSSIZE, SSFMAXSIZE FROM SUBJECTSCHEDFILE WHERE SSFEDPCODE = @EdpCode";
                    using (SqlCommand schedCmd = new SqlCommand(schedQuery, conn))
                    {
                        schedCmd.Parameters.AddWithValue("@EdpCode", newEdpCode);
                        using (SqlDataReader schedReader = schedCmd.ExecuteReader())
                        {
                            if (schedReader.Read())
                            {
                                int classSize = Convert.ToInt32(schedReader["SSFCLASSSIZE"]);
                                int maxSize = Convert.ToInt32(schedReader["SSFMAXSIZE"]);
                                if (classSize >= maxSize)
                                {
                                    MessageBox.Show($"The class for EDP Code {newEdpCode} is full ({classSize}/{maxSize}).", "Class Full", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    EdpCodeTextBox.Clear();
                                    EdpCodeTextBox.Focus();
                                    return;
                                }

                                foundSubjectCode = schedReader["SSFSUBJCODE"].ToString();
                                DateTime rawStartTime = Convert.ToDateTime(schedReader["SSFSTARTTIME"]);
                                DateTime rawEndTime = Convert.ToDateTime(schedReader["SSFENDTIME"]);
                                newSubjectStartTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, rawStartTime.Hour, rawStartTime.Minute, 0);
                                newSubjectEndTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, rawEndTime.Hour, rawEndTime.Minute, 0);
                                newSubjectDays = schedReader["SSFDAYS"].ToString();
                                foundRoom = schedReader["SSFROOM"].ToString();
                                subjectSchedFound = true;
                            }
                        }
                    }

                    if (!subjectSchedFound)
                    {
                        MessageBox.Show("EDP Code not found in subject schedules.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        EdpCodeTextBox.SelectAll();
                        EdpCodeTextBox.Focus();
                        return;
                    }

                    string studentCourseForUnits = CourseTextBox.Text;
                    if (string.IsNullOrWhiteSpace(studentCourseForUnits))
                    {
                        MessageBox.Show("Student's course information is missing. Cannot verify subject units.", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string subjectFileQuery = "SELECT SFSUBJUNITS FROM SUBJECTFILE WHERE SFSUBJCODE = @SubjCode AND SFSUBJCOURSECODE = @CourseCode";
                    using (SqlCommand subjectFileCmd = new SqlCommand(subjectFileQuery, conn))
                    {
                        subjectFileCmd.Parameters.AddWithValue("@SubjCode", foundSubjectCode);
                        subjectFileCmd.Parameters.AddWithValue("@CourseCode", studentCourseForUnits);
                        object unitsResult = subjectFileCmd.ExecuteScalar();
                        if (unitsResult != null && unitsResult != DBNull.Value)
                        {
                            foundUnits = Convert.ToSingle(unitsResult);
                        }
                        else
                        {
                            MessageBox.Show($"Units for subject code {foundSubjectCode} (Course: {studentCourseForUnits}) not found. Cannot add.", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // --- CONFLICT CHECKING ---
                    // 1. Check against subjects already in the DataGridView
                    foreach (DataGridViewRow gridRow in SubjectDataGridView.Rows)
                    {
                        if (gridRow.IsNewRow || gridRow.Cells["EdpCodeColumn"].Value == null) continue;

                        DateTime gridStartTime = ParseTimeDisplayString(gridRow.Cells["StartTimeColumn"].Value.ToString());
                        DateTime gridEndTime = ParseTimeDisplayString(gridRow.Cells["EndTimeColumn"].Value.ToString());
                        string gridDays = gridRow.Cells["DaysColumn"].Value.ToString();
                        string gridEdpCode = gridRow.Cells["EdpCodeColumn"].Value.ToString();
                        string gridSubjectCode = gridRow.Cells["SubjectCodeColumn"].Value.ToString();

                        gridStartTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, gridStartTime.Hour, gridStartTime.Minute, 0);
                        gridEndTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, gridEndTime.Hour, gridEndTime.Minute, 0);

                        if (AnyDayOverlap(newSubjectDays, gridDays) && TimesOverlap(newSubjectStartTime, newSubjectEndTime, gridStartTime, gridEndTime))
                        {
                            string conflictMessage = $"Time conflict with subject already in your list:\n" +
                                                     $"EDP: {gridEdpCode}, Subject: {gridSubjectCode}\n" +
                                                     $"Days: {gridDays}\n" +
                                                     $"Time: {gridStartTime:hh:mm tt} - {gridEndTime:hh:mm tt}";
                            MessageBox.Show(conflictMessage, "Time Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            EdpCodeTextBox.Clear();
                            EdpCodeTextBox.Focus();
                            return;
                        }
                    }

                    // 2. Check against subjects already enrolled in DB (if student ID is present)
                    if (!string.IsNullOrWhiteSpace(IdNumberTextBox.Text) && long.TryParse(IdNumberTextBox.Text, out long studentIdForCheck))
                    {
                        string currentSchoolYear = DateTime.Now.Year.ToString() + "-" + (DateTime.Now.Year + 1).ToString();
                        // Modified query to include SSFSUBJCODE
                        string dbConflictQuery = @"
                            SELECT ss.SSFEDPCODE, ss.SSFSUBJCODE, ss.SSFSTARTTIME, ss.SSFENDTIME, ss.SSFDAYS
                            FROM EnrollmentDetailFile edf
                            JOIN SubjectSchedFile ss ON edf.ENRDFSTUDEDPCODE = ss.SSFEDPCODE
                            JOIN EnrollmentHeaderFile ehf ON edf.ENRDFSTUDID = ehf.ENRHFSTUDID
                            WHERE edf.ENRDFSTUDID = @StudentId AND ehf.ENRHFSTUDSCHLYR = @SchoolYear";

                        using (SqlCommand dbConflictCmd = new SqlCommand(dbConflictQuery, conn))
                        {
                            dbConflictCmd.Parameters.AddWithValue("@StudentId", studentIdForCheck);
                            dbConflictCmd.Parameters.AddWithValue("@SchoolYear", currentSchoolYear);

                            using (SqlDataReader dbReader = dbConflictCmd.ExecuteReader())
                            {
                                while (dbReader.Read())
                                {
                                    DateTime dbRawStartTime = Convert.ToDateTime(dbReader["SSFSTARTTIME"]);
                                    DateTime dbRawEndTime = Convert.ToDateTime(dbReader["SSFENDTIME"]);
                                    DateTime dbEnrolledStartTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, dbRawStartTime.Hour, dbRawStartTime.Minute, 0);
                                    DateTime dbEnrolledEndTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, dbRawEndTime.Hour, dbRawEndTime.Minute, 0);
                                    string dbEnrolledDays = dbReader["SSFDAYS"].ToString();
                                    string dbEnrolledEdpCode = dbReader["SSFEDPCODE"].ToString();
                                    string dbEnrolledSubjectCode = dbReader["SSFSUBJCODE"].ToString();


                                    if (AnyDayOverlap(newSubjectDays, dbEnrolledDays) && TimesOverlap(newSubjectStartTime, newSubjectEndTime, dbEnrolledStartTime, dbEnrolledEndTime))
                                    {
                                        string conflictMessage = $"Time conflict with an already enrolled subject in the database:\n" +
                                                                 $"EDP: {dbEnrolledEdpCode}, Subject: {dbEnrolledSubjectCode}\n" +
                                                                 $"Days: {dbEnrolledDays}\n" +
                                                                 $"Time: {dbEnrolledStartTime:hh:mm tt} - {dbEnrolledEndTime:hh:mm tt}";
                                        MessageBox.Show(conflictMessage, "Time Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        EdpCodeTextBox.Clear();
                                        EdpCodeTextBox.Focus();
                                        return;
                                    }
                                }
                            }
                        }
                    }
                    // --- END CONFLICT CHECKING ---


                    int rowIndex = SubjectDataGridView.Rows.Add();
                    SubjectDataGridView.Rows[rowIndex].Cells["EdpCodeColumn"].Value = newEdpCode;
                    SubjectDataGridView.Rows[rowIndex].Cells["SubjectCodeColumn"].Value = foundSubjectCode;
                    SubjectDataGridView.Rows[rowIndex].Cells["StartTimeColumn"].Value = newSubjectStartTime.ToString("hh:mm tt").ToUpper();
                    SubjectDataGridView.Rows[rowIndex].Cells["EndTimeColumn"].Value = newSubjectEndTime.ToString("hh:mm tt").ToUpper();
                    SubjectDataGridView.Rows[rowIndex].Cells["DaysColumn"].Value = newSubjectDays;
                    SubjectDataGridView.Rows[rowIndex].Cells["RoomColumn"].Value = foundRoom;
                    SubjectDataGridView.Rows[rowIndex].Cells["UnitsColumn"].Value = foundUnits.ToString("0.0");

                    UpdateTotalUnits();
                    EdpCodeTextBox.Clear();
                    EdpCodeTextBox.Focus();

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error processing EDP code: {ex.Message}\n{ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (viewingExistingEnrollment)
            {
                MessageBox.Show("Cannot save changes as the student's current enrollment is being viewed.", "View Mode", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                if (string.IsNullOrWhiteSpace(IdNumberTextBox.Text) ||
                    string.IsNullOrWhiteSpace(NameTextBox.Text) ||
                    string.IsNullOrWhiteSpace(CourseTextBox.Text) ||
                    !HasValidSubjects())
                {
                    MessageBox.Show("Student information or subject selection is incomplete!", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!long.TryParse(IdNumberTextBox.Text, out long studentId))
                {
                    MessageBox.Show("Invalid Student ID format!", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(EncodedByTextBox.Text))
                {
                    MessageBox.Show("Encoded By field cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    try
                    {
                        connection.Open();
                        string schoolYear = DateTime.Now.Year.ToString() + "-" + (DateTime.Now.Year + 1).ToString();

                        SqlDataAdapter headerAdapter = new SqlDataAdapter("SELECT * FROM ENROLLMENTHEADERFILE", connection);
                        SqlCommandBuilder headerBuilder = new SqlCommandBuilder(headerAdapter);
                        DataSet headerDataSet = new DataSet();
                        headerAdapter.Fill(headerDataSet, "ENROLLMENTHEADERFILE");

                        var existingRecords = headerDataSet.Tables["ENROLLMENTHEADERFILE"].Select(
                            $"ENRHFSTUDID = {studentId} AND ENRHFSTUDSCHLYR = '{schoolYear}'");

                        if (existingRecords.Length > 0)
                        {
                            MessageBox.Show("Student is already enrolled for this school year! (Save operation blocked)", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        float totalUnits = 0;
                        foreach (DataGridViewRow row in SubjectDataGridView.Rows)
                        {
                            if (row.Cells["UnitsColumn"].Value != null && !string.IsNullOrWhiteSpace(row.Cells["UnitsColumn"].Value.ToString()))
                            {
                                if (float.TryParse(row.Cells["UnitsColumn"].Value.ToString(), out float unitsVal))
                                {
                                    totalUnits += unitsVal;
                                }
                            }
                        }

                        DataRow headerRow = headerDataSet.Tables["ENROLLMENTHEADERFILE"].NewRow();
                        headerRow["ENRHFSTUDID"] = studentId;
                        headerRow["ENRHFSTUDDATEENROLL"] = DateTimePicker.Value;
                        headerRow["ENRHFSTUDSCHLYR"] = schoolYear;
                        headerRow["ENRHFSTUDENCODER"] = EncodedByTextBox.Text;
                        headerRow["ENRHFSTUDTOTALUNITS"] = totalUnits;
                        headerRow["ENRHFSTUDSTATUS"] = "EN"; //Enrolled
                        headerDataSet.Tables["ENROLLMENTHEADERFILE"].Rows.Add(headerRow);
                        headerAdapter.Update(headerDataSet, "ENROLLMENTHEADERFILE");

                        SqlDataAdapter detailAdapter = new SqlDataAdapter("SELECT * FROM ENROLLMENTDETAILFILE", connection);
                        SqlCommandBuilder detailBuilder = new SqlCommandBuilder(detailAdapter);
                        DataSet detailDataSet = new DataSet();
                        detailAdapter.Fill(detailDataSet, "ENROLLMENTDETAILFILE");

                        foreach (DataGridViewRow row in SubjectDataGridView.Rows)
                        {
                            if (row.Cells["EdpCodeColumn"].Value != null && row.Cells["SubjectCodeColumn"].Value != null &&
                                !string.IsNullOrWhiteSpace(row.Cells["EdpCodeColumn"].Value.ToString()) &&
                                !string.IsNullOrWhiteSpace(row.Cells["SubjectCodeColumn"].Value.ToString()))
                            {
                                DataRow detailRow = detailDataSet.Tables["ENROLLMENTDETAILFILE"].NewRow();
                                detailRow["ENRDFSTUDID"] = studentId;
                                detailRow["ENRDFSTUDSUBJCODE"] = row.Cells["SubjectCodeColumn"].Value.ToString();
                                detailRow["ENRDFSTUDEDPCODE"] = row.Cells["EdpCodeColumn"].Value.ToString();
                                detailRow["ENRDFSTUDSTATUS"] = "AC";
                                detailDataSet.Tables["ENROLLMENTDETAILFILE"].Rows.Add(detailRow);

                                using (SqlCommand updateClassSizeCmd = new SqlCommand("UPDATE SubjectSchedFile SET SSFCLASSSIZE = SSFCLASSSIZE + 1 WHERE SSFEDPCODE = @EdpCode", connection))
                                {
                                    updateClassSizeCmd.Parameters.AddWithValue("@EdpCode", row.Cells["EdpCodeColumn"].Value.ToString());
                                    updateClassSizeCmd.ExecuteNonQuery();
                                }
                            }
                        }
                        detailAdapter.Update(detailDataSet, "ENROLLMENTDETAILFILE");
                        TotalUnitsTextBox.Text = totalUnits.ToString("0.0");

                        MessageBox.Show("Enrollment Recorded Successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                    }
                    catch (SqlException sqlEx)
                    {
                        MessageBox.Show($"Database error: {sqlEx.Message}\n\nError Number: {sqlEx.Number}",
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred while saving: {ex.Message}\n{ex.StackTrace}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool HasValidSubjects()
        {
            foreach (DataGridViewRow row in SubjectDataGridView.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["EdpCodeColumn"].Value != null && !string.IsNullOrWhiteSpace(row.Cells["EdpCodeColumn"].Value.ToString()) &&
                    row.Cells["SubjectCodeColumn"].Value != null && !string.IsNullOrWhiteSpace(row.Cells["SubjectCodeColumn"].Value.ToString()))
                {
                    return true;
                }
            }
            return false;
        }

        private void ClearForm()
        {
            IdNumberTextBox.Clear();
            NameTextBox.Clear();
            CourseTextBox.Clear();
            YearTextBox.Clear();
            EdpCodeTextBox.Clear();
            TotalUnitsTextBox.Clear();
            EncodedByTextBox.Text = Environment.UserName;
            DateTimePicker.Value = DateTime.Now;
            SubjectDataGridView.Rows.Clear();

            viewingExistingEnrollment = false;
            EdpCodeTextBox.Enabled = true;
            SaveButton.Enabled = true;

            IdNumberTextBox.Focus();
        }

        private void UpdateTotalUnits()
        {
            float currentTotalUnits = 0;
            foreach (DataGridViewRow row in SubjectDataGridView.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["UnitsColumn"].Value != null && float.TryParse(row.Cells["UnitsColumn"].Value.ToString(), out float units))
                {
                    currentTotalUnits += units;
                }
            }
            TotalUnitsTextBox.Text = currentTotalUnits.ToString("0.0");
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to go back to the login form?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
                Form loginForm = Application.OpenForms.OfType<MenuEntry>().FirstOrDefault();
                if (loginForm == null)
                {
                    loginForm = new MenuEntry();
                    loginForm.Show();
                }
                else
                {
                    loginForm.BringToFront();
                }
            }
        }

        // REMOVE/COMMENT OUT THIS METHOD:
        // private void SubjectDataGridView_MouseClick(object sender, MouseEventArgs e)
        // {
        //     if (viewingExistingEnrollment) return;

        //     if (e.Button == MouseButtons.Right)
        //     {
        //         DataGridView.HitTestInfo hitTest = SubjectDataGridView.HitTest(e.X, e.Y);
        //         if (hitTest.RowIndex >= 0 && hitTest.RowIndex < SubjectDataGridView.Rows.Count && !SubjectDataGridView.Rows[hitTest.RowIndex].IsNewRow)
        //         {
        //             SubjectDataGridView.ClearSelection();
        //             SubjectDataGridView.Rows[hitTest.RowIndex].Selected = true;

        //             ContextMenuStrip contextMenu = new ContextMenuStrip();
        //             ToolStripMenuItem deleteItem = new ToolStripMenuItem("Delete Subject");
        //             deleteItem.Click += (s, args) => {
        //                 if (SubjectDataGridView.SelectedRows.Count > 0 && !SubjectDataGridView.SelectedRows[0].IsNewRow)
        //                 {
        //                     SubjectDataGridView.Rows.RemoveAt(SubjectDataGridView.SelectedRows[0].Index);
        //                     UpdateTotalUnits();
        //                 }
        //             };
        //             contextMenu.Items.Add(deleteItem);
        //             contextMenu.Show(SubjectDataGridView, e.Location);
        //         }
        //     }
        // }

        private void DateTimePicker_ValueChanged(object sender, EventArgs e)
        {
            if (DateTimePicker.Value.Date > DateTime.Now.Date)
            {
                DateTimePicker.Value = DateTime.Now;
                MessageBox.Show("Cannot select a future date for enrollment.", "Invalid Date",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // NEW EVENT HANDLER
        private void SubjectDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check if the click is on the RemoveColumn and it's not the header row
            if (e.RowIndex >= 0 && SubjectDataGridView.Columns[e.ColumnIndex].Name == "RemoveColumn")
            {
                if (viewingExistingEnrollment)
                {
                    MessageBox.Show("Cannot remove subjects while viewing an existing enrollment.", "View Mode", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Ensure it's not the new row placeholder
                if (!SubjectDataGridView.Rows[e.RowIndex].IsNewRow)
                {
                    DialogResult confirmation = MessageBox.Show("Are you sure you want to remove this subject?", "Confirm Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirmation == DialogResult.Yes)
                    {
                        SubjectDataGridView.Rows.RemoveAt(e.RowIndex);
                        UpdateTotalUnits(); // Update total units after removal
                    }
                }
            }
        }
    }
}