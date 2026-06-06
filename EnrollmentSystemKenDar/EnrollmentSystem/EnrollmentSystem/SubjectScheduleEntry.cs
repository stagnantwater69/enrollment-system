using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EnrollmentSystem
{
    public partial class SubjectScheduleEntry : Form
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\School\APPSDEV\New folder\EnrollmentSystemKenDar\EnrollmentSystem\EnrollmentSystem\EnrollmentDataBase.mdf"";Integrated Security=True;Connect Timeout=30";

        // Store checkboxes for easy access
        private List<CheckBox> dayCheckBoxes;

        public SubjectScheduleEntry()
        {
            InitializeComponent();
            InitializeAmPmComboBoxes();
            InitializeDayCheckBoxes(); // New method call
            this.Load += SubjectScheduleEntry_Load;
        }

        private void InitializeDayCheckBoxes()
        {
            dayCheckBoxes = new List<CheckBox>
            {
                chkMonday, chkTuesday, chkWednesday, chkThursday, chkFriday, chkSaturday, chkSunday
            };
            // You can set default checked days here if needed, e.g.:
            // chkMonday.Checked = true;
            // chkWednesday.Checked = true;
            // chkFriday.Checked = true;
        }


        private void InitializeAmPmComboBoxes()
        {
            try
            {
                AmPmStartComboBox.Items.Clear();
                AmPmStartComboBox.Items.Add("AM");
                AmPmStartComboBox.Items.Add("PM");
                if (AmPmStartComboBox.Items.Count > 0) AmPmStartComboBox.SelectedIndex = 0;

                AmPmEndComboBox.Items.Clear();
                AmPmEndComboBox.Items.Add("AM");
                AmPmEndComboBox.Items.Add("PM");
                if (AmPmEndComboBox.Items.Count > 0) AmPmEndComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing AM/PM options: " + ex.Message,
                    "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SubjectScheduleEntry_Load(object sender, EventArgs e)
        {
            try
            {
                TimeStartPicker.Value = DateTime.Today;
                TimeEndPicker.Value = DateTime.Today;
                SubjectEdpCodeTextBox.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading form: " + ex.Message,
                    "Form Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SubjectEdpCodeTextBox_TextChanged(object sender, EventArgs e)
        {
        }

        private DateTime GetCombinedDateTime(DateTimePicker timePicker, ComboBox amPmComboBox)
        {
            int hour = timePicker.Value.Hour;
            int minute = timePicker.Value.Minute;
            string amPm = amPmComboBox.SelectedItem.ToString();

            if (amPm == "PM")
            {
                if (hour < 12) hour += 12;
            }
            else // AM
            {
                if (hour == 12) hour = 0;
            }
            return new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, hour, minute, 0);
        }

        private string GetSelectedDays()
        {
            StringBuilder selectedDays = new StringBuilder();
            if (chkMonday.Checked) selectedDays.Append("M");
            if (chkTuesday.Checked) selectedDays.Append("T");
            if (chkWednesday.Checked) selectedDays.Append("W");
            if (chkThursday.Checked) selectedDays.Append("TH");
            if (chkFriday.Checked) selectedDays.Append("F");
            if (chkSaturday.Checked) selectedDays.Append("S");
            if (chkSunday.Checked) selectedDays.Append("SU");
            return selectedDays.ToString();
        }


        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                string selectedDaysString = GetSelectedDays();

                if (string.IsNullOrWhiteSpace(SubjectEdpCodeTextBox.Text) ||
                    string.IsNullOrWhiteSpace(SubjectCodeTextBox.Text) ||
                    AmPmStartComboBox.SelectedItem == null ||
                    AmPmEndComboBox.SelectedItem == null ||
                    string.IsNullOrWhiteSpace(selectedDaysString) || // Check if any day is selected
                    string.IsNullOrWhiteSpace(RoomTextBox.Text) ||
                    string.IsNullOrWhiteSpace(SectionTextBox.Text) ||
                    string.IsNullOrWhiteSpace(SchoolYearTextBox.Text))
                {
                    MessageBox.Show("Please fill in all required fields and select at least one day.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DateTime newStartTime = GetCombinedDateTime(TimeStartPicker, AmPmStartComboBox);
                DateTime newEndTime = GetCombinedDateTime(TimeEndPicker, AmPmEndComboBox);

                if (newEndTime <= newStartTime)
                {
                    MessageBox.Show("End time must be after start time.", "Invalid Time Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection schedConnection = new SqlConnection(connectionString))
                {
                    schedConnection.Open();
                    SqlDataAdapter existingSchedulesAdapter = new SqlDataAdapter(
                        "SELECT SSFSTARTTIME, SSFENDTIME, SSFDAYS, SSFROOM FROM SUBJECTSCHEDFILE WHERE SSFSCHOOLYEAR = @SchoolYear",
                        schedConnection);
                    existingSchedulesAdapter.SelectCommand.Parameters.AddWithValue("@SchoolYear", SchoolYearTextBox.Text.Trim());

                    DataSet existingSchedulesDataSet = new DataSet();
                    existingSchedulesAdapter.Fill(existingSchedulesDataSet, "SUBJECTSCHEDFILE");

                    string newRoom = RoomTextBox.Text.Trim().ToUpper();

                    foreach (DataRow existingSchedule in existingSchedulesDataSet.Tables["SUBJECTSCHEDFILE"].Rows)
                    {
                        string existingScheduleDays = existingSchedule["SSFDAYS"].ToString();
                        string existingRoom = existingSchedule["SSFROOM"].ToString();
                        bool daysOverlap = AnyDayOverlap(selectedDaysString, existingScheduleDays);


                        if (existingRoom.Equals(newRoom, StringComparison.OrdinalIgnoreCase) && daysOverlap)
                        {
                            DateTime existingStartTimeDb = Convert.ToDateTime(existingSchedule["SSFSTARTTIME"]);
                            DateTime existingEndTimeDb = Convert.ToDateTime(existingSchedule["SSFENDTIME"]);
                            DateTime existingStartTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, existingStartTimeDb.Hour, existingStartTimeDb.Minute, 0);
                            DateTime existingEndTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, existingEndTimeDb.Hour, existingEndTimeDb.Minute, 0);

                            if (newStartTime < existingEndTime && newEndTime > existingStartTime)
                            {
                                MessageBox.Show($"Time conflict found for room {newRoom} on applicable day(s) with an existing schedule from {existingStartTime:hh:mm tt} to {existingEndTime:hh:mm tt}.",
                                    "Time Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                    }

                    SqlDataAdapter subjectAdapter = new SqlDataAdapter("SELECT * FROM SUBJECTSCHEDFILE", schedConnection);
                    SqlCommandBuilder subjectBuilder = new SqlCommandBuilder(subjectAdapter);
                    DataSet subjectDataSet = new DataSet();
                    subjectAdapter.Fill(subjectDataSet, "SUBJECTSCHEDFILE");

                    DataRow newRow = subjectDataSet.Tables["SUBJECTSCHEDFILE"].NewRow();
                    newRow["SSFEDPCODE"] = SubjectEdpCodeTextBox.Text.Trim().ToUpper();
                    newRow["SSFSUBJCODE"] = SubjectCodeTextBox.Text.Trim().ToUpper();
                    newRow["SSFSTARTTIME"] = newStartTime;
                    newRow["SSFENDTIME"] = newEndTime;
                    newRow["SSFDAYS"] = selectedDaysString; // Use concatenated string from checkboxes
                    newRow["SSFROOM"] = newRoom;
                    newRow["SSFMAXSIZE"] = 50;
                    newRow["SSFCLASSSIZE"] = 0;
                    newRow["SSFSTATUS"] = "AC";
                    newRow["SSFXM"] = AmPmStartComboBox.SelectedItem.ToString().ToUpper();
                    newRow["SSFSECTION"] = SectionTextBox.Text.Trim().ToUpper();

                    if (!int.TryParse(SchoolYearTextBox.Text.Trim(), out int schoolYearValue))
                    {
                        MessageBox.Show("School Year must be a valid year number (e.g., 2023).", "Invalid School Year", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    newRow["SSFSCHOOLYEAR"] = schoolYearValue;

                    subjectDataSet.Tables["SUBJECTSCHEDFILE"].Rows.Add(newRow);
                    subjectAdapter.Update(subjectDataSet, "SUBJECTSCHEDFILE");

                    MessageBox.Show("Subject Schedule Entry Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearAllFields();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    MessageBox.Show($"Database error: The EDP Code '{SubjectEdpCodeTextBox.Text.Trim().ToUpper()}' already exists. Please use a unique EDP Code.", "Duplicate EDP Code", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Database error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while saving: " + ex.Message + "\n" + ex.StackTrace, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Helper method to check for day overlap between two day strings (e.g., "MWF" and "WF")
        private bool AnyDayOverlap(string days1, string days2)
        {
            if (string.IsNullOrEmpty(days1) || string.IsNullOrEmpty(days2)) return false;

            // Normalize days1 by extracting its canonical initials
            List<string> initials1 = new List<string>();
            for (int i = 0; i < days1.Length;)
            {
                if (days1.Substring(i).StartsWith("TH")) { initials1.Add("TH"); i += 2; }
                else if (days1.Substring(i).StartsWith("SU")) { initials1.Add("SU"); i += 2; }
                else { initials1.Add(days1.Substring(i, 1)); i++; }
            }

            // Normalize days2 by extracting its canonical initials
            List<string> initials2 = new List<string>();
            for (int i = 0; i < days2.Length;)
            {
                if (days2.Substring(i).StartsWith("TH")) { initials2.Add("TH"); i += 2; }
                else if (days2.Substring(i).StartsWith("SU")) { initials2.Add("SU"); i += 2; }
                else { initials2.Add(days2.Substring(i, 1)); i++; }
            }

            return initials1.Intersect(initials2).Any();
        }


        public bool EnrollStudentInSubject(string studentId, string edpCode, string subjectCode, string section, string schoolYear)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    DataTable scheduleData = new DataTable();
                    SqlDataAdapter adapter = new SqlDataAdapter(
                        "SELECT SSFCLASSSIZE, SSFMAXSIZE FROM SUBJECTSCHEDFILE " +
                        "WHERE SSFEDPCODE = @EdpCode " +
                        "AND SSFSUBJCODE = @SubjectCode " +
                        "AND SSFSECTION = @Section " +
                        "AND SSFSCHOOLYEAR = @SchoolYear", connection);
                    adapter.SelectCommand.Parameters.AddWithValue("@EdpCode", edpCode);
                    adapter.SelectCommand.Parameters.AddWithValue("@SubjectCode", subjectCode);
                    adapter.SelectCommand.Parameters.AddWithValue("@Section", section);
                    adapter.SelectCommand.Parameters.AddWithValue("@SchoolYear", schoolYear);

                    adapter.Fill(scheduleData);

                    if (scheduleData.Rows.Count > 0)
                    {
                        DataRow scheduleRow = scheduleData.Rows[0];
                        int currentSize = Convert.ToInt32(scheduleRow["SSFCLASSSIZE"]);
                        int maxSize = Convert.ToInt32(scheduleRow["SSFMAXSIZE"]);

                        if (currentSize >= maxSize)
                        {
                            MessageBox.Show("This class is already full. Please select an alternative schedule.",
                                "Class Full", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }

                        SqlCommand updateCommand = new SqlCommand(
                            "UPDATE SUBJECTSCHEDFILE SET SSFCLASSSIZE = SSFCLASSSIZE + 1 " +
                            "WHERE SSFEDPCODE = @EdpCode " +
                            "AND SSFSUBJCODE = @SubjectCode " +
                            "AND SSFSECTION = @Section " +
                            "AND SSFSCHOOLYEAR = @SchoolYear", connection);
                        updateCommand.Parameters.AddWithValue("@EdpCode", edpCode);
                        updateCommand.Parameters.AddWithValue("@SubjectCode", subjectCode);
                        updateCommand.Parameters.AddWithValue("@Section", section);
                        updateCommand.Parameters.AddWithValue("@SchoolYear", schoolYear);
                        updateCommand.ExecuteNonQuery();
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Subject schedule not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error enrolling student: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ConvertDaysToInitials from DaysTextBox is no longer needed as we use GetSelectedDays()
        // private string ConvertDaysToInitials(string daysInput) { ... } 

        private void SubjectCodeTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                LookupSubjectCode();
            }
        }

        private void LookupSubjectCode()
        {
            bool found = false;
            string subjectCode = SubjectCodeTextBox.Text.Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(subjectCode))
            {
                MessageBox.Show("Please enter a Subject Code.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DescriptionLabel.Text = "(Description)";
                return;
            }
            try
            {
                using (SqlConnection subConnection = new SqlConnection(connectionString))
                {
                    subConnection.Open();
                    string query = "SELECT SFSUBJDESC FROM SUBJECTFILE WHERE SFSUBJCODE = @SubjectCode";
                    using (SqlCommand subjectCommand = new SqlCommand(query, subConnection))
                    {
                        subjectCommand.Parameters.AddWithValue("@SubjectCode", subjectCode);
                        using (SqlDataReader subjectReader = subjectCommand.ExecuteReader())
                        {
                            if (subjectReader.Read())
                            {
                                DescriptionLabel.Text = subjectReader["SFSUBJDESC"].ToString();
                                found = true;
                            }
                        }
                    }
                    if (!found)
                    {
                        MessageBox.Show("Subject Code not found. Please check the code and try again.",
                            "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        DescriptionLabel.Text = "(Description)";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error looking up subject: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DescriptionLabel.Text = "(Description)";
            }
        }


        private void TimeStartPicker_ValueChanged(object sender, EventArgs e) { }
        private void TimeEndPicker_ValueChanged(object sender, EventArgs e) { }
        // DaysTextBox_TextChanged is removed
        private void SectionTextBox_TextChanged(object sender, EventArgs e) { }
        private void RoomTextBox_TextChanged(object sender, EventArgs e) { }
        private void SchoolYearTextBox_TextChanged(object sender, EventArgs e) { }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to go back to the main menu?",
                "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
                Form loginForm = Application.OpenForms.OfType<MenuEntry>().FirstOrDefault();
                if (loginForm != null)
                {
                    loginForm.BringToFront();
                }
                else
                {
                    new MenuEntry().Show();
                }
            }
        }

        private void ClearAllFields()
        {
            SubjectEdpCodeTextBox.Clear();
            SubjectCodeTextBox.Clear();
            // Clear CheckBoxes for days
            foreach (CheckBox chk in dayCheckBoxes)
            {
                chk.Checked = false;
            }
            RoomTextBox.Clear();
            SectionTextBox.Clear();
            SchoolYearTextBox.Clear();
            DescriptionLabel.Text = "(Description)";

            TimeStartPicker.Value = DateTime.Today;
            TimeEndPicker.Value = DateTime.Today;

            if (AmPmStartComboBox.Items.Count > 0) AmPmStartComboBox.SelectedIndex = 0;
            if (AmPmEndComboBox.Items.Count > 0) AmPmEndComboBox.SelectedIndex = 0;

            SubjectEdpCodeTextBox.Focus();
        }

        private void AmPmStartComboBox_SelectedIndexChanged(object sender, EventArgs e) { }
        private void AmPmEndComboBox_SelectedIndexChanged(object sender, EventArgs e) { }


    }
}