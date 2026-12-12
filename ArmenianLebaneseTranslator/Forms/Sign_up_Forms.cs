using System;
using System.IO;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ArmenianLebaneseTranslator.Forms
{
    public partial class Sign_up_Forms : Form
    {
        private ProfileStore store;
        private bool saving;
        internal string RegisteredEmail { get; private set; }

        public Sign_up_Forms() { InitializeComponent(); }
        internal Sign_up_Forms(ProfileStore store) : this() { this.store = store; }

        private void BackClick(object sender, EventArgs e) => Close();
        private void ShowPasswordChanged(object sender, EventArgs e)
        {
            txbPassword.UseSystemPasswordChar = !showPassword.Checked;
        }

        private async void btnSignUp_Click(object sender, EventArgs e)
        {
            string first = txbFirstName.Text.Trim();
            string last = txbLastName.Text.Trim();
            string email = txbEmail.Text.Trim();
            string password = txbPassword.Text;
            if (first.Length == 0 || last.Length == 0 || email.Length == 0 || password.Length == 0)
            {
                status.Text = "Fill in all four fields.";
                return;
            }
            if (password.Length < 8)
            {
                status.Text = "Use at least eight characters for your password.";
                return;
            }

            saving = true;
            btnSignUp.Enabled = btnBack.Enabled = false;
            status.Text = "Creating your account…";
            try
            {
                if (new MailAddress(email).Address != email) throw new FormatException();
                await Task.Run(() => store.Register(first + " " + last, email, password));
                RegisteredEmail = email;
            }
            catch (FormatException) { status.Text = "Enter a valid email address."; }
            catch (InvalidOperationException ex) { status.Text = ex.Message; }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            { status.Text = "The account could not be saved. Check access to the Data folder."; }
            finally
            {
                saving = false;
                btnSignUp.Enabled = btnBack.Enabled = true;
            }

            if (RegisteredEmail != null) DialogResult = DialogResult.OK;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (saving) e.Cancel = true;
            base.OnFormClosing(e);
        }
    }
}
