using System;
using System.Windows.Forms;

namespace ArmenianLebaneseTranslator.Forms.Learning_Form_Categories
{
    public partial class Color_Form : Form
    {
        public Color_Form() { InitializeComponent(); }

        private void btnBack_Click(object sender, EventArgs e) => Close();

        private void btnRedTranslate_Click(object sender, EventArgs e) =>
            lblReds.Text = Phrasebook.Lookup(lblRed.Text, true);

        private void btnOrangeTranslate_Click(object sender, EventArgs e) =>
            lblOranges.Text = Phrasebook.Lookup(lblOrange.Text, true);

        private void btnYellowTranslate_Click(object sender, EventArgs e) =>
            lblYellows.Text = Phrasebook.Lookup(lblYellow.Text, true);

        private void btnGreenTranslate_Click(object sender, EventArgs e) =>
            lblGreens.Text = Phrasebook.Lookup(lblGreen.Text, true);

        private void btnBlueTranslate_Click(object sender, EventArgs e) =>
            lblBlues.Text = Phrasebook.Lookup(lblBlue.Text, true);

        private void btnPurpleTranslate_Click(object sender, EventArgs e) =>
            lblPurples.Text = Phrasebook.Lookup(lblPurple.Text, true);

        private void btnPinkTranslate_Click(object sender, EventArgs e) =>
            lblPinks.Text = Phrasebook.Lookup(lblPink.Text, true);

        private void btnWhiteTranslate_Click(object sender, EventArgs e) =>
            lblWhites.Text = Phrasebook.Lookup(lblWhite.Text, true);

        private void btnBlackTranslate_Click(object sender, EventArgs e) =>
            lblBlacks.Text = Phrasebook.Lookup(lblBlack.Text, true);
    }
}
