using System.Drawing;
using System.Windows.Forms;

namespace ArmenianLebaneseTranslator.Forms
{
    partial class Choice_Form
    {
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Choice_Form));
            this.pnlTranslateMode = new Panel();
            this.pnlLearningMode = new Panel();
            this.appTitle = new Label();
            this.welcome = new Label();
            this.learningTitle = new Label();
            this.learningHint = new Label();
            this.translate_mode = new PictureBox();
            this.learning_mode = new PictureBox();
            this.btnTranslateMode = new Button();
            this.btnLearningMode = new Button();
            this.logout = new Button();
            this.SuspendLayout();
            this.pnlTranslateMode.Name = "pnlTranslateMode";
            this.pnlTranslateMode.Location = new Point(0, 0);
            this.pnlTranslateMode.Size = new Size(450, 550);
            this.pnlTranslateMode.TabIndex = 0;
            this.pnlTranslateMode.BackColor = Color.White;

            this.pnlLearningMode.Name = "pnlLearningMode";
            this.pnlLearningMode.Location = new Point(450, 0);
            this.pnlLearningMode.Size = new Size(450, 550);
            this.pnlLearningMode.TabIndex = 1;
            this.pnlLearningMode.BackColor = Color.FromArgb(68, 127, 169);

            this.appTitle.Name = "appTitle";
            this.appTitle.Location = new Point(36, 28);
            this.appTitle.Size = new Size(391, 48);
            this.appTitle.TabIndex = 2;
            this.appTitle.Text = "Armenian to Lebanese";
            this.appTitle.ForeColor = Color.FromArgb(40, 93, 131);
            this.appTitle.UseMnemonic = false;
            this.appTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);

            this.welcome.Name = "welcome";
            this.welcome.Location = new Point(36, 88);
            this.welcome.Size = new Size(391, 50);
            this.welcome.TabIndex = 3;
            this.welcome.Text = "Choose the mode you want to use.";
            this.welcome.ForeColor = Color.FromArgb(40, 93, 131);
            this.welcome.UseMnemonic = false;

            this.learningTitle.Name = "learningTitle";
            this.learningTitle.Location = new Point(36, 31);
            this.learningTitle.Size = new Size(391, 48);
            this.learningTitle.TabIndex = 4;
            this.learningTitle.Text = "Learn by practising";
            this.learningTitle.ForeColor = Color.White;
            this.learningTitle.UseMnemonic = false;
            this.learningTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);

            this.learningHint.Name = "learningHint";
            this.learningHint.Location = new Point(36, 88);
            this.learningHint.Size = new Size(391, 50);
            this.learningHint.TabIndex = 5;
            this.learningHint.Text = "Build vocabulary with short exercises.";
            this.learningHint.ForeColor = Color.White;
            this.learningHint.UseMnemonic = false;

            this.translate_mode.Name = "translate_mode";
            this.translate_mode.Location = new Point(45, 148);
            this.translate_mode.Size = new Size(360, 274);
            this.translate_mode.TabIndex = 6;
            this.translate_mode.SizeMode = PictureBoxSizeMode.Zoom;
            this.translate_mode.TabStop = false;
            this.translate_mode.Cursor = Cursors.Hand;
            this.translate_mode.Click += new System.EventHandler(this.btnTranslateMode_Click);
            this.translate_mode.Image = ((Image)(resources.GetObject("translate_mode.Image")));

            this.learning_mode.Name = "learning_mode";
            this.learning_mode.Location = new Point(45, 148);
            this.learning_mode.Size = new Size(360, 274);
            this.learning_mode.TabIndex = 7;
            this.learning_mode.SizeMode = PictureBoxSizeMode.Zoom;
            this.learning_mode.TabStop = false;
            this.learning_mode.Cursor = Cursors.Hand;
            this.learning_mode.Click += new System.EventHandler(this.btnLearningMode_Click);
            this.learning_mode.Image = global::ArmenianLebaneseTranslator.Properties.Resources.Learning_Mode;

            this.btnTranslateMode.Name = "btnTranslateMode";
            this.btnTranslateMode.Location = new Point(36, 438);
            this.btnTranslateMode.Size = new Size(378, 46);
            this.btnTranslateMode.TabIndex = 8;
            this.btnTranslateMode.Text = "Translate mode";
            this.btnTranslateMode.BackColor = Color.FromArgb(40, 93, 131);
            this.btnTranslateMode.ForeColor = Color.White;
            this.btnTranslateMode.FlatStyle = FlatStyle.Flat;
            this.btnTranslateMode.UseVisualStyleBackColor = false;
            this.btnTranslateMode.Cursor = Cursors.Hand;
            this.btnTranslateMode.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.btnTranslateMode.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 127, 169);
            this.btnTranslateMode.Click += new System.EventHandler(this.btnTranslateMode_Click);

            this.btnLearningMode.Name = "btnLearningMode";
            this.btnLearningMode.Location = new Point(36, 438);
            this.btnLearningMode.Size = new Size(378, 46);
            this.btnLearningMode.TabIndex = 9;
            this.btnLearningMode.Text = "Learning mode";
            this.btnLearningMode.BackColor = Color.White;
            this.btnLearningMode.ForeColor = Color.FromArgb(40, 93, 131);
            this.btnLearningMode.FlatStyle = FlatStyle.Flat;
            this.btnLearningMode.UseVisualStyleBackColor = false;
            this.btnLearningMode.Cursor = Cursors.Hand;
            this.btnLearningMode.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.btnLearningMode.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 234, 246);
            this.btnLearningMode.Click += new System.EventHandler(this.btnLearningMode_Click);

            this.logout.Name = "logout";
            this.logout.Location = new Point(36, 493);
            this.logout.Size = new Size(125, 35);
            this.logout.TabIndex = 10;
            this.logout.Text = "Log out";
            this.logout.BackColor = Color.FromArgb(240, 247, 252);
            this.logout.ForeColor = Color.FromArgb(40, 93, 131);
            this.logout.FlatStyle = FlatStyle.Flat;
            this.logout.UseVisualStyleBackColor = false;
            this.logout.Cursor = Cursors.Hand;
            this.logout.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.logout.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 234, 246);
            this.logout.Click += new System.EventHandler(this.LogoutClick);

            this.Controls.Add(this.pnlTranslateMode);
            this.Controls.Add(this.pnlLearningMode);
            this.pnlTranslateMode.Controls.Add(this.appTitle);
            this.pnlTranslateMode.Controls.Add(this.welcome);
            this.pnlLearningMode.Controls.Add(this.learningTitle);
            this.pnlLearningMode.Controls.Add(this.learningHint);
            this.pnlTranslateMode.Controls.Add(this.translate_mode);
            this.pnlLearningMode.Controls.Add(this.learning_mode);
            this.pnlTranslateMode.Controls.Add(this.btnTranslateMode);
            this.pnlLearningMode.Controls.Add(this.btnLearningMode);
            this.pnlTranslateMode.Controls.Add(this.logout);
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(900, 550);
            this.MinimumSize = new Size(916, 589);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 11F);
            this.Text = "Choose a mode | Armenian to Lebanese";
            this.Name = "Choice_Form";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.ResumeLayout(false);
        }

        private Panel pnlTranslateMode;
        private Panel pnlLearningMode;
        private Label appTitle;
        private Label welcome;
        private Label learningTitle;
        private Label learningHint;
        private PictureBox translate_mode;
        private PictureBox learning_mode;
        private Button btnTranslateMode;
        private Button btnLearningMode;
        private Button logout;
    }
}
