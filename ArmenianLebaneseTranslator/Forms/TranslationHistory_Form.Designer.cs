using System.Drawing;
using System.Windows.Forms;

namespace ArmenianLebaneseTranslator.Forms
{
    partial class TranslationHistory_Form
    {
        private void InitializeComponent()
        {
            this.heading = new Label();
            this.back = new Button();
            this.searchLabel = new Label();
            this.search = new TextBox();
            this.entries = new ListView();
            this.open = new Button();
            this.copy = new Button();
            this.delete = new Button();
            this.status = new Label();
            this.SuspendLayout();
            this.heading.Name = "heading";
            this.heading.Location = new Point(28, 21);
            this.heading.Size = new Size(570, 48);
            this.heading.TabIndex = 0;
            this.heading.Text = "Translation history";
            this.heading.ForeColor = Color.FromArgb(40, 93, 131);
            this.heading.UseMnemonic = false;
            this.heading.Font = new Font("Segoe UI", 25F, FontStyle.Bold);

            this.back.Name = "back";
            this.back.Location = new Point(780, 27);
            this.back.Size = new Size(97, 38);
            this.back.TabIndex = 1;
            this.back.Text = "Back";
            this.back.BackColor = Color.FromArgb(240, 247, 252);
            this.back.ForeColor = Color.FromArgb(40, 93, 131);
            this.back.FlatStyle = FlatStyle.Flat;
            this.back.UseVisualStyleBackColor = false;
            this.back.Cursor = Cursors.Hand;
            this.back.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.back.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 234, 246);
            this.back.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.back.Click += new System.EventHandler(this.BackClick);

            this.searchLabel.Name = "searchLabel";
            this.searchLabel.Location = new Point(28, 86);
            this.searchLabel.Size = new Size(70, 29);
            this.searchLabel.TabIndex = 2;
            this.searchLabel.Text = "Search";
            this.searchLabel.ForeColor = Color.FromArgb(40, 93, 131);
            this.searchLabel.UseMnemonic = false;

            this.search.Name = "search";
            this.search.Location = new Point(100, 83);
            this.search.Size = new Size(777, 30);
            this.search.TabIndex = 3;
            this.search.BorderStyle = BorderStyle.FixedSingle;
            this.search.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.search.AccessibleName = "Search translations";
            this.search.TextChanged += new System.EventHandler(this.SearchChanged);

            this.entries.Name = "entries";
            this.entries.Location = new Point(28, 126);
            this.entries.Size = new Size(849, 338);
            this.entries.TabIndex = 4;
            this.entries.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.entries.View = View.Details;
            this.entries.FullRowSelect = true;
            this.entries.MultiSelect = false;
            this.entries.HideSelection = false;
            this.entries.AccessibleName = "Saved translations";
            this.entries.Columns.Add("Source", 320);
            this.entries.Columns.Add("Translation", 320);
            this.entries.Columns.Add("Date", 140);
            this.entries.SelectedIndexChanged += new System.EventHandler(this.SelectionChanged);
            this.entries.DoubleClick += new System.EventHandler(this.OpenClick);

            this.open.Name = "open";
            this.open.Location = new Point(28, 480);
            this.open.Size = new Size(104, 38);
            this.open.TabIndex = 5;
            this.open.Text = "Open";
            this.open.BackColor = Color.FromArgb(40, 93, 131);
            this.open.ForeColor = Color.White;
            this.open.FlatStyle = FlatStyle.Flat;
            this.open.UseVisualStyleBackColor = false;
            this.open.Cursor = Cursors.Hand;
            this.open.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.open.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 127, 169);
            this.open.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.open.Enabled = false;
            this.open.Click += new System.EventHandler(this.OpenClick);

            this.copy.Name = "copy";
            this.copy.Location = new Point(141, 480);
            this.copy.Size = new Size(160, 38);
            this.copy.TabIndex = 6;
            this.copy.Text = "Copy translation";
            this.copy.BackColor = Color.FromArgb(240, 247, 252);
            this.copy.ForeColor = Color.FromArgb(40, 93, 131);
            this.copy.FlatStyle = FlatStyle.Flat;
            this.copy.UseVisualStyleBackColor = false;
            this.copy.Cursor = Cursors.Hand;
            this.copy.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.copy.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 234, 246);
            this.copy.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.copy.Enabled = false;
            this.copy.Click += new System.EventHandler(this.CopyClick);

            this.delete.Name = "delete";
            this.delete.Location = new Point(311, 480);
            this.delete.Size = new Size(143, 38);
            this.delete.TabIndex = 7;
            this.delete.Text = "Delete entry";
            this.delete.BackColor = Color.FromArgb(240, 247, 252);
            this.delete.ForeColor = Color.FromArgb(40, 93, 131);
            this.delete.FlatStyle = FlatStyle.Flat;
            this.delete.UseVisualStyleBackColor = false;
            this.delete.Cursor = Cursors.Hand;
            this.delete.FlatAppearance.BorderColor = Color.FromArgb(188, 207, 220);
            this.delete.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 234, 246);
            this.delete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.delete.Enabled = false;
            this.delete.Click += new System.EventHandler(this.DeleteClick);

            this.status.Name = "status";
            this.status.Location = new Point(28, 528);
            this.status.Size = new Size(849, 36);
            this.status.TabIndex = 8;
            this.status.Text = "";
            this.status.ForeColor = Color.FromArgb(40, 93, 131);
            this.status.UseMnemonic = false;
            this.status.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            this.Controls.Add(this.heading);
            this.Controls.Add(this.back);
            this.Controls.Add(this.searchLabel);
            this.Controls.Add(this.search);
            this.Controls.Add(this.entries);
            this.Controls.Add(this.open);
            this.Controls.Add(this.copy);
            this.Controls.Add(this.delete);
            this.Controls.Add(this.status);
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(905, 569);
            this.MinimumSize = new Size(800, 505);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 11F);
            this.Text = "Translation history | Armenian to Lebanese";
            this.Name = "TranslationHistory_Form";
            this.ResumeLayout(false);
        }

        private Label heading;
        private Button back;
        private Label searchLabel;
        private TextBox search;
        private ListView entries;
        private Button open;
        private Button copy;
        private Button delete;
        private Label status;
    }
}
