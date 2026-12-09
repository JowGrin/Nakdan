using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nakdan
{
    public partial class DictionaryForm : Form
    {
        public DictionaryForm()
        {
            InitializeComponent();

            // טעינה בלי לדרוס נתונים שכבר נטענו
            DictionaryManager.EnsureLoaded();

            RefreshDictionary();
        }

        private void DictionaryForm_Load(object sender, EventArgs e)
        {

        }

        

        private void btnDeleteWord_Click(object sender, EventArgs e)
        {
            if (dgvDictionary.SelectedRows.Count == 0)
            {
                MessageBox.Show("בחר מילה למחיקה.");
                return;
            }

            string word = dgvDictionary.SelectedRows[0]
                .Cells["colWord"].Value?.ToString();

            if (string.IsNullOrEmpty(word))
                return;

            var result = MessageBox.Show(
                $"האם למחוק את המילה '{word}'?\n\n" +
                "כל אפשרויות הניקוד שלה יימחקו!",
                "מחיקת מילה",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );

            if (result != DialogResult.Yes)
                return;

            DictionaryManager.Words.Remove(word);

            DictionaryManager.Save();
            RefreshDictionary();
        }

        private void dgvDictionary_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void RefreshDictionary()
        {
            dgvDictionary.Rows.Clear();

            foreach (var item in DictionaryManager.Words)
            {
                foreach (string nikud in item.Value)
                {
                    dgvDictionary.Rows.Add(item.Key, nikud);
                }
            }

            lblCount.Text =
                $"מספר מילים: {DictionaryManager.Words.Count}";

            dgvDictionary.ClearSelection();
        }

        private void lblWord_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            if (dgvDictionary.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "בחר אפשרות ניקוד למחיקה.",
                    "הודעה",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                    );
                return;
            }

            var row = dgvDictionary.SelectedRows[0];

            string word = row.Cells["colWord"].Value?.ToString();
            string nikud = row.Cells["colNikud"].Value?.ToString();

            if (string.IsNullOrEmpty(word) ||
                string.IsNullOrEmpty(nikud))
                return;

            var result = MessageBox.Show(
                $"למחוק את אפשרות הניקוד:\n\n{nikud} ?",
                "אישור מחיקה",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );

            if (result != DialogResult.Yes)
                return;

            if (DictionaryManager.Words.TryGetValue(word, out var options))
            {
                options.Remove(nikud);

                // אם לא נשארו אפשרויות ניקוד, מוחקים את המילה
                if (options.Count == 0)
                    DictionaryManager.Words.Remove(word);

                DictionaryManager.Save();
                RefreshDictionary();
            }
        }

        private void btnDeleteVarient_Click(object sender, EventArgs e)
        {
            if (dgvDictionary.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "בחר אפשרות ניקוד למחיקה.",
                    "הודעה",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                    );
                return;
            }

            var row = dgvDictionary.SelectedRows[0];

            string word = row.Cells["colWord"].Value?.ToString();
            string nikud = row.Cells["colNikud"].Value?.ToString();

            if (string.IsNullOrEmpty(word) ||
                string.IsNullOrEmpty(nikud))
                return;

            var result = MessageBox.Show(
                $"למחוק את אפשרות הניקוד:\n\n{nikud} ?",
                "אישור מחיקה",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );

            if (result != DialogResult.Yes)
                return;

            if (DictionaryManager.Words.TryGetValue(word, out var options))
            {
                options.Remove(nikud);

                // אם לא נשארו אפשרויות ניקוד, מוחקים את המילה
                if (options.Count == 0)
                    DictionaryManager.Words.Remove(word);

                DictionaryManager.Save();
                RefreshDictionary();
            }
        }

        private void btnClearDictionary_Click(object sender, EventArgs e)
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
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign
                );

            if (result != DialogResult.Yes)
                return;

            DictionaryManager.Words.Clear();

            DictionaryManager.Save();
            RefreshDictionary();

            MessageBox.Show(
                "המילון נמחק.",
                "הפעולה הושלמה",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
                );
        }
    
    }
}
