using System.Drawing;
using System.Windows.Forms;

namespace ArmenianLebaneseTranslator.Forms
{
    partial class Translator_Form
    {
        private void InitializeComponent()
        {
            this.heading = new Label();
            this.hint = new Label();
            this.btnBack = new Button();
            this.pair = new TableLayoutPanel();
            this.cmbSourceLanguage = new ComboBox();
            this.cmbTargetLanguage = new ComboBox();
            this.txbSourceLanguage = new TextBox();
            this.txbTargetLanguage = new TextBox();
            this.btnTranslate = new Button();
            this.btnCopy = new Button();
            this.btnClear = new Button();
            this.btnFavorite = new Button();
            this.btnHistory = new Button();
            this.btnFavorites = new Button();
            this.online = new CheckBox();
            this.status = new Label();
            this.SuspendLayout();
            this.heading.Name = "heading";
            this.heading.Location = new Point(28, 19);
            this.heading.Size = new Size(600, 53);
            this.heading.TabIndex = 0;
            this.heading.Text = "Translate";
            this.heading.ForeColor = Color.FromArgb(40, 93, 131);
            this.heading.UseMnemonic = false;
            this.heading.Font = new Font("Segoe UI", 26F, FontStyle.Bold);

            this.hint.Name = "hint";
            this.hint.Location = new Point(28, 74);
            this.hint.Size = new Size(650, 28);
            this.hint.TabIndex = 1;
            this.hint.Text = "Enter Armenian or Lebanese Arabic text in the left panel.";
            this.hint.ForeColor = Color.FromArgb(40, 93, 131);
            this.hint.UseMnemonic = false;

            this.btnBack.Name = "btnBack";
            this.btnBack.Location = new Point(846, 27);
            this.btnBack.Size = new Size(106, 38);
            this.btnBack.TabIndex = 2;
            this.btnBack.Text = "Back";
            this.btnBack.BackColor = Color.FromArgb(240, 247, 252);
            this.btnBack.ForeColor = Color.FromArgb(40, 93, 131);
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Cursor = Cursors.Hand;
            this.btnBack.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 234, 246);
            this.btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            this.pair.Name = "pair";
            this.pair.Location = new Point(28, 116);
            this.pair.Size = new Size(924, 376);
            this.pair.TabIndex = 3;
            this.pair.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.pair.ColumnCount = 2;
            this.pair.RowCount = 2;
            this.pair.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.pair.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.pair.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            this.pair.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.cmbSourceLanguage.Name = "cmbSourceLanguage";
            this.cmbSourceLanguage.Location = new Point(0, 0);
            this.cmbSourceLanguage.Size = new Size(250, 30);
            this.cmbSourceLanguage.TabIndex = 4;
            this.cmbSourceLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSourceLanguage.AccessibleName = "Source language";
            this.cmbSourceLanguage.Dock = DockStyle.Fill;
            this.cmbSourceLanguage.Margin = new Padding(0, 0, 9, 8);
            this.cmbSourceLanguage.Items.AddRange(new object[] { "Հայերէն · Armenian", "لبناني · Lebanese Arabic" });
            this.cmbSourceLanguage.SelectedIndex = 0;
            this.cmbSourceLanguage.SelectedIndexChanged += new System.EventHandler(this.SourceChanged);

            this.cmbTargetLanguage.Name = "cmbTargetLanguage";
            this.cmbTargetLanguage.Location = new Point(0, 0);
            this.cmbTargetLanguage.Size = new Size(250, 30);
            this.cmbTargetLanguage.TabIndex = 5;
            this.cmbTargetLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTargetLanguage.AccessibleName = "Target language";
            this.cmbTargetLanguage.Dock = DockStyle.Fill;
            this.cmbTargetLanguage.Margin = new Padding(9, 0, 0, 8);
            this.cmbTargetLanguage.Items.AddRange(new object[] { "Հայերէն · Armenian", "لبناني · Lebanese Arabic" });
            this.cmbTargetLanguage.SelectedIndex = 1;
            this.cmbTargetLanguage.SelectedIndexChanged += new System.EventHandler(this.TargetChanged);

