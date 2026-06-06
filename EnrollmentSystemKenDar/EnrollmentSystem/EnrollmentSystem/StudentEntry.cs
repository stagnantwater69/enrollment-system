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
    public partial class StudentEntry : Form
    {
        private bool dataModified = false;
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\School\APPSDEV\New folder\EnrollmentSystemKenDar\EnrollmentSystem\EnrollmentSystem\EnrollmentDataBase.mdf"";Integrated Security=True;Connect Timeout=30";


        public StudentEntry()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IdNumberTextBox.Text) ||
                string.IsNullOrWhiteSpace(FirstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(LastNameTextBox.Text) ||
                CourseComboBox.SelectedItem == null ||
                YearComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all required fields (ID Number, First Name, Last Name, Course, Year Level).",
                    "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(IdNumberTextBox.Text.Trim(), out int studentIdValue))
            {
                MessageBox.Show("ID Number must be a valid numeric value.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                IdNumberTextBox.Focus();
                IdNumberTextBox.SelectAll();
                return;
            }

            try
            {
                using (SqlConnection studentConnection = new SqlConnection(connectionString))
                {
                    studentConnection.Open();

                    // Check if Student ID already exists
                    string checkIdQuery = "SELECT COUNT(*) FROM STUDENTFILE WHERE STFSTUDID = @StudentId";
                    using (SqlCommand checkIdCmd = new SqlCommand(checkIdQuery, studentConnection))
                    {
                        checkIdCmd.Parameters.AddWithValue("@StudentId", studentIdValue);
                        int existingIdCount = (int)checkIdCmd.ExecuteScalar();
                        if (existingIdCount > 0)
                        {
                            MessageBox.Show($"Student ID '{studentIdValue}' already exists. Please use a different ID.",
                                "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            IdNumberTextBox.Focus();
                            IdNumberTextBox.SelectAll();
                            return;
                        }
                    }

                    // If ID does not exist, proceed with insertion
                    // Using direct INSERT for simplicity and better control over parameters
                    string insertSql = @"INSERT INTO STUDENTFILE 
                                        (STFSTUDID, STFSTUDLNAME, STFSTUDFNAME, STFSTUDMNAME, 
                                         STFSTUDCOURSE, STFSTUDYEAR, STFSTUDREMARKS, STFSTUDSTATUS)
                                        VALUES 
                                        (@STFSTUDID, @STFSTUDLNAME, @STFSTUDFNAME, @STFSTUDMNAME, 
                                         @STFSTUDCOURSE, @STFSTUDYEAR, @STFSTUDREMARKS, @STFSTUDSTATUS)";

                    using (SqlCommand insertCmd = new SqlCommand(insertSql, studentConnection))
                    {
                        insertCmd.Parameters.AddWithValue("@STFSTUDID", studentIdValue);
                        insertCmd.Parameters.AddWithValue("@STFSTUDLNAME", LastNameTextBox.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@STFSTUDFNAME", FirstNameTextBox.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@STFSTUDMNAME", MiddleInitialTextBox.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@STFSTUDCOURSE", CourseComboBox.SelectedItem.ToString());

                        int yearLevel = 0;
                        string selectedYear = YearComboBox.SelectedItem.ToString();
                        if (selectedYear == "1st Year") yearLevel = 1;
                        else if (selectedYear == "2nd Year") yearLevel = 2;
                        else if (selectedYear == "3rd Year") yearLevel = 3;
                        else if (selectedYear == "4th Year") yearLevel = 4;

                        if (yearLevel == 0)
                        {
                            MessageBox.Show("Invalid Year Level selected.", "Invalid Input",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        insertCmd.Parameters.AddWithValue("@STFSTUDYEAR", yearLevel);
                        insertCmd.Parameters.AddWithValue("@STFSTUDREMARKS", RemarksComboBox.SelectedItem?.ToString() ?? "");
                        insertCmd.Parameters.AddWithValue("@STFSTUDSTATUS", "AC");

                        insertCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Student information saved successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearForm();
                    dataModified = false;
                }
            }
            catch (SqlException sqlEx)
            {
                // The explicit check above should prevent most PK violations,
                // but this catch block is still good for other potential SQL errors.
                MessageBox.Show($"Database error: {sqlEx.Message}\n\nError Number: {sqlEx.Number}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (FormatException formatEx)
            {
                MessageBox.Show($"Invalid data format: {formatEx.Message}",
                    "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void ClearForm()
        {
            IdNumberTextBox.Clear();
            FirstNameTextBox.Clear();
            MiddleInitialTextBox.Clear();
            LastNameTextBox.Clear();
            CourseComboBox.SelectedIndex = -1;
            YearComboBox.SelectedIndex = -1;
            RemarksComboBox.SelectedIndex = -1;
            dataModified = false;
            IdNumberTextBox.Focus();
        }

        private void IdNumberTextBox_TextChanged(object sender, EventArgs e)
        {
            dataModified = true;
        }

        private void FirstNameTextBox_TextChanged(object sender, EventArgs e)
        {
            dataModified = true;
        }

        private void MiddleInitialTextBox_TextChanged(object sender, EventArgs e)
        {
            dataModified = true;
        }

        private void LastNameTextBox_TextChanged(object sender, EventArgs e)
        {
            dataModified = true;
        }

        private void CourseComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataModified = true;
        }

        private void YearComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataModified = true;
        }

        private void RemarksComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataModified = true;
        }
    }
}