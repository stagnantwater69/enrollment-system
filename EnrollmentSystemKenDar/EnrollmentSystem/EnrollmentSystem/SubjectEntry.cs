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
    public partial class SubjectEntry : Form
    {
        // Connection string
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\School\APPSDEV\New folder\EnrollmentSystemKenDar\EnrollmentSystem\EnrollmentSystem\EnrollmentDataBase.mdf"";Integrated Security=True;Connect Timeout=30";

        public SubjectEntry()
        {
            InitializeComponent();

            InitializeDataGridView(); // Call this after InitializeComponent
            InitializeComboBoxes();
        }

        private void InitializeComboBoxes()
        {
            OfferingComboBox.SelectedIndex = -1;
            CategoryComboBox.SelectedIndex = -1;
            CourseCodeComboBox.SelectedIndex = -1;

            // Keep this if you want Prerequisite to be the default selection
            PrerequisiteRadioButton.Checked = true;
        }

        private void InitializeDataGridView()
        {
            // The columns are defined in the designer as:
            // SubjectCodeColumn, DescriptionColumn, UnitsColumn, RequisitColumn
            // This method can set additional runtime properties if needed.
            // For example, if you wanted to ensure specific columns are read-only from code:
            // if (SubjectDataGridView.Columns["SubjectCodeColumn"] != null)
            //     SubjectDataGridView.Columns["SubjectCodeColumn"].ReadOnly = true;

            SubjectDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SubjectDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            SubjectDataGridView.MultiSelect = false;
            SubjectDataGridView.AllowUserToAddRows = false;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(SubjectCodeTextBox.Text) ||
                    string.IsNullOrWhiteSpace(DescriptionTextBox.Text) ||
                    OfferingComboBox.SelectedItem == null ||
                    CategoryComboBox.SelectedItem == null ||
                    CourseCodeComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Some fields are missing! Please select values for all dropdowns and fill text fields.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool hasRequisiteData = false;
                foreach (DataGridViewRow dgvr in SubjectDataGridView.Rows)
                {
                    if (dgvr.Cells["SubjectCodeColumn"].Value != null && !string.IsNullOrWhiteSpace(dgvr.Cells["SubjectCodeColumn"].Value.ToString()))
                    {
                        hasRequisiteData = true;
                        break;
                    }
                }

                if (!string.IsNullOrWhiteSpace(RequisiteSubjectTextBox.Text) && !hasRequisiteData)
                {
                    MessageBox.Show("Requisite subject code entered but not added to the list. Please press Enter in the requisite field.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string checkDuplicateQuery = "SELECT COUNT(*) FROM SUBJECTFILE WHERE SFSUBJCODE = @SubjectCode AND SFSUBJCOURSECODE = @CourseCode";
                    using (SqlCommand checkCmd = new SqlCommand(checkDuplicateQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@SubjectCode", SubjectCodeTextBox.Text.Trim());
                        checkCmd.Parameters.AddWithValue("@CourseCode", CourseCodeComboBox.SelectedItem.ToString().Trim());
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("A subject with this code already exists for the selected course!", "Duplicate Entry",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string insertSubjectQuery = @"INSERT INTO SUBJECTFILE 
                        (SFSUBJCODE, SFSUBJDESC, SFSUBJUNITS, SFSUBJREGOFRNG, SFSUBJCATEGORY, 
                        SFSUBJSTATUS, SFSUBJCOURSECODE, SFSUBJCURRCODE) 
                        VALUES 
                        (@SubjectCode, @Description, @Units, @Offering, @Category, 
                        @Status, @CourseCode, @CurriculumCode)";

                    using (SqlCommand insertCmd = new SqlCommand(insertSubjectQuery, connection))
                    {
                        insertCmd.Parameters.AddWithValue("@SubjectCode", SubjectCodeTextBox.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@Description", DescriptionTextBox.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@Units", Convert.ToSingle(UnitsNumericUpDown.Value));

                        string offeringText = OfferingComboBox.SelectedItem.ToString().Trim();
                        insertCmd.Parameters.AddWithValue("@Offering", int.Parse(offeringText.Substring(0, offeringText.IndexOf(" "))));

                        string categoryText = CategoryComboBox.SelectedItem.ToString().Trim();
                        insertCmd.Parameters.AddWithValue("@Category", categoryText.Substring(0, Math.Min(categoryText.Length, 3)).ToUpper()); // LEC or LAB

                        insertCmd.Parameters.AddWithValue("@Status", "AC");
                        insertCmd.Parameters.AddWithValue("@CourseCode", CourseCodeComboBox.SelectedItem.ToString().Trim());
                        insertCmd.Parameters.AddWithValue("@CurriculumCode", string.IsNullOrWhiteSpace(CurriculumTextBox.Text) ? CourseCodeComboBox.SelectedItem.ToString().Trim() : CurriculumTextBox.Text.Trim());
                        insertCmd.ExecuteNonQuery();
                    }

                    if (hasRequisiteData) // Only insert if there's actual requisite data
                    {
                        string insertRequisiteQuery = @"INSERT INTO SUBJECTPREQFILE 
                            (SUBJCODE, SUBJPRECODE, SUBJCATEGORY) 
                            VALUES 
                            (@SubjectCode, @PrerequisiteCode, @Category)";

                        foreach (DataGridViewRow row in SubjectDataGridView.Rows)
                        {
                            if (row.Cells["SubjectCodeColumn"].Value == null || string.IsNullOrWhiteSpace(row.Cells["SubjectCodeColumn"].Value.ToString())) continue;

                            string requisiteType = row.Cells["RequisitColumn"].Value?.ToString() ?? ""; // Using the correct column name from Designer
                            string dbRequisiteType;

                            if (requisiteType.Equals("Prerequisite", StringComparison.OrdinalIgnoreCase))
                                dbRequisiteType = "PR";
                            else if (requisiteType.Equals("Corequisite", StringComparison.OrdinalIgnoreCase))
                                dbRequisiteType = "CO";
                            else
                            {
                                Console.WriteLine($"Skipping requisite {row.Cells["SubjectCodeColumn"].Value} due to missing type.");
                                continue;
                            }

                            using (SqlCommand insertReqCmd = new SqlCommand(insertRequisiteQuery, connection))
                            {
                                insertReqCmd.Parameters.AddWithValue("@SubjectCode", SubjectCodeTextBox.Text.Trim());
                                insertReqCmd.Parameters.AddWithValue("@PrerequisiteCode", row.Cells["SubjectCodeColumn"].Value.ToString());
                                insertReqCmd.Parameters.AddWithValue("@Category", dbRequisiteType);
                                insertReqCmd.ExecuteNonQuery();
                            }
                        }
                    }
                    MessageBox.Show("Entries Recorded.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                }
            }
            catch (SqlException sqlEx)
            {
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
                MessageBox.Show($"An unexpected error occurred: {ex.Message}\n{ex.StackTrace}", // Added StackTrace for better debugging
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
            SubjectCodeTextBox.Clear();
            DescriptionTextBox.Clear();
            UnitsNumericUpDown.Value = 3; 
            RequisiteSubjectTextBox.Clear();
            CurriculumTextBox.Clear();

            OfferingComboBox.SelectedIndex = -1;
            CategoryComboBox.SelectedIndex = -1;
            CourseCodeComboBox.SelectedIndex = -1;

            SubjectDataGridView.Rows.Clear();
            PrerequisiteRadioButton.Checked = true;
            SubjectCodeTextBox.Focus();
        }

        private void RequisiteSubjectTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                string subjectCodeToAdd = RequisiteSubjectTextBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(subjectCodeToAdd))
                {
                    return;
                }

                // Prevent adding the main subject as its own requisite
                if (subjectCodeToAdd.Equals(SubjectCodeTextBox.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("A subject cannot be a requisite of itself.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    RequisiteSubjectTextBox.Clear();
                    return;
                }

                int existingRowIndex = -1;
                for (int i = 0; i < SubjectDataGridView.Rows.Count; i++)
                {
                    if (SubjectDataGridView.Rows[i].Cells["SubjectCodeColumn"].Value != null &&
                        SubjectDataGridView.Rows[i].Cells["SubjectCodeColumn"].Value.ToString().Equals(subjectCodeToAdd, StringComparison.OrdinalIgnoreCase))
                    {
                        existingRowIndex = i;
                        break;
                    }
                }

                bool foundInDatabase = false;
                string description = "";
                string unitsDisplay = "";
                decimal unitsValue = 0;
                string dbCategory = ""; // Database category (LEC/LAB)

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT SFSUBJDESC, SFSUBJUNITS, SFSUBJCATEGORY FROM SUBJECTFILE WHERE SFSUBJCODE = @SubjectCode";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@SubjectCode", subjectCodeToAdd);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    foundInDatabase = true;
                                    description = reader["SFSUBJDESC"].ToString();
                                    unitsValue = Convert.ToDecimal(reader["SFSUBJUNITS"]);
                                    unitsDisplay = unitsValue.ToString("0.0");
                                    dbCategory = reader["SFSUBJCATEGORY"].ToString(); // e.g., LEC, LAB
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error accessing database: {ex.Message}", "Database Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                if (!foundInDatabase)
                {
                    MessageBox.Show("Subject Code not found in the database!", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    RequisiteSubjectTextBox.Focus();
                    RequisiteSubjectTextBox.SelectAll();
                    return;
                }

                string coPreValue = PrerequisiteRadioButton.Checked ? "Prerequisite" : "Corequisite";

                if (existingRowIndex >= 0)
                {
                    SubjectDataGridView.Rows[existingRowIndex].Cells["SubjectCodeColumn"].Value = subjectCodeToAdd;
                    SubjectDataGridView.Rows[existingRowIndex].Cells["DescriptionColumn"].Value = description;
                    SubjectDataGridView.Rows[existingRowIndex].Cells["UnitsColumn"].Value = unitsDisplay;
                    SubjectDataGridView.Rows[existingRowIndex].Cells["RequisitColumn"].Value = coPreValue; // Corrected column name
                    MessageBox.Show("Subject requisite data updated.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // The column names MUST match the .Name property of the DataGridViewTextBoxColumn instances
                    // As per your designer: SubjectCodeColumn, DescriptionColumn, UnitsColumn, RequisitColumn
                    int rowIndex = SubjectDataGridView.Rows.Add();
                    SubjectDataGridView.Rows[rowIndex].Cells["SubjectCodeColumn"].Value = subjectCodeToAdd;
                    SubjectDataGridView.Rows[rowIndex].Cells["DescriptionColumn"].Value = description;
                    SubjectDataGridView.Rows[rowIndex].Cells["UnitsColumn"].Value = unitsDisplay;
                    // SubjectDataGridView.Rows[rowIndex].Cells["CategoryColumn"].Value = dbCategory; // If you have a "Category" column in your DGV for requisites
                    SubjectDataGridView.Rows[rowIndex].Cells["RequisitColumn"].Value = coPreValue; // Corrected column name
                }
                RequisiteSubjectTextBox.Clear();
                RequisiteSubjectTextBox.Focus();
            }
        }
    }
}