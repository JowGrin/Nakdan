using Microsoft.Office.Tools.Ribbon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Nakdan
{
    public partial class NikudRibbon
    {
        private void Ribbon1_Load(object sender, RibbonUIEventArgs e)
        {

        }

        private void btnShva_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;

            selection.TypeText("\u05B0");
            selection.MoveRight(
                Microsoft.Office.Interop.Word.WdUnits.wdCharacter,
                1
            );
        }

        private void btnHatafSegol_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;

            selection.TypeText("\u05B1");
            selection.MoveRight(
                Microsoft.Office.Interop.Word.WdUnits.wdCharacter,
                1
            );
        }

        private void btnHatafPatach_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;

            selection.TypeText("\u05B2");
            selection.MoveRight(
                Microsoft.Office.Interop.Word.WdUnits.wdCharacter,
                1
            );
        }

        private void btnHatafKamatz_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;

            selection.TypeText("\u05B3");
            selection.MoveRight(
                Microsoft.Office.Interop.Word.WdUnits.wdCharacter,
                1
            );
        }

        private void btnChirik_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;

            selection.TypeText("\u05B4");
            selection.MoveRight(
                Microsoft.Office.Interop.Word.WdUnits.wdCharacter,
                1
            );
        }

        private void btnTzire_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;

            selection.TypeText("\u05B5");
            selection.MoveRight(
                Microsoft.Office.Interop.Word.WdUnits.wdCharacter,
                1
            );
        }

        private void btnSegol_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;

            selection.TypeText("\u05B6");
            selection.MoveRight(
                Microsoft.Office.Interop.Word.WdUnits.wdCharacter,
                1
            );
        }

        private void btnPatach_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;

            selection.TypeText("\u05B7");
            selection.MoveRight(
                Microsoft.Office.Interop.Word.WdUnits.wdCharacter,
                1
            );
        }

        private void btnKamatz_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;

            selection.TypeText("\u05B8");
            selection.MoveRight(
                Microsoft.Office.Interop.Word.WdUnits.wdCharacter,
                1
            );
        }

        private void btnCholam_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;

            selection.TypeText("\u05B9");
            selection.MoveRight(
                Microsoft.Office.Interop.Word.WdUnits.wdCharacter,
                1
            );
        }

        private void btnCholamHaser_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;

            selection.TypeText("\u05BA");
            selection.MoveRight(
                Microsoft.Office.Interop.Word.WdUnits.wdCharacter,
                1
            );
        }

        private void btnKubutz_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;

            selection.TypeText("\u05BB");
            selection.MoveRight(
                Microsoft.Office.Interop.Word.WdUnits.wdCharacter,
                1
            );
        }

        private void btnDagesh_Click(object sender, RibbonControlEventArgs e)
        {
            Globals.ThisAddIn.Application.Selection.TypeText("\u05BC");
        }

        private void btnDictionary_Click(
            object sender,
            Microsoft.Office.Tools.Ribbon.RibbonControlEventArgs e)
        {
            using (var form = new DictionaryForm())
            {
                form.ShowDialog();
            }
        }


        private void btnAutoNikud_Click(
            object sender,
            Microsoft.Office.Tools.Ribbon.RibbonControlEventArgs e)
        {
            DictionaryManager.EnsureLoaded();

            var wordApp = Globals.ThisAddIn.Application;
            var selection = wordApp.Selection;

            if (selection == null || string.IsNullOrWhiteSpace(selection.Text))
            {
                System.Windows.Forms.MessageBox.Show("סמן תחילה טקסט לניקוד.");
                return;
            }

            string text = selection.Text;
            int startPosition = selection.Range.Start;
            int offset = 0;

            var document = selection.Document;

            var regex = new System.Text.RegularExpressions.Regex(
                @"[\u05D0-\u05EA\u05B0-\u05BB\u05BC-\u05BD\u05BF\u05C1-\u05C2\u05C4-\u05C5\u05C7]+"
            );

            var matches = regex.Matches(text);

            foreach (System.Text.RegularExpressions.Match match in matches)
            {
                string word = match.Value;
                string cleanWord = DictionaryManager.RemoveNikud(word);

                if (!DictionaryManager.Words.TryGetValue(
                    cleanWord, out var options))
                {
                    continue;
                }

                if (options == null || options.Count == 0)
                    continue;

                int wordStart = startPosition + match.Index + offset;
                int wordEnd = wordStart + word.Length;

                var wordRange = document.Range(wordStart, wordEnd);

                string chosenNikud = null;

                if (options.Count == 1)
                {
                    chosenNikud = options[0];
                }
                else
                {
                    // סימון המילה הנוכחית במסמך
                    wordRange.Select();

                    // רענון התצוגה לפני פתיחת החלון
                    wordApp.ScreenRefresh();
                    System.Windows.Forms.Application.DoEvents();

                    using (var form = new NikudChoiceForm(word, options))
                    {
                        if (form.ShowDialog() ==
                            System.Windows.Forms.DialogResult.OK)
                        {
                            chosenNikud = form.SelectedNikud;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(chosenNikud))
                {
                    wordRange.Text = chosenNikud;

                    offset += chosenNikud.Length - word.Length;

                    // הצגת השינוי מיד במסמך
                    wordApp.ScreenRefresh();
                    System.Windows.Forms.Application.DoEvents();
                }
            }

            // החזרת התצוגה למסמך לאחר סיום התהליך
            wordApp.ScreenRefresh();
        }



        private void btnAddToDictionary_Click(
    object sender,
    RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;

            string selectedText = selection.Text;

            if (string.IsNullOrWhiteSpace(selectedText))
            {
                MessageBox.Show("יש לסמן טקסט תחילה.");
                return;
            }

            // חילוץ מילים בעברית, כולל סימני ניקוד
            var matches = System.Text.RegularExpressions.Regex.Matches(
                selectedText,
                @"[\u05D0-\u05EA\u05B0-\u05BB\u05BC-\u05BD\u05BF\u05C1-\u05C2\u05C4-\u05C5\u05C7]+"
            );

            int added = 0;
            int skipped = 0;

            foreach (System.Text.RegularExpressions.Match match in matches)
            {
                string vocalizedWord = match.Value;

                // דילוג על מילים שאין בהן סימני ניקוד
                if (!System.Text.RegularExpressions.Regex.IsMatch(
                    vocalizedWord,
                    @"[\u05B0-\u05BB\u05BC-\u05BD\u05BF\u05C1-\u05C2\u05C4-\u05C5\u05C7]"
                ))
                {
                    skipped++;
                    continue;
                }

                // חילוץ המילה ללא ניקוד
                string cleanWord =
                    DictionaryManager.RemoveNikud(vocalizedWord);

                if (string.IsNullOrWhiteSpace(cleanWord))
                    continue;

                int before = DictionaryManager.Words.ContainsKey(cleanWord)
                    ? DictionaryManager.Words[cleanWord].Count
                    : 0;

                DictionaryManager.AddWord(cleanWord, vocalizedWord);

                int after = DictionaryManager.Words[cleanWord].Count;

                if (after > before)
                    added++;
                else
                    skipped++;
            }

            MessageBox.Show(
                $"נוספו {added} אפשרויות ניקוד.\n" +
                $"דילוג על {skipped} אפשרויות שכבר קיימות."
            );
        }

        private void btnMunachT(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u05A3");
        }

        private void btnKadma_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u05A8");
        }

        private void btnAzla_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u059C");
        }

        private void btnPashta_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u0599");
        }

        private void btnZarka_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u0598");
        }

        private void btnSegolT_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u0592");
        }

        private void btnReviei_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u0597");
        }

        private void btnMahapach_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u05A4");
        }

        private void btnZakefKatan_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u0594");
        }

        private void btnZakefGadol_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u0595");
        }

        private void btnMercha_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u05A5");
        }

        private void btnTipcha_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u0596");
        }

        private void btnEtnachta_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u0591");
        }

        private void btnPazer_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u05A1");
        }

        private void btnTlishaKtana_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u05A9");
        }

        private void btnTlishaGdola_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u05A0");
        }

        private void btnGershayim_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u059E");
        }

        private void btnDarga_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u05A7");
        }

        private void btnTevir_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u059B");
        }
        private void btnYetiv_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u059A");
        }

        private void btnShalshelet_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u0593");
        }

        private void btnKarneyPara_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u059F");
        }

        private void btnMerchaKfula_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u05A6");
        }

        private void btnYerachBrnYomo_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u05AA");
        }

        private void btnMeteg_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;
            selection.TypeText("\u05BD");
        }

        private void btnCleanNikud_Click(object sender, RibbonControlEventArgs e)
        {
            var selection = Globals.ThisAddIn.Application.Selection;

            if (selection == null || string.IsNullOrEmpty(selection.Text))
            {
                System.Windows.Forms.MessageBox.Show("סמן תחילה טקסט לניקוי.");
                return;
            }

            string text = selection.Text;

            // הסרת ניקוד וטעמי מקרא
            text = System.Text.RegularExpressions.Regex.Replace(
                text,
                @"[\u0591-\u05C7]",
                ""
            );

            selection.Text = text;
        }

        private void button1_Click(object sender, RibbonControlEventArgs e)
        {

        }

        private void btnNext_Click_1(object sender, RibbonControlEventArgs e)
        {
            FindUnpointedWord(true);
        }

        private void btnPrev_Click(object sender, RibbonControlEventArgs e)
        {
            FindUnpointedWord(false);
        }

        private void FindUnpointedWord(bool forward)
        {
            var app = Globals.ThisAddIn.Application;
            var document = app.ActiveDocument;
            var selection = app.Selection;

            string text = document.Content.Text;

            // זיהוי מילים בעברית, כולל מילים שכבר יש בהן ניקוד
            var regex = new System.Text.RegularExpressions.Regex(
                @"[\u05D0-\u05EA\u0591-\u05AF\u05B0-\u05BD\u05BF\u05C1-\u05C2\u05C4-\u05C5\u05C7]+"
            );

            var matches = regex.Matches(text);

            int position = forward
                ? selection.End
                : selection.Start;

            if (forward)
            {
                foreach (System.Text.RegularExpressions.Match match in matches)
                {
                    if (match.Index < position)
                        continue;

                    string cleanWord = DictionaryManager.RemoveNikud(match.Value);

                    if (cleanWord == match.Value)
                    {
                        var range = document.Range(
                            match.Index,
                            match.Index + match.Length
                        );

                        range.Select();
                        return;
                    }
                }
            }
            else
            {
                for (int i = matches.Count - 1; i >= 0; i--)
                {
                    var match = matches[i];

                    if (match.Index + match.Length > position)
                        continue;

                    string cleanWord = DictionaryManager.RemoveNikud(match.Value);

                    if (cleanWord == match.Value)
                    {
                        var range = document.Range(
                            match.Index,
                            match.Index + match.Length
                        );

                        range.Select();
                        return;
                    }
                }
            }

            System.Windows.Forms.MessageBox.Show(
                "לא נמצאו מילים נוספות ללא ניקוד."
            );
        }
    }

}
