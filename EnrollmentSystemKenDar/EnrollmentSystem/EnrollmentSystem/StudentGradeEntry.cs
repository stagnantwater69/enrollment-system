using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EnrollmentSystem
{
    public partial class StudentGradeEntry : Form
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\School\APPSDEV\New folder\EnrollmentSystemKenDar\EnrollmentSystem\EnrollmentSystem\EnrollmentDataBase.mdf"";Integrated Security=True;Connect Timeout=30;Encrypt=False";

        public StudentGradeEntry()
        {
            InitializeComponent();
            LoadSchoolYears(); // Populate ComboBox on initialization

            GradesDataGridView.CellValueChanged += GradesDataGridView_CellValueChanged;
            GradesDataGridView.CellValidating += GradesDataGridView_CellValidating;
            SchoolYearComboBox.SelectedIndexChanged += SchoolYearComboBox_SelectedIndexChanged; // Add event handler
            GradesDataGridView.CellFormatting += GradesDataGridView_CellFormatting;
        }

        private void LoadSchoolYears()
        {
            SchoolYearComboBox.Items.Clear();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT DISTINCT ENRHFSTUDSCHLYR FROM EnrollmentHeaderFile ORDER BY ENRHFSTUDSCHLYR DESC";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                SchoolYearComboBox.Items.Add(reader["ENRHFSTUDSCHLYR"].ToString());
                            }
                        }
                    }
                    // Optionally, select the most recent or a default school year
                    if (SchoolYearComboBox.Items.Count > 0)
                    {
                        SchoolYearComboBox.SelectedIndex = 0;
                    }
                    else
                    {
                        // Fallback if no school years in DB, calculate current one
                        int year = DateTime.Now.Year;
                        int nextYear = year + 1;
                        if (DateTime.Now.Month < 6) { year--; nextYear--; }
                        string calculatedCurrentSY = $"{year}-{nextYear}";
                        SchoolYearComboBox.Items.Add(calculatedCurrentSY);
                        SchoolYearComboBox.SelectedItem = calculatedCurrentSY;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading school years: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void IdNumberTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                LoadStudentAndGradeData();
                e.Handled = true;
            }
        }

        private void SchoolYearComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // If a student ID is already entered, reload their grade data for the newly selected school year
            if (!string.IsNullOrWhiteSpace(IdNumberTextBox.Text))
            {
                LoadStudentAndGradeData();
            }
        }


        private void LoadStudentAndGradeData()
        {
            NameLabel.Text = "";
            CourseLabel.Text = "";
            GradesDataGridView.Rows.Clear();
            statusLabel.Text = "Ready";

            if (string.IsNullOrWhiteSpace(IdNumberTextBox.Text))
            {
                MessageBox.Show("Please enter a Student ID.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (SchoolYearComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a School Year.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string selectedSchoolYear = SchoolYearComboBox.SelectedItem.ToString();


            if (!long.TryParse(IdNumberTextBox.Text.Trim(), out long studentId))
            {
                MessageBox.Show("Invalid Student ID format. Please enter a numeric ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string studentQuery = "SELECT STFSTUDLNAME, STFSTUDFNAME, STFSTUDMNAME, STFSTUDCOURSE FROM StudentFile WHERE STFSTUDID = @StudentId";
                    using (SqlCommand studentCmd = new SqlCommand(studentQuery, conn))
                    {
                        studentCmd.Parameters.AddWithValue("@StudentId", studentId);
                        using (SqlDataReader reader = studentCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                NameLabel.Text = $"{reader["STFSTUDLNAME"]}, {reader["STFSTUDFNAME"]} {reader["STFSTUDMNAME"]}";
                                CourseLabel.Text = reader["STFSTUDCOURSE"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("Student ID not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                        }
                    }

                    string gradesQuery = @"
                        SELECT 
                            ed.ENRDFSTUDEDPCODE, 
                            ed.ENRDFSTUDSUBJCODE, 
                            sf.SFSUBJDESC,
                            sg.SGFSTUDSUBJGRADE,
                            sg.SGFSTUDREMARKS
                        FROM EnrollmentDetailFile ed
                        INNER JOIN EnrollmentHeaderFile eh ON ed.ENRDFSTUDID = eh.ENRHFSTUDID
                        INNER JOIN SubjectSchedFile ssf ON ed.ENRDFSTUDEDPCODE = ssf.SSFEDPCODE 
                        INNER JOIN SubjectFile sf ON ssf.SSFSUBJCODE = sf.SFSUBJCODE AND sf.SFSUBJCOURSECODE = @StudentCourse
                        LEFT JOIN StudentGradeFile sg ON ed.ENRDFSTUDID = sg.SGFSTUDID AND ed.ENRDFSTUDEDPCODE = sg.SGFSTUDEDPCODE
                        WHERE ed.ENRDFSTUDID = @StudentId AND eh.ENRHFSTUDSCHLYR = @SchoolYear";

                    using (SqlCommand gradesCmd = new SqlCommand(gradesQuery, conn))
                    {
                        gradesCmd.Parameters.AddWithValue("@StudentId", studentId);
                        gradesCmd.Parameters.AddWithValue("@SchoolYear", selectedSchoolYear); // Use selected school year
                        gradesCmd.Parameters.AddWithValue("@StudentCourse", CourseLabel.Text);

                        using (SqlDataReader reader = gradesCmd.ExecuteReader())
                        {
                            if (!reader.HasRows)
                            {
                                statusLabel.Text = $"Student is not enrolled in any subjects for school year {selectedSchoolYear}.";
                                return;
                            }
                            while (reader.Read())
                            {
                                int rowIndex = GradesDataGridView.Rows.Add();
                                GradesDataGridView.Rows[rowIndex].Cells["EDPCodeColumn"].Value = reader["ENRDFSTUDEDPCODE"].ToString();
                                GradesDataGridView.Rows[rowIndex].Cells["SubjectCodeColumn"].Value = reader["ENRDFSTUDSUBJCODE"].ToString();
                                GradesDataGridView.Rows[rowIndex].Cells["DescriptionColumn"].Value = reader["SFSUBJDESC"].ToString();

                                if (reader["SGFSTUDSUBJGRADE"] != DBNull.Value)
                                {
                                    GradesDataGridView.Rows[rowIndex].Cells["GradeColumn"].Value = Convert.ToDouble(reader["SGFSTUDSUBJGRADE"]).ToString("0.0");
                                }
                                else
                                {
                                    GradesDataGridView.Rows[rowIndex].Cells["GradeColumn"].Value = "";
                                }

                                if (reader["SGFSTUDREMARKS"] != DBNull.Value)
                                {
                                    GradesDataGridView.Rows[rowIndex].Cells["RemarksColumn"].Value = reader["SGFSTUDREMARKS"].ToString();
                                }
                                else if (reader["SGFSTUDSUBJGRADE"] != DBNull.Value)
                                {
                                    UpdateRemarksCell(rowIndex, Convert.ToDouble(reader["SGFSTUDSUBJGRADE"]));
                                }
                                else
                                {
                                    GradesDataGridView.Rows[rowIndex].Cells["RemarksColumn"].Value = "";
                                }
                            }
                        }
                    }
                    statusLabel.Text = "Student grades loaded. You can edit the 'Grade' column.";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading data: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    statusLabel.Text = "Error loading data.";
                }
            }
        }

        private void GradesDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Check if the current cell is in the "RemarksColumn" and it's not a header row
            if (e.RowIndex >= 0 && GradesDataGridView.Columns[e.ColumnIndex].Name == "RemarksColumn")
            {
                // Get the value of the cell
                string remarksValue = e.Value as string;

                if (!string.IsNullOrEmpty(remarksValue))
                {
                    if (remarksValue.Equals("Passed", StringComparison.OrdinalIgnoreCase))
                    {
                        e.CellStyle.ForeColor = Color.Green;
                        e.CellStyle.SelectionForeColor = Color.Green; // Keep color when selected
                    }
                    else if (remarksValue.Equals("Failed", StringComparison.OrdinalIgnoreCase))
                    {
                        e.CellStyle.ForeColor = Color.Red;
                        e.CellStyle.SelectionForeColor = Color.Red; // Keep color when selected
                    }
                    else
                    {
                        // Reset to default if neither "Passed" nor "Failed"
                        e.CellStyle.ForeColor = GradesDataGridView.DefaultCellStyle.ForeColor;
                        e.CellStyle.SelectionForeColor = GradesDataGridView.DefaultCellStyle.SelectionForeColor;
                    }
                }
                else
                {
                    // Reset to default if value is null or empty
                    e.CellStyle.ForeColor = GradesDataGridView.DefaultCellStyle.ForeColor;
                    e.CellStyle.SelectionForeColor = GradesDataGridView.DefaultCellStyle.SelectionForeColor;
                }
            }
        }
        private void GradesDataGridView_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (GradesDataGridView.Columns[e.ColumnIndex].Name == "GradeColumn")
            {
                if (string.IsNullOrEmpty(e.FormattedValue?.ToString()))
                {
                    e.Cancel = false;
                    return;
                }

                if (!double.TryParse(e.FormattedValue.ToString(), out double gradeValue))
                {
                    MessageBox.Show("Please enter a valid numeric grade.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                }
                else if (gradeValue < 1.0 || gradeValue > 5.0)
                {
                    MessageBox.Show("Grade must be between 1.0 and 5.0.", "Invalid Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                }
            }
        }


        private void GradesDataGridView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && GradesDataGridView.Columns[e.ColumnIndex].Name == "GradeColumn")
            {
                DataGridViewRow row = GradesDataGridView.Rows[e.RowIndex];
                object gradeValueObj = row.Cells["GradeColumn"].Value;

                if (gradeValueObj != null && double.TryParse(gradeValueObj.ToString(), out double gradeValue))
                {
                    UpdateRemarksCell(e.RowIndex, gradeValue);
                }
                else
                {
                    row.Cells["RemarksColumn"].Value = "";
                }
            }
        }

        private void UpdateRemarksCell(int rowIndex, double gradeValue)
        {
            DataGridViewRow row = GradesDataGridView.Rows[rowIndex];
            if (gradeValue >= 1.0 && gradeValue <= 3.0)
            {
                row.Cells["RemarksColumn"].Value = "Passed";
            }
            else if (gradeValue > 3.0 && gradeValue <= 5.0)
            {
                row.Cells["RemarksColumn"].Value = "Failed";
            }
            else
            {
                row.Cells["RemarksColumn"].Value = "";
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (GradesDataGridView.Rows.Count == 0)
            {
                MessageBox.Show("No grades to save. Please load student data first.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrWhiteSpace(IdNumberTextBox.Text) || !long.TryParse(IdNumberTextBox.Text.Trim(), out long studentId))
            {
                MessageBox.Show("Invalid or missing Student ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    int updatedCount = 0;
                    int insertedCount = 0;

                    foreach (DataGridViewRow row in GradesDataGridView.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string edpCode = row.Cells["EDPCodeColumn"].Value?.ToString();
                        string subjectCode = row.Cells["SubjectCodeColumn"].Value?.ToString();
                        object gradeObj = row.Cells["GradeColumn"].Value;
                        string remarks = row.Cells["RemarksColumn"].Value?.ToString() ?? "";

                        if (string.IsNullOrEmpty(edpCode) || string.IsNullOrEmpty(subjectCode)) continue;

                        double? gradeValue = null;
                        if (gradeObj != null && double.TryParse(gradeObj.ToString(), out double parsedGrade))
                        {
                            gradeValue = parsedGrade;
                        }

                        if (gradeValue.HasValue)
                        {
                            string checkQuery = "SELECT COUNT(*) FROM StudentGradeFile WHERE SGFSTUDID = @StudentId AND SGFSTUDEDPCODE = @EdpCode";
                            int existingCount = 0;
                            using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                            {
                                checkCmd.Parameters.AddWithValue("@StudentId", studentId);
                                checkCmd.Parameters.AddWithValue("@EdpCode", edpCode);
                                existingCount = (int)checkCmd.ExecuteScalar();
                            }

                            if (existingCount > 0)
                            {
                                string updateQuery = "UPDATE StudentGradeFile SET SGFSTUDSUBJGRADE = @Grade, SGFSTUDREMARKS = @Remarks, SGFSTUDSUBJCODE = @SubjectCode WHERE SGFSTUDID = @StudentId AND SGFSTUDEDPCODE = @EdpCode";
                                using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                                {
                                    updateCmd.Parameters.AddWithValue("@StudentId", studentId);
                                    updateCmd.Parameters.AddWithValue("@EdpCode", edpCode);
                                    updateCmd.Parameters.AddWithValue("@SubjectCode", subjectCode);
                                    updateCmd.Parameters.AddWithValue("@Grade", gradeValue.Value);
                                    updateCmd.Parameters.AddWithValue("@Remarks", remarks);
                                    updateCmd.ExecuteNonQuery();
                                    updatedCount++;
                                }
                            }
                            else
                            {
                                string insertQuery = "INSERT INTO StudentGradeFile (SGFSTUDID, SGFSTUDEDPCODE, SGFSTUDSUBJCODE, SGFSTUDSUBJGRADE, SGFSTUDREMARKS) VALUES (@StudentId, @EdpCode, @SubjectCode, @Grade, @Remarks)";
                                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                                {
                                    insertCmd.Parameters.AddWithValue("@StudentId", studentId);
                                    insertCmd.Parameters.AddWithValue("@EdpCode", edpCode);
                                    insertCmd.Parameters.AddWithValue("@SubjectCode", subjectCode);
                                    insertCmd.Parameters.AddWithValue("@Grade", gradeValue.Value);
                                    insertCmd.Parameters.AddWithValue("@Remarks", remarks);
                                    insertCmd.ExecuteNonQuery();
                                    insertedCount++;
                                }
                            }
                        }
                    }
                    MessageBox.Show($"{insertedCount} grade(s) inserted, {updatedCount} grade(s) updated successfully.", "Save Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    statusLabel.Text = "Grades saved successfully.";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving grades: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    statusLabel.Text = "Error saving grades.";
                }
            }
        }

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
    }
}