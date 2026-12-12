using System.Drawing;
using System.Windows.Forms;

namespace ArmenianLebaneseTranslator
{
    partial class Login_Form
    {
        private void InitializeComponent()
        {
            this.heading = new Label();
            this.brand = new Label();
            this.emailLabel = new Label();
            this.txbEmail = new TextBox();
            this.passwordLabel = new Label();
            this.txbPassword = new TextBox();
            this.showPassword = new CheckBox();
            this.btnSignIn = new Button();
            this.status = new Label();
            this.pnlWelcome = new Panel();
            this.welcomeTitle = new Label();
            this.welcomeText = new Label();
            this.welcomeImage = new PictureBox();
            this.btnSignUp = new Button();
            this.SuspendLayout();
            this.heading.Name = "heading";
            this.heading.Location = new Point(36, 48);
            this.heading.Size = new Size(370, 55);
            this.heading.TabIndex = 0;
            this.heading.Text = "Sign in";
            this.heading.ForeColor = Color.FromArgb(40, 93, 131);
            this.heading.UseMnemonic = false;
            this.heading.Font = new Font("Segoe UI", 29F, FontStyle.Bold);

            this.brand.Name = "brand";
            this.brand.Location = new Point(39, 110);
            this.brand.Size = new Size(377, 37);
            this.brand.TabIndex = 1;
            this.brand.Text = "Armenian to Lebanese  •  Հայերէն";
            this.brand.ForeColor = Color.FromArgb(40, 93, 131);
            this.brand.UseMnemonic = false;

            this.emailLabel.Name = "emailLabel";
            this.emailLabel.Location = new Point(39, 164);
            this.emailLabel.Size = new Size(369, 25);
            this.emailLabel.TabIndex = 2;
            this.emailLabel.Text = "Email";
            this.emailLabel.ForeColor = Color.FromArgb(40, 93, 131);
            this.emailLabel.UseMnemonic = false;

            this.txbEmail.Name = "txbEmail";
            this.txbEmail.Location = new Point(39, 192);
            this.txbEmail.Size = new Size(372, 30);
            this.txbEmail.TabIndex = 3;
            this.txbEmail.BorderStyle = BorderStyle.FixedSingle;
            this.txbEmail.AccessibleName = "Email";
            this.txbEmail.MaxLength = 254;

            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Location = new Point(39, 237);
            this.passwordLabel.Size = new Size(369, 25);
            this.passwordLabel.TabIndex = 4;
            this.passwordLabel.Text = "Password";
            this.passwordLabel.ForeColor = Color.FromArgb(40, 93, 131);
            this.passwordLabel.UseMnemonic = false;

            this.txbPassword.Name = "txbPassword";
            this.txbPassword.Location = new Point(39, 265);
            this.txbPassword.Size = new Size(372, 30);
            this.txbPassword.TabIndex = 5;
            this.txbPassword.BorderStyle = BorderStyle.FixedSingle;
            this.txbPassword.AccessibleName = "Password";
            this.txbPassword.UseSystemPasswordChar = true;
            this.txbPassword.MaxLength = 256;

            this.showPassword.Name = "showPassword";
            this.showPassword.Location = new Point(39, 307);
            this.showPassword.Size = new Size(220, 32);
            this.showPassword.TabIndex = 6;
            this.showPassword.Text = "Show password";
            this.showPassword.CheckedChanged += new System.EventHandler(this.ShowPasswordChanged);

            this.btnSignIn.Name = "btnSignIn";
            this.btnSignIn.Location = new Point(39, 353);
            this.btnSignIn.Size = new Size(372, 44);
            this.btnSignIn.TabIndex = 7;
            this.btnSignIn.Text = "Sign in";
            this.btnSignIn.BackColor = Color.FromArgb(40, 93, 131);
            this.btnSignIn.ForeColor = Color.White;
            this.btnSignIn.FlatStyle = FlatStyle.Flat;
            this.btnSignIn.UseVisualStyleBackColor = false;
            this.btnSignIn.Cursor = Cursors.Hand;
            this.btnSignIn.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.btnSignIn.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 127, 169);
            this.btnSignIn.Click += new System.EventHandler(this.btnSignIn_Click);

