namespace student_portal
{
    public partial class Form1 : Form
    {
        private int selectedId;

        public Form1()
        {
            InitializeComponent();
            passwordTextBox.KeyDown += PasswordTextBox_KeyDown;
            Shown += Form1_Shown;
        }

        private void Form1_Shown(object? sender, EventArgs e)
        {
            Database.Initialize();
            ShowLogin();
        }

        private void PasswordTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoginButton_Click(sender, e);
            }
        }

        private void ShowLogin()
        {
            loginPanel.Dock = DockStyle.Fill;
            portalPanel.Dock = DockStyle.Fill;
            loginPanel.Visible = true;
            portalPanel.Visible = false;
            usernameTextBox.Focus();
        }

        private void LoginButton_Click(object? sender, EventArgs e)
        {
            var fullName = Database.Login(usernameTextBox.Text, passwordTextBox.Text);
            if (fullName is null)
            {
                MessageBox.Show("Invalid username or password.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passwordTextBox.Clear();
                return;
            }

            welcomeLabel.Text = $"Welcome, {fullName}";
            loginPanel.Visible = false;
            portalPanel.Visible = true;
            LoadSubjects();
        }

        private void LoadSubjects()
        {
            subjectsGrid.DataSource = Database.GetSubjectUnits();
            subjectsGrid.ClearSelection();
            ClearFields();
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            if (!TryReadSubject(out var subject)) return;
            Database.SaveSubjectUnit(subject!);
            LoadSubjects();
            MessageBox.Show("Subject unit saved.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateButton_Click(object? sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Select a subject unit from the table first.");
                return;
            }
            if (!TryReadSubject(out var subject)) return;
            Database.UpdateSubjectUnit(subject! with { });
            LoadSubjects();
            MessageBox.Show("Subject unit updated.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeleteButton_Click(object? sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Select a subject unit from the table first.");
                return;
            }

            var confirmation = MessageBox.Show(
                "Are you sure you want to delete this subject unit?",
                "Confirm delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (confirmation != DialogResult.Yes) return;

            Database.DeleteSubjectUnit(selectedId);
            LoadSubjects();
            MessageBox.Show("Subject unit deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool TryReadSubject(out SubjectUnit? subject)
        {
            subject = null;
            if (!int.TryParse(unitTextBox.Text, out var units) || units < 1)
            {
                MessageBox.Show("Unit must be a positive whole number.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(codeTextBox.Text) || string.IsNullOrWhiteSpace(nameTextBox.Text) || string.IsNullOrWhiteSpace(lecturerTextBox.Text))
            {
                MessageBox.Show("Please complete all subject fields.");
                return false;
            }
            subject = new SubjectUnit(selectedId, codeTextBox.Text.Trim(), nameTextBox.Text.Trim(), units, lecturerTextBox.Text.Trim());
            return true;
        }

        private void ClearButton_Click(object? sender, EventArgs e) => ClearFields();

        private void ClearFields()
        {
            selectedId = 0;
            codeTextBox.Clear(); nameTextBox.Clear(); unitTextBox.Clear(); lecturerTextBox.Clear();
            subjectsGrid.ClearSelection();
        }

        private void SubjectsGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (subjectsGrid.CurrentRow?.DataBoundItem is not SubjectUnit subject) return;
            selectedId = subject.Id;
            codeTextBox.Text = subject.Code; nameTextBox.Text = subject.Name;
            unitTextBox.Text = subject.Unit.ToString(); lecturerTextBox.Text = subject.Lecturer;
        }

        private void LogoutButton_Click(object? sender, EventArgs e)
        {
            passwordTextBox.Clear();
            ShowLogin();
        }
    }
}
