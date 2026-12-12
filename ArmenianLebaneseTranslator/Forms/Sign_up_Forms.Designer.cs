using System.Drawing;
using System.Windows.Forms;

namespace ArmenianLebaneseTranslator.Forms
{
    partial class Sign_up_Forms
    {
        private void InitializeComponent()
        {
            this.heading = new Label();
            this.firstLabel = new Label();
            this.lastLabel = new Label();
            this.txbFirstName = new TextBox();
            this.txbLastName = new TextBox();
            this.emailLabel = new Label();
            this.txbEmail = new TextBox();
            this.passwordLabel = new Label();
            this.txbPassword = new TextBox();
            this.showPassword = new CheckBox();
            this.btnSignUp = new Button();
            this.status = new Label();
            this.pnlWelcome = new Panel();
            this.welcomeTitle = new Label();
            this.welcomeText = new Label();
            this.welcomeImage = new PictureBox();
            this.btnBack = new Button();
            this.SuspendLayout();
            this.heading.Name = "heading";
            this.heading.Location = new Point(36, 29);
            this.heading.Size = new Size(390, 55);
            this.heading.TabIndex = 0;
            this.heading.Text = "Create an account";
            this.heading.ForeColor = Color.FromArgb(40, 93, 131);
            this.heading.UseMnemonic = false;
            this.heading.Font = new Font("Segoe UI", 25F, FontStyle.Bold);

            this.firstLabel.Name = "firstLabel";
            this.firstLabel.Location = new Point(39, 96);
            this.firstLabel.Size = new Size(175, 25);
            this.firstLabel.TabIndex = 1;
            this.firstLabel.Text = "First name";
            this.firstLabel.ForeColor = Color.FromArgb(40, 93, 131);
            this.firstLabel.UseMnemonic = false;

            this.lastLabel.Name = "lastLabel";
            this.lastLabel.Location = new Point(229, 96);
            this.lastLabel.Size = new Size(182, 25);
            this.lastLabel.TabIndex = 2;
            this.lastLabel.Text = "Last name";
            this.lastLabel.ForeColor = Color.FromArgb(40, 93, 131);
            this.lastLabel.UseMnemonic = false;

            this.txbFirstName.Name = "txbFirstName";
            this.txbFirstName.Location = new Point(39, 124);
            this.txbFirstName.Size = new Size(175, 30);
            this.txbFirstName.TabIndex = 3;
            this.txbFirstName.BorderStyle = BorderStyle.FixedSingle;
            this.txbFirstName.AccessibleName = "First name";
            this.txbFirstName.MaxLength = 55;

            this.txbLastName.Name = "txbLastName";
            this.txbLastName.Location = new Point(229, 124);
            this.txbLastName.Size = new Size(182, 30);
            this.txbLastName.TabIndex = 4;
            this.txbLastName.BorderStyle = BorderStyle.FixedSingle;
            this.txbLastName.AccessibleName = "Last name";
            this.txbLastName.MaxLength = 55;

            this.emailLabel.Name = "emailLabel";
            this.emailLabel.Location = new Point(39, 173);
            this.emailLabel.Size = new Size(369, 25);
            this.emailLabel.TabIndex = 5;
            this.emailLabel.Text = "Email";
            this.emailLabel.ForeColor = Color.FromArgb(40, 93, 131);
            this.emailLabel.UseMnemonic = false;

            this.txbEmail.Name = "txbEmail";
            this.txbEmail.Location = new Point(39, 201);
            this.txbEmail.Size = new Size(372, 30);
            this.txbEmail.TabIndex = 6;
            this.txbEmail.BorderStyle = BorderStyle.FixedSingle;
            this.txbEmail.AccessibleName = "Email";
            this.txbEmail.MaxLength = 254;

            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Location = new Point(39, 250);
            this.passwordLabel.Size = new Size(372, 25);
            this.passwordLabel.TabIndex = 7;
            this.passwordLabel.Text = "Password  •  8 characters minimum";
            this.passwordLabel.ForeColor = Color.FromArgb(40, 93, 131);
            this.passwordLabel.UseMnemonic = false;

            this.txbPassword.Name = "txbPassword";
            this.txbPassword.Location = new Point(39, 278);
            this.txbPassword.Size = new Size(372, 30);
            this.txbPassword.TabIndex = 8;
            this.txbPassword.BorderStyle = BorderStyle.FixedSingle;
            this.txbPassword.AccessibleName = "Password";
            this.txbPassword.UseSystemPasswordChar = true;
            this.txbPassword.MaxLength = 256;

            this.showPassword.Name = "showPassword";
            this.showPassword.Location = new Point(39, 319);
            this.showPassword.Size = new Size(250, 32);
            this.showPassword.TabIndex = 9;
            this.showPassword.Text = "Show password";
            this.showPassword.CheckedChanged += new System.EventHandler(this.ShowPasswordChanged);

            this.btnSignUp.Name = "btnSignUp";
            this.btnSignUp.Location = new Point(39, 365);
            this.btnSignUp.Size = new Size(372, 44);
            this.btnSignUp.TabIndex = 10;
            this.btnSignUp.Text = "Sign up";
            this.btnSignUp.BackColor = Color.FromArgb(40, 93, 131);
            this.btnSignUp.ForeColor = Color.White;
            this.btnSignUp.FlatStyle = FlatStyle.Flat;
            this.btnSignUp.UseVisualStyleBackColor = false;
            this.btnSignUp.Cursor = Cursors.Hand;
            this.btnSignUp.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.btnSignUp.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 127, 169);
            this.btnSignUp.Click += new System.EventHandler(this.btnSignUp_Click);

