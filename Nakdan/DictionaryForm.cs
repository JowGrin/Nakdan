
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Nakdan
{
    public partial class DictionaryForm : Form
    {
        private enum SelectionType
        {
            None,
            Word,
            Nikud
        }

        private SelectionType activeSelection = SelectionType.None;

        private readonly StringComparer hebrewComparer =
            StringComparer.Create(
                new CultureInfo("he-IL"),
                false
            );

        public DictionaryForm()
        {
            InitializeComponent();

            DictionaryManager.EnsureLoaded();

            RefreshWordList();
        }

        // חיפוש מילים תוך כדי הקלדה
        private void txtSearch_TextChanged(object sender, EventArgs e) {
            RefreshWordList();
        }

        // הצגת המילים לפי החיפוש
        private void RefreshWordList()
        {
            string search = txtSearch.Text.Trim();

            lstWords.Items.Clear();
            lstNikudOptions.Items.Clear();

            activeSelection = SelectionType.None;

            var words = DictionaryManager.Words.Keys
                .Where(word =>
                    word.IndexOf(
                        search,
                        StringComparison.CurrentCultureIgnoreCase
                    ) >= 0
                )
                .OrderBy(word => word, hebrewComparer)
                .ToList();

            foreach (string word in words)
            {
                lstWords.Items.Add(word);
            }

            lblCount.Text =
                $"מספר מילים במילון: {DictionaryManager.Words.Count}";
        }

        // בחירת מילה
        private void lstWords_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (lstWords.SelectedItem == null)
                return;

            activeSelection = SelectionType.Word;

            string word = lstWords.SelectedItem.ToString();

            lstNikudOptions.Items.Clear();

            if (DictionaryManager.Words.TryGetValue(
                word, out var options))
            {
                foreach (string option in options)
                {
                    lstNikudOptions.Items.Add(option);
                }
            }
        }

        // בחירת אפשרות ניקוד
        private void lstNikudOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNikudOptions.SelectedItem == null)
                return;

            activeSelection = SelectionType.Nikud;
        }


        // כפתור מחיקה יחיד
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (activeSelection == SelectionType.None)
            {
                MessageBox.Show(
                    "בחר מילה או אפשרות ניקוד למחיקה.",
                    "מחיקה",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            // מחיקת מילה שלמה
            if (activeSelection == SelectionType.Word)
            {
                if (lstWords.SelectedItem == null)
                    return;

                string word = lstWords.SelectedItem.ToString();

                var result = MessageBox.Show(
                    $"האם למחוק את המילה '{word}'?\n\n" +
                    "כל אפשרויות הניקוד שלה יימחקו.",
                    "מחיקת מילה",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result != DialogResult.Yes)
                    return;

                DictionaryManager.Words.Remove(word);
                DictionaryManager.Save();

                RefreshWordList();
            }

            // מחיקת אפשרות ניקוד אחת
            else if (activeSelection == SelectionType.Nikud)
            {
                if (lstWords.SelectedItem == null ||
                    lstNikudOptions.SelectedItem == null)
                    return;

                string word = lstWords.SelectedItem.ToString();
                string nikud = lstNikudOptions.SelectedItem.ToString();

                var result = MessageBox.Show(
                    $"למחוק את אפשרות הניקוד:\n\n{nikud} ?",
                    "מחיקת אפשרות ניקוד",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result != DialogResult.Yes)
                    return;

                if (DictionaryManager.Words.TryGetValue(
                    word, out var options))
                {
                    options.Remove(nikud);

                    if (options.Count == 0)
                    {
                        DictionaryManager.Words.Remove(word);
                        RefreshWordList();
                    }
                    else
                    {
                        string selectedWord = word;

                        DictionaryManager.Save();

                        // רענון אפשרויות הניקוד בלבד
                        lstNikudOptions.Items.Clear();

                        foreach (string option in options)
                        {
                            lstNikudOptions.Items.Add(option);
                        }

                        activeSelection = SelectionType.Word;
                    }

                    DictionaryManager.Save();
                }
            }
        }

        // מחיקת כל המילון
        private void btnClearDictionary_Click(
            object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "אזהרה!\n\n" +
                "אתה עומד למחוק את כל מילון הניקוד.\n" +
                "כל המילים וכל אפשרויות הניקוד יימחקו לצמיתות!\n\n" +
                "הפעולה אינה ניתנת לביטול.\n\n" +
                "האם אתה בטוח שברצונך להמשיך?",
                "מחיקת כל המילון",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Stop,
                MessageBoxDefaultButton.Button2,
                MessageBoxOptions.RtlReading |
                MessageBoxOptions.RightAlign
            );

            if (result != DialogResult.Yes)
                return;

            DictionaryManager.Words.Clear();
            DictionaryManager.Save();

            RefreshWordList();

            MessageBox.Show(
                "המילון נמחק.",
                "הפעולה הושלמה",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // אירועים ישנים – נשארים כדי למנוע שגיאות
        // אם הם עדיין מחוברים ב-Designer
        private void DictionaryForm_Load(object sender, EventArgs e) { }
        private void dgvDictionary_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblWord_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void btnDeleteWord_Click(object sender, EventArgs e) { }
        private void btnDeleteVarient_Click(object sender, EventArgs e) { }
        
        
    }
}
