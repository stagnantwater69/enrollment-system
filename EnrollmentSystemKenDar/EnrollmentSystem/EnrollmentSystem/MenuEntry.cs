using System;
using System.Windows.Forms;

namespace EnrollmentSystem
{
    public partial class MenuEntry : Form
    {
        public MenuEntry()
        {
            InitializeComponent();
        }

        private void LoginController_Load(object sender, EventArgs e)
        {
            UpdateStatus("System ready. Please select an option.");
        }

        private void StudentEntryButton_Click(object sender, EventArgs e)
        {
            HandleFormOpening("Student Entry", new StudentEntry());
        }

        private void SubjectEntryButton_Click(object sender, EventArgs e)
        {
            HandleFormOpening("Subject Entry", new SubjectEntry());
        }

        // This one seems to be a typo in your original code (SubjectScheduleEntryutton_Click)
        // I'll assume it was meant for SubjectScheduleEntryButton or it's unused.
        // For clarity, I'm commenting it out. If it was intentional, you can uncomment it.
        // private void SubjectScheduleEntryutton_Click(object sender, EventArgs e)
        // {
        // }

        private void StudentEnrollmentEntryButton_Click(object sender, EventArgs e)
        {
            HandleFormOpening("Student Enrollment Entry", new StudentEnrollmentEntry());
        }

        private void SubjectScheduleEntryButton_Click(object sender, EventArgs e)
        {
            HandleFormOpening("Subject Schedule Entry", new SubjectScheduleEntry());
        }

        // New Event Handler for StudentGradeEntryButton
        private void StudentGradeEntryButton_Click(object sender, EventArgs e)
        {
            // Assuming you have a StudentGradeEntry form created
            HandleFormOpening("Student Grade Entry", new StudentGradeEntry());
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit the system?",
                "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void HandleFormOpening(string formName, Form form)
        {
            try
            {
                UpdateStatus($"Opening {formName}...");
                OpenForm(form);
                UpdateStatus("Ready");
            }
            catch (Exception ex)
            {
                HandleError($"Error opening {formName}: {ex.Message}");
            }
        }

        private void OpenForm(Form form)
        {
            try
            {
                form.StartPosition = FormStartPosition.CenterScreen;
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error opening form: {ex.Message}", ex);
            }
        }

        private void HandleError(string errorMessage)
        {
            MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            UpdateStatus(errorMessage);
        }

        private void UpdateStatus(string message)
        {
            if (statusLabel != null && !statusLabel.IsDisposed) // Check if control exists and not disposed
            {
                statusLabel.Text = message;
            }
            if (statusStrip != null && !statusStrip.IsDisposed)
            {
                statusStrip.Refresh();
            }
        }

        private void footerPanel_Paint(object sender, PaintEventArgs e)
        {
            // This can usually be left empty unless custom painting is needed.
        }
    }
}