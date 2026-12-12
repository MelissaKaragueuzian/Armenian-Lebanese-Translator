using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ArmenianLebaneseTranslator.Forms
{
    public partial class TranslationHistory_Form : Form
    {
        private ProfileStore store;
        private List<TranslationEntry> records;
        internal TranslationEntry SelectedEntry { get; private set; }

        public TranslationHistory_Form() { InitializeComponent(); }
        internal TranslationHistory_Form(ProfileStore store, Profile profile, bool favorites) : this()
        {
            this.store = store;
            records = favorites ? profile.Favorites : profile.History;
            if (favorites) heading.Text = "Favorite translations";
            RefreshList();
        }

        private void SearchChanged(object sender, EventArgs e)
        {
            if (records != null) RefreshList();
        }

        private void RefreshList()
        {
            string query = search.Text.Trim();
            entries.BeginUpdate();
            entries.Items.Clear();
            foreach (var item in records)
            {
                if (item.Source.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) < 0 &&
                    item.Target.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) < 0) continue;
                string target = (item.Online ? "[Online preview] " : "") + item.Target;
                entries.Items.Add(new ListViewItem(new[] { OneLine(item.Source), OneLine(target),
                    item.When.ToString("yyyy-MM-dd HH:mm") }) { Tag = item });
            }

            entries.EndUpdate();
            status.Text = entries.Items.Count == 0 ? "No matching translations." : entries.Items.Count + " translation(s)";
            SelectionChanged(this, EventArgs.Empty);
        }

        private static string OneLine(string text) => text.Replace((char)13, ' ').Replace((char)10, ' ');

        private TranslationEntry Current => entries.SelectedItems.Count == 0 ? null
            : (TranslationEntry)entries.SelectedItems[0].Tag;

        private void SelectionChanged(object sender, EventArgs e)
        {
            open.Enabled = copy.Enabled = delete.Enabled = Current != null;
        }

        private void OpenClick(object sender, EventArgs e)
        {
            SelectedEntry = Current;
            if (SelectedEntry != null) DialogResult = DialogResult.OK;
        }

        private void CopyClick(object sender, EventArgs e)
        {
            var entry = Current;
            if (entry == null) return;
            try { Clipboard.SetText(entry.Target); status.Text = "Translation copied."; }
            catch (System.Runtime.InteropServices.ExternalException) { status.Text = "Clipboard is busy. Try again."; }
        }

        private void DeleteClick(object sender, EventArgs e)
        {
            var entry = Current;
            if (entry == null) return;
            records.Remove(entry);
            RefreshList();
            store.SaveWithFeedback(status);
        }

        private void BackClick(object sender, EventArgs e) => Close();
    }
}
