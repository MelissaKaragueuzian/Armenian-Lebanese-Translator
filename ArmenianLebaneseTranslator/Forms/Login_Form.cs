using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using ArmenianLebaneseTranslator.Forms;

namespace ArmenianLebaneseTranslator
{
    public partial class Login_Form : Form
    {
        private ProfileStore store;
        private bool checking;

        public Login_Form() { InitializeComponent(); }
        internal Login_Form(ProfileStore store) : this() { this.store = store; }

        private void ShowPasswordChanged(object sender, EventArgs e)
        {
            txbPassword.UseSystemPasswordChar = !showPassword.Checked;
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            using (var form = new Sign_up_Forms(store))
            {
                if (FormNavigation.Open(this, form) != DialogResult.OK) return;
                txbEmail.Text = form.RegisteredEmail;
                status.Text = "Account created. Sign in with your password.";
                txbPassword.Focus();
            }
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (store == null || !store.HasLegacyFile) return;
            checking = true;
            btnSignIn.Enabled = btnSignUp.Enabled = false;
            status.Text = "Updating older accounts to protected password storage…";
            try
            {
                await Task.Run(store.MigrateLegacy);
                status.Text = "Older accounts are ready. Sign in with your existing password.";
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is FormatException)
            {
                status.Text = "Legacy account migration could not finish. Check access to the old account file and Data folder.";
            }
            finally
            {
                checking = false;
                btnSignIn.Enabled = btnSignUp.Enabled = true;
            }
        }

        private async void btnSignIn_Click(object sender, EventArgs e)
        {
            string email = txbEmail.Text.Trim();
            string password = txbPassword.Text;
            if (email.Length == 0 || password.Length == 0)
            {
                status.Text = "Enter both your email and password.";
                return;
            }

            Profile profile = null;
            checking = true;
            btnSignIn.Enabled = btnSignUp.Enabled = false;
            status.Text = "Checking your password…";
            try
            {
                profile = await Task.Run(() => store.SignIn(email, password));
                status.Text = profile == null ? "That email and password do not match a local account." : "";
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is FormatException)
            { status.Text = "The local account could not be read. Check access to the Data folder."; }
            finally
            {
                checking = false;
                btnSignIn.Enabled = btnSignUp.Enabled = true;
            }

            if (profile == null) return;
            txbPassword.Clear();
            showPassword.Checked = false;
            using (var form = new Choice_Form(store, profile))
                FormNavigation.Open(this, form);
            status.Text = "You are signed out.";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (checking) e.Cancel = true;
            base.OnFormClosing(e);
        }
    }
}
