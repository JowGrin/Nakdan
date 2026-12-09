
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Nakdan
{
    public class NikudChoiceForm : Form
    {
        public string SelectedNikud { get; private set; }

        public NikudChoiceForm(
            string word,
            List<string> options)
        {
            Text = "בחירת ניקוד";
            Width = 480;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            StartPosition = FormStartPosition.Manual;

            var wordApp = Globals.ThisAddIn.Application;

            Location = new Point(
                wordApp.Left + 20,
                wordApp.Top + 120
            );

            TopMost = true;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Arial", 14);

            var layout = new FlowLayoutPanel();
            layout.FlowDirection = FlowDirection.TopDown;
            layout.WrapContents = false;
            layout.AutoSize = true;
            layout.Padding = new Padding(15);
            layout.Dock = DockStyle.Fill;

            var title = new Label();
            title.Text = "בחר ניקוד עבור המילה: " + word;
            title.Font = new Font("Arial", 18, FontStyle.Bold);
            title.AutoSize = true;
            title.Margin = new Padding(5, 5, 5, 20);
            layout.Controls.Add(title);

            foreach (string option in options)
            {
                var button = new Button();
                button.Text = option;
                button.Width = 410;
                button.Height = 65;
                button.Font = new Font("Arial", 22);
                button.Margin = new Padding(5, 5, 5, 8);

                button.Click += (s, e) =>
                {
                    SelectedNikud = option;
                    DialogResult = DialogResult.OK;
                    Close();
                };

                layout.Controls.Add(button);
            }

            var skipButton = new Button();
            skipButton.Text = "דלג על מילה זו";
            skipButton.Width = 410;
            skipButton.Height = 45;
            skipButton.Font = new Font("Arial", 13);
            skipButton.Margin = new Padding(5, 15, 5, 5);
            skipButton.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            layout.Controls.Add(skipButton);

            Controls.Add(layout);
        }
    }
}
