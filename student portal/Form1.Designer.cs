namespace student_portal;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;
    private Panel loginPanel = null!;
    private Panel portalPanel = null!;
    private TextBox usernameTextBox = null!;
    private TextBox passwordTextBox = null!;
    private TextBox codeTextBox = null!;
    private TextBox nameTextBox = null!;
    private TextBox unitTextBox = null!;
    private TextBox lecturerTextBox = null!;
    private Label welcomeLabel = null!;
    private DataGridView subjectsGrid = null!;
    private Button saveButton = null!;
    private Button updateButton = null!;
    private Button deleteButton = null!;
    private Button clearButton = null!;
    private Button logoutButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        loginPanel = new Panel();
        portalPanel = new Panel();
        usernameTextBox = new TextBox();
        passwordTextBox = new TextBox();
        codeTextBox = new TextBox();
        nameTextBox = new TextBox();
        unitTextBox = new TextBox();
        lecturerTextBox = new TextBox();
        welcomeLabel = new Label();
        subjectsGrid = new DataGridView();
        saveButton = new Button();
        updateButton = new Button();
        deleteButton = new Button();
        clearButton = new Button();
        logoutButton = new Button();
        var loginTitle = new Label();
        var usernameLabel = new Label();
        var passwordLabel = new Label();
        var hintLabel = new Label();
        var detailsGroup = new GroupBox();
        var codeLabel = new Label();
        var nameLabel = new Label();
        var unitLabel = new Label();
        var lecturerLabel = new Label();
        var loginButton = new Button();

        SuspendLayout();
        loginPanel.SuspendLayout();
        portalPanel.SuspendLayout();
        detailsGroup.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)subjectsGrid).BeginInit();

        Text = "Student Portal";
        ClientSize = new Size(950, 600);
        MinimumSize = new Size(850, 500);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;

        loginPanel.Location = new Point(0, 0);
        loginPanel.Size = new Size(950, 600);
        loginPanel.BackColor = Color.FromArgb(238, 244, 250);
        loginPanel.Visible = false;
        loginTitle.Text = "STUDENT PORTAL";
        loginTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
        loginTitle.AutoSize = true;
        loginTitle.Location = new Point(330, 100);
        usernameLabel.Text = "Username";
        usernameLabel.AutoSize = true;
        usernameLabel.Location = new Point(285, 190);
        usernameTextBox.Location = new Point(400, 185);
        usernameTextBox.Size = new Size(260, 23);
        passwordLabel.Text = "Password";
        passwordLabel.AutoSize = true;
        passwordLabel.Location = new Point(285, 240);
        passwordTextBox.Location = new Point(400, 235);
        passwordTextBox.Size = new Size(260, 23);
        passwordTextBox.UseSystemPasswordChar = true;
        loginButton.Text = "Login";
        loginButton.Location = new Point(400, 290);
        loginButton.Size = new Size(260, 38);
        loginButton.Click += LoginButton_Click;
        hintLabel.Text = "Demo login: student / student123";
        hintLabel.AutoSize = true;
        hintLabel.ForeColor = Color.DimGray;
        hintLabel.Location = new Point(400, 345);
        loginPanel.Controls.AddRange(new Control[] { loginTitle, usernameLabel, usernameTextBox, passwordLabel, passwordTextBox, loginButton, hintLabel });

        portalPanel.Location = new Point(0, 0);
        portalPanel.Size = new Size(950, 600);
        portalPanel.Padding = new Padding(18);
        portalPanel.BackColor = Color.White;
        portalPanel.Visible = true;
        welcomeLabel.Text = "Welcome, Student";
        welcomeLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        welcomeLabel.AutoSize = true;
        welcomeLabel.Location = new Point(18, 15);
        logoutButton.Text = "Logout";
        logoutButton.Location = new Point(830, 12);
        logoutButton.Size = new Size(85, 30);
        logoutButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        logoutButton.Click += LogoutButton_Click;

        detailsGroup.Text = "Subject unit details";
        detailsGroup.Location = new Point(18, 55);
        detailsGroup.Size = new Size(897, 115);
        detailsGroup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        codeLabel.Text = "Code"; codeLabel.AutoSize = true; codeLabel.Location = new Point(15, 25);
        codeTextBox.Location = new Point(15, 47); codeTextBox.Size = new Size(175, 23);
        nameLabel.Text = "Name"; nameLabel.AutoSize = true; nameLabel.Location = new Point(225, 25);
        nameTextBox.Location = new Point(225, 47); nameTextBox.Size = new Size(175, 23);
        unitLabel.Text = "Units"; unitLabel.AutoSize = true; unitLabel.Location = new Point(435, 25);
        unitTextBox.Location = new Point(435, 47); unitTextBox.Size = new Size(90, 23);
        lecturerLabel.Text = "Lecturer"; lecturerLabel.AutoSize = true; lecturerLabel.Location = new Point(555, 25);
        lecturerTextBox.Location = new Point(555, 47); lecturerTextBox.Size = new Size(145, 23);
        saveButton.Text = "Save"; saveButton.Location = new Point(715, 43); saveButton.Size = new Size(75, 30); saveButton.Click += SaveButton_Click;
        updateButton.Text = "Update"; updateButton.Location = new Point(715, 78); updateButton.Size = new Size(75, 30); updateButton.Click += UpdateButton_Click;
        deleteButton.Text = "Delete"; deleteButton.Location = new Point(805, 78); deleteButton.Size = new Size(75, 30); deleteButton.Click += DeleteButton_Click;
        clearButton.Text = "Clear"; clearButton.Location = new Point(805, 43); clearButton.Size = new Size(75, 30); clearButton.Click += ClearButton_Click;
        detailsGroup.Controls.AddRange(new Control[] { codeLabel, codeTextBox, nameLabel, nameTextBox, unitLabel, unitTextBox, lecturerLabel, lecturerTextBox, saveButton, updateButton, deleteButton, clearButton });

        subjectsGrid.Location = new Point(18, 185);
        subjectsGrid.Size = new Size(897, 355);
        subjectsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        subjectsGrid.ReadOnly = true;
        subjectsGrid.AllowUserToAddRows = false;
        subjectsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        subjectsGrid.MultiSelect = false;
        subjectsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        subjectsGrid.SelectionChanged += SubjectsGrid_SelectionChanged;
        portalPanel.Controls.AddRange(new Control[] { welcomeLabel, logoutButton, detailsGroup, subjectsGrid });

        Controls.Add(portalPanel);
        Controls.Add(loginPanel);
        portalPanel.BringToFront();
        portalPanel.Visible = true;
        loginPanel.Visible = false;

        ((System.ComponentModel.ISupportInitialize)subjectsGrid).EndInit();
        detailsGroup.ResumeLayout(false);
        detailsGroup.PerformLayout();
        portalPanel.ResumeLayout(false);
        portalPanel.PerformLayout();
        loginPanel.ResumeLayout(false);
        loginPanel.PerformLayout();
        ResumeLayout(false);
    }
}