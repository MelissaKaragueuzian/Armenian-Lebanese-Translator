using System.Windows.Forms;

namespace ArmenianLebaneseTranslator.Forms
{
    internal static class FormNavigation
    {
        internal static DialogResult Open(Form owner, Form next)
        {
            owner.Hide();
            try
            {
                return next.ShowDialog(owner);
            }
            finally
            {
                if (!owner.IsDisposed) owner.Show();
            }
        }
    }
}