            this.status.Name = "status";
            this.status.Location = new Point(39, 419);
            this.status.Size = new Size(374, 61);
            this.status.TabIndex = 11;
            this.status.Text = "";
            this.status.ForeColor = Color.FromArgb(40, 93, 131);
            this.status.UseMnemonic = false;

            this.pnlWelcome.Name = "pnlWelcome";
            this.pnlWelcome.Location = new Point(450, 0);
            this.pnlWelcome.Size = new Size(390, 520);
            this.pnlWelcome.TabIndex = 12;
            this.pnlWelcome.BackColor = Color.FromArgb(68, 127, 169);

            this.welcomeTitle.Name = "welcomeTitle";
            this.welcomeTitle.Location = new Point(28, 51);
            this.welcomeTitle.Size = new Size(335, 83);
            this.welcomeTitle.TabIndex = 13;
            this.welcomeTitle.Text = "Welcome";
            this.welcomeTitle.ForeColor = Color.White;
            this.welcomeTitle.UseMnemonic = false;
            this.welcomeTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);

            this.welcomeText.Name = "welcomeText";
            this.welcomeText.Location = new Point(30, 145);
            this.welcomeText.Size = new Size(326, 67);
            this.welcomeText.TabIndex = 14;
            this.welcomeText.Text = "Save the Lebanese Arabic you learn, one word or phrase at a time.";
            this.welcomeText.ForeColor = Color.White;
            this.welcomeText.UseMnemonic = false;

            this.welcomeImage.Name = "welcomeImage";
            this.welcomeImage.Location = new Point(86, 205);
            this.welcomeImage.Size = new Size(215, 208);
            this.welcomeImage.TabIndex = 15;
            this.welcomeImage.SizeMode = PictureBoxSizeMode.Zoom;
            this.welcomeImage.TabStop = false;
            this.welcomeImage.Image = global::ArmenianLebaneseTranslator.Properties.Resources.Learning_Mode;

            this.btnBack.Name = "btnBack";
            this.btnBack.Location = new Point(30, 435);
            this.btnBack.Size = new Size(326, 43);
            this.btnBack.TabIndex = 16;
            this.btnBack.Text = "Return to sign in";
            this.btnBack.BackColor = Color.White;
            this.btnBack.ForeColor = Color.FromArgb(40, 93, 131);
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Cursor = Cursors.Hand;
            this.btnBack.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 234, 246);
            this.btnBack.Click += new System.EventHandler(this.BackClick);

            this.Controls.Add(this.heading);
            this.Controls.Add(this.firstLabel);
            this.Controls.Add(this.lastLabel);
            this.Controls.Add(this.txbFirstName);
            this.Controls.Add(this.txbLastName);
            this.Controls.Add(this.emailLabel);
            this.Controls.Add(this.txbEmail);
            this.Controls.Add(this.passwordLabel);
            this.Controls.Add(this.txbPassword);
            this.Controls.Add(this.showPassword);
            this.Controls.Add(this.btnSignUp);
            this.Controls.Add(this.status);
            this.Controls.Add(this.pnlWelcome);
            this.pnlWelcome.Controls.Add(this.welcomeTitle);
            this.pnlWelcome.Controls.Add(this.welcomeText);
            this.pnlWelcome.Controls.Add(this.welcomeImage);
            this.pnlWelcome.Controls.Add(this.btnBack);
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(840, 520);
            this.MinimumSize = new Size(856, 559);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 11F);
            this.Text = "Sign up | Armenian to Lebanese";
            this.Name = "Sign_up_Forms";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.AcceptButton = this.btnSignUp;
            this.ResumeLayout(false);
        }

        private Label heading;
        private Label firstLabel;
        private Label lastLabel;
        private TextBox txbFirstName;
        private TextBox txbLastName;
        private Label emailLabel;
        private TextBox txbEmail;
        private Label passwordLabel;
        private TextBox txbPassword;
        private CheckBox showPassword;
        private Button btnSignUp;
        private Label status;
        private Panel pnlWelcome;
        private Label welcomeTitle;
        private Label welcomeText;
        private PictureBox welcomeImage;
        private Button btnBack;
    }
}