            this.txbSourceLanguage.Name = "txbSourceLanguage";
            this.txbSourceLanguage.Location = new Point(0, 0);
            this.txbSourceLanguage.Size = new Size(410, 300);
            this.txbSourceLanguage.TabIndex = 6;
            this.txbSourceLanguage.BorderStyle = BorderStyle.FixedSingle;
            this.txbSourceLanguage.Dock = DockStyle.Fill;
            this.txbSourceLanguage.Margin = new Padding(0, 0, 9, 8);
            this.txbSourceLanguage.Multiline = true;
            this.txbSourceLanguage.ScrollBars = ScrollBars.Vertical;
            this.txbSourceLanguage.Font = new Font("Segoe UI", 20F);
            this.txbSourceLanguage.AccessibleName = "Text to translate";
            this.txbSourceLanguage.TextChanged += new System.EventHandler(this.InputChanged);

            this.txbTargetLanguage.Name = "txbTargetLanguage";
            this.txbTargetLanguage.Location = new Point(0, 0);
            this.txbTargetLanguage.Size = new Size(410, 300);
            this.txbTargetLanguage.TabIndex = 7;
            this.txbTargetLanguage.BorderStyle = BorderStyle.FixedSingle;
            this.txbTargetLanguage.Dock = DockStyle.Fill;
            this.txbTargetLanguage.Margin = new Padding(9, 0, 0, 8);
            this.txbTargetLanguage.Multiline = true;
            this.txbTargetLanguage.ScrollBars = ScrollBars.Vertical;
            this.txbTargetLanguage.Font = new Font("Segoe UI", 20F);
            this.txbTargetLanguage.AccessibleName = "Translation";
            this.txbTargetLanguage.ReadOnly = true;
            this.txbTargetLanguage.BackColor = Color.FromArgb(40, 93, 131);
            this.txbTargetLanguage.ForeColor = Color.White;
            this.txbTargetLanguage.RightToLeft = RightToLeft.Yes;

