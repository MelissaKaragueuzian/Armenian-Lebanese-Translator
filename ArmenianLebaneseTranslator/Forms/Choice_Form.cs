using System;
using System.Windows.Forms;

namespace ArmenianLebaneseTranslator.Forms
{
    public partial class Choice_Form : Form
    {
        private ProfileStore store;
        private Profile profile;

        public Choice_Form() { InitializeComponent(); }

        internal Choice_Form(ProfileStore store, Profile profile) : this()
        {
            this.store = store;
            this.profile = profile;
            welcome.Text = "Welcome, " + profile.Name + ". Choose a mode.";
        }

        private void btnTranslateMode_Click(object sender, EventArgs e)
        {
            using (var form = new Translator_Form(store, profile))
                FormNavigation.Open(this, form);
        }

        private void btnLearningMode_Click(object sender, EventArgs e)
        {
            using (var form = new Learning_Form(store, profile))
                FormNavigation.Open(this, form);
        }

        private void LogoutClick(object sender, EventArgs e) => Close();
    }
}
