using System;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace ArmenianLebaneseTranslator.Forms
{
    public partial class Translator_Form : Form
    {
        private ProfileStore store;
        private Profile profile;
        private TranslationEntry result;
        private bool updating;
        private bool translating;

        public Translator_Form() { InitializeComponent(); }

        internal Translator_Form(ProfileStore store, Profile profile) : this()
        {
            this.store = store;
            this.profile = profile;
            SetLanguage(profile.FromArabic);
            online.Checked = !profile.OfflineOnly;
        }

        private void SourceChanged(object sender, EventArgs e)
        {
            if (!updating && cmbSourceLanguage.SelectedIndex >= 0)
                SetLanguage(cmbSourceLanguage.SelectedIndex == 1);
        }

        private void TargetChanged(object sender, EventArgs e)
        {
            if (!updating && cmbTargetLanguage.SelectedIndex >= 0)
                SetLanguage(cmbTargetLanguage.SelectedIndex == 0);
        }

        private void SetLanguage(bool fromArabic)
        {
            updating = true;
            cmbSourceLanguage.SelectedIndex = fromArabic ? 1 : 0;
            cmbTargetLanguage.SelectedIndex = fromArabic ? 0 : 1;
            txbSourceLanguage.RightToLeft = fromArabic ? RightToLeft.Yes : RightToLeft.No;
            txbTargetLanguage.RightToLeft = fromArabic ? RightToLeft.No : RightToLeft.Yes;
            ClearResult();
            updating = false;
            if (profile != null && profile.FromArabic != fromArabic)
            {
                profile.FromArabic = fromArabic;
                Save();
            }
        }

        private void OnlineChanged(object sender, EventArgs e)
        {
            status.Text = online.Checked
                ? "MyMemory receives unknown phrases. Its Arabic may be Modern Standard Arabic. Armenian spelling may vary."
                : "Offline phrasebook is ready.";
            if (profile != null && profile.OfflineOnly == online.Checked)
            {
                profile.OfflineOnly = !online.Checked;
                Save();
            }
        }

        private void InputChanged(object sender, EventArgs e)
        {
            ClearResult();
        }

        private void ClearResult()
        {
            result = null;
            txbTargetLanguage.Clear();
            btnCopy.Enabled = btnFavorite.Enabled = false;
            btnFavorite.Text = "Save favorite";
        }

        private async void btnTranslate_Click(object sender, EventArgs e)
        {
            if (translating) return;
            ClearResult();
            string source = txbSourceLanguage.Text.Trim();
            if (source.Length == 0)
            {
                status.Text = "Enter a word, phrase, or sentence to translate.";
                txbSourceLanguage.Focus();
                return;
            }

            bool fromArabic = cmbSourceLanguage.SelectedIndex == 1;
            string target = Phrasebook.Lookup(source, fromArabic);
            bool usedOnline = false;
            if (target == null && online.Checked)
            {
                translating = true;
                pair.Enabled = online.Enabled = btnTranslate.Enabled = btnClear.Enabled =
                    btnBack.Enabled = btnHistory.Enabled = btnFavorites.Enabled = false;
                status.Text = "Requesting an online preview…";
                try
                {
                    target = await Phrasebook.TranslateOnline(source, fromArabic, CancellationToken.None);
                    usedOnline = true;
                }
                catch (InvalidOperationException ex) { status.Text = ex.Message; }
                catch (Exception ex) when (ex is HttpRequestException || ex is OperationCanceledException || ex is JsonException)
                { status.Text = "The online service is unavailable. You can still use offline entries."; }
                finally
                {
                    translating = false;
                    pair.Enabled = online.Enabled = btnTranslate.Enabled = btnClear.Enabled =
                        btnBack.Enabled = btnHistory.Enabled = btnFavorites.Enabled = true;
                }
                if (target == null) return;
            }

            if (target == null)
            {
                status.Text = "No offline entry matches this text. Try a common phrase or enable Online preview.";
                return;
            }

            var entry = new TranslationEntry { Source = source, Target = target, FromArabic = fromArabic,
                Online = usedOnline, When = DateTime.Now };
            profile.History.Insert(0, entry);
            Display(entry);
            Save();
        }

        private void Display(TranslationEntry entry)
        {
            result = entry;
            txbTargetLanguage.Text = entry.Target;
            btnCopy.Enabled = btnFavorite.Enabled = true;
            btnFavorite.Text = profile.Favorites.Any(favorite => Same(favorite, entry))
                ? "Remove favorite" : "Save favorite";
            status.Text = entry.Online
                ? "Online preview · Arabic may be Modern Standard Arabic. Armenian spelling may vary."
                : "Offline phrasebook · Lebanese Arabic and traditional Armenian.";
        }

        private void FavoriteClick(object sender, EventArgs e)
        {
            if (result == null) return;
            var saved = profile.Favorites.FirstOrDefault(favorite => Same(favorite, result));
            if (saved == null) profile.Favorites.Insert(0, result);
            else profile.Favorites.Remove(saved);
            Display(result);
            status.Text += saved == null ? " Favorite saved." : " Favorite removed.";
            Save();
        }

        private static bool Same(TranslationEntry a, TranslationEntry b)
        {
            return a.FromArabic == b.FromArabic && a.Source == b.Source && a.Target == b.Target && a.Online == b.Online;
        }

        private void CopyClick(object sender, EventArgs e)
        {
            if (result == null) return;
            try { Clipboard.SetText(result.Target); status.Text = "Translation copied."; }
            catch (System.Runtime.InteropServices.ExternalException) { status.Text = "Clipboard is busy. Try copying again."; }
        }

        private void ClearClick(object sender, EventArgs e)
        {
            txbSourceLanguage.Clear();
            ClearResult();
            status.Text = "Enter a word, phrase, or sentence to translate.";
            txbSourceLanguage.Focus();
        }

        private void btnHistory_Click(object sender, EventArgs e) => OpenLibrary(false);
        private void FavoritesClick(object sender, EventArgs e) => OpenLibrary(true);
        private void btnBack_Click(object sender, EventArgs e) => Close();

        private void OpenLibrary(bool favorites)
        {
            using (var form = new TranslationHistory_Form(store, profile, favorites))
            {
                if (FormNavigation.Open(this, form) != DialogResult.OK) return;
                var entry = form.SelectedEntry;
                SetLanguage(entry.FromArabic);
                txbSourceLanguage.Text = entry.Source;
                Display(entry);
            }
        }

        private void Save() => store.SaveWithFeedback(status);

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (translating) e.Cancel = true;
            base.OnFormClosing(e);
        }
    }
}