            this.btnTranslate.Name = "btnTranslate";
            this.btnTranslate.Location = new Point(28, 506);
            this.btnTranslate.Size = new Size(118, 40);
            this.btnTranslate.TabIndex = 8;
            this.btnTranslate.Text = "Translate";
            this.btnTranslate.BackColor = Color.FromArgb(40, 93, 131);
            this.btnTranslate.ForeColor = Color.White;
            this.btnTranslate.FlatStyle = FlatStyle.Flat;
            this.btnTranslate.UseVisualStyleBackColor = false;
            this.btnTranslate.Cursor = Cursors.Hand;
            this.btnTranslate.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.btnTranslate.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 127, 169);
            this.btnTranslate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnTranslate.Click += new System.EventHandler(this.btnTranslate_Click);

            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Location = new Point(154, 506);
            this.btnCopy.Size = new Size(75, 40);
            this.btnCopy.TabIndex = 9;
            this.btnCopy.Text = "Copy";
            this.btnCopy.BackColor = Color.FromArgb(240, 247, 252);
            this.btnCopy.ForeColor = Color.FromArgb(40, 93, 131);
            this.btnCopy.FlatStyle = FlatStyle.Flat;
            this.btnCopy.UseVisualStyleBackColor = false;
            this.btnCopy.Cursor = Cursors.Hand;
            this.btnCopy.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.btnCopy.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 234, 246);
            this.btnCopy.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnCopy.Enabled = false;
            this.btnCopy.Click += new System.EventHandler(this.CopyClick);

            this.btnClear.Name = "btnClear";
            this.btnClear.Location = new Point(237, 506);
            this.btnClear.Size = new Size(75, 40);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "Clear";
            this.btnClear.BackColor = Color.FromArgb(240, 247, 252);
            this.btnClear.ForeColor = Color.FromArgb(40, 93, 131);
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Cursor = Cursors.Hand;
            this.btnClear.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 234, 246);
            this.btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnClear.Click += new System.EventHandler(this.ClearClick);

            this.btnFavorite.Name = "btnFavorite";
            this.btnFavorite.Location = new Point(320, 506);
            this.btnFavorite.Size = new Size(135, 40);
            this.btnFavorite.TabIndex = 11;
            this.btnFavorite.Text = "Save favorite";
            this.btnFavorite.BackColor = Color.FromArgb(240, 247, 252);
            this.btnFavorite.ForeColor = Color.FromArgb(40, 93, 131);
            this.btnFavorite.FlatStyle = FlatStyle.Flat;
            this.btnFavorite.UseVisualStyleBackColor = false;
            this.btnFavorite.Cursor = Cursors.Hand;
            this.btnFavorite.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.btnFavorite.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 234, 246);
            this.btnFavorite.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnFavorite.Enabled = false;
            this.btnFavorite.Click += new System.EventHandler(this.FavoriteClick);

            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Location = new Point(463, 506);
            this.btnHistory.Size = new Size(100, 40);
            this.btnHistory.TabIndex = 12;
            this.btnHistory.Text = "History";
            this.btnHistory.BackColor = Color.FromArgb(240, 247, 252);
            this.btnHistory.ForeColor = Color.FromArgb(40, 93, 131);
            this.btnHistory.FlatStyle = FlatStyle.Flat;
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Cursor = Cursors.Hand;
            this.btnHistory.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.btnHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 234, 246);
            this.btnHistory.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);

            this.btnFavorites.Name = "btnFavorites";
            this.btnFavorites.Location = new Point(571, 506);
            this.btnFavorites.Size = new Size(106, 40);
            this.btnFavorites.TabIndex = 13;
            this.btnFavorites.Text = "Favorites";
            this.btnFavorites.BackColor = Color.FromArgb(240, 247, 252);
            this.btnFavorites.ForeColor = Color.FromArgb(40, 93, 131);
            this.btnFavorites.FlatStyle = FlatStyle.Flat;
            this.btnFavorites.UseVisualStyleBackColor = false;
            this.btnFavorites.Cursor = Cursors.Hand;
            this.btnFavorites.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.btnFavorites.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 234, 246);
            this.btnFavorites.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnFavorites.Click += new System.EventHandler(this.FavoritesClick);

            this.online.Name = "online";
            this.online.Location = new Point(763, 510);
            this.online.Size = new Size(190, 33);
            this.online.TabIndex = 14;
            this.online.Text = "Online preview";
            this.online.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.online.CheckedChanged += new System.EventHandler(this.OnlineChanged);

            this.status.Name = "status";
            this.status.Location = new Point(28, 558);
            this.status.Size = new Size(924, 49);
            this.status.TabIndex = 15;
            this.status.Text = "Offline phrasebook is ready.";
            this.status.ForeColor = Color.FromArgb(40, 93, 131);
            this.status.UseMnemonic = false;
            this.status.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            this.Controls.Add(this.heading);
            this.Controls.Add(this.hint);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.pair);
            this.pair.Controls.Add(this.cmbSourceLanguage, 0, 0);
            this.pair.Controls.Add(this.cmbTargetLanguage, 1, 0);
            this.pair.Controls.Add(this.txbSourceLanguage, 0, 1);
            this.pair.Controls.Add(this.txbTargetLanguage, 1, 1);
            this.Controls.Add(this.btnTranslate);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnFavorite);
            this.Controls.Add(this.btnHistory);
            this.Controls.Add(this.btnFavorites);
            this.Controls.Add(this.online);
            this.Controls.Add(this.status);
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(980, 616);
            this.MinimumSize = new Size(994, 590);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 11F);
            this.Text = "Translate | Armenian to Lebanese";
            this.Name = "Translator_Form";
            this.ResumeLayout(false);
        }

        private Label heading;
        private Label hint;
        private Button btnBack;
        private TableLayoutPanel pair;
        private ComboBox cmbSourceLanguage;
        private ComboBox cmbTargetLanguage;
        private TextBox txbSourceLanguage;
        private TextBox txbTargetLanguage;
        private Button btnTranslate;
        private Button btnCopy;
        private Button btnClear;
        private Button btnFavorite;
        private Button btnHistory;
        private Button btnFavorites;
        private CheckBox online;
        private Label status;
    }
}
