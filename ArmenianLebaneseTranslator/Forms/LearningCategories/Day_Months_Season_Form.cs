using System;
using System.Windows.Forms;

namespace ArmenianLebaneseTranslator.Forms.Learning_Form_Categories
{
    public partial class Day_Months_Season_Form : Form
    {
        public Day_Months_Season_Form() { InitializeComponent(); }

        internal Day_Months_Season_Form(string category) : this()
        {
            if (category == "Months") sections.SelectedTab = tabMonths;
            else if (category == "Seasons") sections.SelectedTab = tabSeasons;
        }

        private void btnBack_Click(object sender, EventArgs e) => Close();

        private void btnSpringTranslate_Click(object sender, EventArgs e) =>
            lblSprings.Text = Phrasebook.Lookup(lblSpring.Text, true);

        private void btnSummerTranslate_Click(object sender, EventArgs e) =>
            lblSummers.Text = Phrasebook.Lookup(lblSummer.Text, true);

        private void btnAutumnTranslate_Click(object sender, EventArgs e) =>
            lblAutumns.Text = Phrasebook.Lookup(lblAutumn.Text, true);

        private void btnWinterTranslate_Click(object sender, EventArgs e) =>
            lblWinters.Text = Phrasebook.Lookup(lblWinter.Text, true);

        private void btnMondayTranslate_Click(object sender, EventArgs e) =>
            lblMondays.Text = Phrasebook.Lookup(lblMonday.Text, true);

        private void btnTuesdayTranslate_Click(object sender, EventArgs e) =>
            lblTuesdays.Text = Phrasebook.Lookup(lblTuesday.Text, true);

        private void btnWednesdayTranslate_Click(object sender, EventArgs e) =>
            lblWednesdays.Text = Phrasebook.Lookup(lblWednesday.Text, true);

        private void btnThursdayTranslate_Click(object sender, EventArgs e) =>
            lblThursdays.Text = Phrasebook.Lookup(lblThursday.Text, true);

        private void btnFridayTranslate_Click(object sender, EventArgs e) =>
            lblFridays.Text = Phrasebook.Lookup(lblFriday.Text, true);

        private void btnSaturdayTranslate_Click(object sender, EventArgs e) =>
            lblSaturdays.Text = Phrasebook.Lookup(lblSaturday.Text, true);

        private void btnSundayTranslate_Click(object sender, EventArgs e) =>
            lblSundays.Text = Phrasebook.Lookup(lblSunday.Text, true);

        private void btnJanuaryTranslate_Click(object sender, EventArgs e) =>
            lblJanuarys.Text = Phrasebook.Lookup(lblJanuary.Text, true);

        private void btnFebruaryTranslate_Click(object sender, EventArgs e) =>
            lblFebruarys.Text = Phrasebook.Lookup(lblFebruary.Text, true);

        private void btnMarchTranslate_Click(object sender, EventArgs e) =>
            lblMarchs.Text = Phrasebook.Lookup(lblMarch.Text, true);

        private void btnAprilTranslate_Click(object sender, EventArgs e) =>
            lblAprils.Text = Phrasebook.Lookup(lblApril.Text, true);

        private void btnMayTranslate_Click(object sender, EventArgs e) =>
            lblMays.Text = Phrasebook.Lookup(lblMay.Text, true);

        private void btnJuneTranslate_Click(object sender, EventArgs e) =>
            lblJunes.Text = Phrasebook.Lookup(lblJune.Text, true);

        private void btnJulyTranslate_Click(object sender, EventArgs e) =>
            lblJulys.Text = Phrasebook.Lookup(lblJuly.Text, true);

        private void btnAugustTranslate_Click(object sender, EventArgs e) =>
            lblAugusts.Text = Phrasebook.Lookup(lblAugust.Text, true);

        private void btnSeptemberTranslate_Click(object sender, EventArgs e) =>
            lblSeptembers.Text = Phrasebook.Lookup(lblSeptember.Text, true);

        private void btnOctoberTranslate_Click(object sender, EventArgs e) =>
            lblOctobers.Text = Phrasebook.Lookup(lblOctober.Text, true);

        private void btnNovemberTranslate_Click(object sender, EventArgs e) =>
            lblNovembers.Text = Phrasebook.Lookup(lblNovember.Text, true);

        private void btnDecemberTranslate_Click(object sender, EventArgs e) =>
            lblDecembers.Text = Phrasebook.Lookup(lblDecember.Text, true);
    }
}
