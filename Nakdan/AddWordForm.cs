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
    public partial class AddWordForm : Form
    {
        public AddWordForm()
        {
            InitializeComponent();
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
            btnSheva.Click += (s, e) => AddNikud("\u05B0");
            btnHirik.Click += (s, e) => AddNikud("\u05B4");
            btnTzere.Click += (s, e) => AddNikud("\u05B5");
            btnSegol.Click += (s, e) => AddNikud("\u05B6");
            btnPatach.Click += (s, e) => AddNikud("\u05B7");
            btnKamatz.Click += (s, e) => AddNikud("\u05B8");
            btnCholam.Click += (s, e) => AddNikud("\u05B9");
            btnKubutz.Click += (s, e) => AddNikud("\u05BB");
            btnDagesh.Click += (s, e) => AddNikud("\u05BC");
        }

        public AddWordForm(string word) : this()
        {
            txtWord.Text = DictionaryManager.RemoveNikud(word).Trim();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void AddNikud(string nikud)
        {
            int position = txtNikud.SelectionStart;

            txtNikud.Text = txtNikud.Text.Insert(position, nikud);

            txtNikud.SelectionStart = position + nikud.Length;
            txtNikud.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string word = txtWord.Text.Trim();
            string nikud = txtNikud.Text.Trim();

            if (string.IsNullOrWhiteSpace(word) ||
                string.IsNullOrWhiteSpace(nikud))
            {
                MessageBox.Show("יש למלא את שני השדות.");
                return;
            }

            DictionaryManager.AddWord(word, nikud);

            MessageBox.Show("המילה נוספה למילון.");
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