            this.status.Name = "status";
            this.status.Location = new Point(39, 407);
            this.status.Size = new Size(374, 55);
            this.status.TabIndex = 8;
            this.status.Text = "";
            this.status.ForeColor = Color.FromArgb(40, 93, 131);
            this.status.UseMnemonic = false;

            this.pnlWelcome.Name = "pnlWelcome";
            this.pnlWelcome.Location = new Point(450, 0);
            this.pnlWelcome.Size = new Size(390, 520);
            this.pnlWelcome.TabIndex = 9;
            this.pnlWelcome.BackColor = Color.FromArgb(68, 127, 169);

            this.welcomeTitle.Name = "welcomeTitle";
            this.welcomeTitle.Location = new Point(28, 51);
            this.welcomeTitle.Size = new Size(335, 83);
            this.welcomeTitle.TabIndex = 10;
            this.welcomeTitle.Text = "New here?";
            this.welcomeTitle.ForeColor = Color.White;
            this.welcomeTitle.UseMnemonic = false;
            this.welcomeTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);

            this.welcomeText.Name = "welcomeText";
            this.welcomeText.Location = new Point(30, 145);
            this.welcomeText.Size = new Size(326, 67);
            this.welcomeText.TabIndex = 11;
            this.welcomeText.Text = "Create a local account to keep your translations and learning progress.";
            this.welcomeText.ForeColor = Color.White;
            this.welcomeText.UseMnemonic = false;

            this.welcomeImage.Name = "welcomeImage";
            this.welcomeImage.Location = new Point(86, 205);
            this.welcomeImage.Size = new Size(215, 208);
            this.welcomeImage.TabIndex = 12;
            this.welcomeImage.SizeMode = PictureBoxSizeMode.Zoom;
            this.welcomeImage.TabStop = false;
            this.welcomeImage.Image = global::ArmenianLebaneseTranslator.Properties.Resources.Learning_Mode;

            this.btnSignUp.Name = "btnSignUp";
            this.btnSignUp.Location = new Point(30, 435);
            this.btnSignUp.Size = new Size(326, 43);
            this.btnSignUp.TabIndex = 13;
            this.btnSignUp.Text = "Create an account";
            this.btnSignUp.BackColor = Color.White;
            this.btnSignUp.ForeColor = Color.FromArgb(40, 93, 131);
            this.btnSignUp.FlatStyle = FlatStyle.Flat;
            this.btnSignUp.UseVisualStyleBackColor = false;
            this.btnSignUp.Cursor = Cursors.Hand;
            this.btnSignUp.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.btnSignUp.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 234, 246);
            this.btnSignUp.Click += new System.EventHandler(this.btnSignUp_Click);

            this.Controls.Add(this.heading);
            this.Controls.Add(this.brand);
            this.Controls.Add(this.emailLabel);
            this.Controls.Add(this.txbEmail);
            this.Controls.Add(this.passwordLabel);
            this.Controls.Add(this.txbPassword);
            this.Controls.Add(this.showPassword);
            this.Controls.Add(this.btnSignIn);
            this.Controls.Add(this.status);
            this.Controls.Add(this.pnlWelcome);
            this.pnlWelcome.Controls.Add(this.welcomeTitle);
            this.pnlWelcome.Controls.Add(this.welcomeText);
            this.pnlWelcome.Controls.Add(this.welcomeImage);
            this.pnlWelcome.Controls.Add(this.btnSignUp);
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(840, 520);
            this.MinimumSize = new Size(856, 559);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 11F);
            this.Text = "Sign in | Armenian to Lebanese";
            this.Name = "Login_Form";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.AcceptButton = this.btnSignIn;
            this.ResumeLayout(false);
        }

        private Label heading;
        private Label brand;
        private Label emailLabel;
        private TextBox txbEmail;
        private Label passwordLabel;
        private TextBox txbPassword;
        private CheckBox showPassword;
        private Button btnSignIn;
        private Label status;
        private Panel pnlWelcome;
        private Label welcomeTitle;
        private Label welcomeText;
        private PictureBox welcomeImage;
        private Button btnSignUp;
    }
}

