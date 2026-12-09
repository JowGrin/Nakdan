namespace Nakdan
{
    partial class AddWordForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblWord = new System.Windows.Forms.Label();
            this.txtWord = new System.Windows.Forms.TextBox();
            this.lblNikud = new System.Windows.Forms.Label();
            this.txtNikud = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSheva = new System.Windows.Forms.Button();
            this.btnHirik = new System.Windows.Forms.Button();
            this.btnTzere = new System.Windows.Forms.Button();
            this.btnSegol = new System.Windows.Forms.Button();
            this.btnPatach = new System.Windows.Forms.Button();
            this.btnKamatz = new System.Windows.Forms.Button();
            this.btnCholam = new System.Windows.Forms.Button();
            this.btnKubutz = new System.Windows.Forms.Button();
            this.btnDagesh = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblWord
            // 
            this.lblWord.AutoSize = true;
            this.lblWord.Location = new System.Drawing.Point(664, 52);
            this.lblWord.Name = "lblWord";
            this.lblWord.Size = new System.Drawing.Size(36, 16);
            this.lblWord.TabIndex = 0;
            this.lblWord.Text = "מילה";
            this.lblWord.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtWord
            // 
            this.txtWord.Location = new System.Drawing.Point(600, 84);
            this.txtWord.Name = "txtWord";
            this.txtWord.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtWord.Size = new System.Drawing.Size(100, 22);
            this.txtWord.TabIndex = 1;
            this.txtWord.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lblNikud
            // 
            this.lblNikud.AutoSize = true;
            this.lblNikud.Location = new System.Drawing.Point(623, 126);
            this.lblNikud.Name = "lblNikud";
            this.lblNikud.Size = new System.Drawing.Size(77, 16);
            this.lblNikud.TabIndex = 2;
            this.lblNikud.Text = "ניקוד המילה";
            // 
            // txtNikud
            // 
            this.txtNikud.Location = new System.Drawing.Point(600, 157);
            this.txtNikud.Name = "txtNikud";
            this.txtNikud.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNikud.Size = new System.Drawing.Size(100, 22);
            this.txtNikud.TabIndex = 3;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(578, 311);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "הוסף למילון";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(407, 311);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "ביטול";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnSheva
            // 
            this.btnSheva.Location = new System.Drawing.Point(626, 199);
            this.btnSheva.Name = "btnSheva";
            this.btnSheva.Size = new System.Drawing.Size(75, 23);
            this.btnSheva.TabIndex = 6;
            this.btnSheva.Text = "שווה";
            this.btnSheva.UseVisualStyleBackColor = true;
            this.btnSheva.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnHirik
            // 
            this.btnHirik.Location = new System.Drawing.Point(530, 199);
            this.btnHirik.Name = "btnHirik";
            this.btnHirik.Size = new System.Drawing.Size(75, 23);
            this.btnHirik.TabIndex = 7;
            this.btnHirik.Text = "חיריק";
            this.btnHirik.UseVisualStyleBackColor = true;
            // 
            // btnTzere
            // 
            this.btnTzere.Location = new System.Drawing.Point(439, 199);
            this.btnTzere.Name = "btnTzere";
            this.btnTzere.Size = new System.Drawing.Size(75, 23);
            this.btnTzere.TabIndex = 8;
            this.btnTzere.Text = "צירה";
            this.btnTzere.UseVisualStyleBackColor = true;
            this.btnTzere.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnSegol
            // 
            this.btnSegol.Location = new System.Drawing.Point(358, 199);
            this.btnSegol.Name = "btnSegol";
            this.btnSegol.Size = new System.Drawing.Size(75, 23);
            this.btnSegol.TabIndex = 9;
            this.btnSegol.Text = "סגול";
            this.btnSegol.UseVisualStyleBackColor = true;
            // 
            // btnPatach
            // 
            this.btnPatach.Location = new System.Drawing.Point(625, 228);
            this.btnPatach.Name = "btnPatach";
            this.btnPatach.Size = new System.Drawing.Size(75, 23);
            this.btnPatach.TabIndex = 10;
            this.btnPatach.Text = "פתח";
            this.btnPatach.UseVisualStyleBackColor = true;
            // 
            // btnKamatz
            // 
            this.btnKamatz.Location = new System.Drawing.Point(530, 228);
            this.btnKamatz.Name = "btnKamatz";
            this.btnKamatz.Size = new System.Drawing.Size(75, 23);
            this.btnKamatz.TabIndex = 11;
            this.btnKamatz.Text = "קמץ";
            this.btnKamatz.UseVisualStyleBackColor = true;
            // 
            // btnCholam
            // 
            this.btnCholam.Location = new System.Drawing.Point(439, 228);
            this.btnCholam.Name = "btnCholam";
            this.btnCholam.Size = new System.Drawing.Size(75, 23);
            this.btnCholam.TabIndex = 12;
            this.btnCholam.Text = "חולם";
            this.btnCholam.UseVisualStyleBackColor = true;
            this.btnCholam.Click += new System.EventHandler(this.button7_Click);
            // 
            // btnKubutz
            // 
            this.btnKubutz.Location = new System.Drawing.Point(358, 228);
            this.btnKubutz.Name = "btnKubutz";
            this.btnKubutz.Size = new System.Drawing.Size(75, 23);
            this.btnKubutz.TabIndex = 13;
            this.btnKubutz.Text = "קובוץ";
            this.btnKubutz.UseVisualStyleBackColor = true;
            // 
            // btnDagesh
            // 
            this.btnDagesh.Location = new System.Drawing.Point(626, 257);
            this.btnDagesh.Name = "btnDagesh";
            this.btnDagesh.Size = new System.Drawing.Size(75, 23);
            this.btnDagesh.TabIndex = 14;
            this.btnDagesh.Text = "דגש";
            this.btnDagesh.UseVisualStyleBackColor = true;
            this.btnDagesh.Click += new System.EventHandler(this.button9_Click);
            // 
            // AddWordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnDagesh);
            this.Controls.Add(this.btnKubutz);
            this.Controls.Add(this.btnCholam);
            this.Controls.Add(this.btnKamatz);
            this.Controls.Add(this.btnPatach);
            this.Controls.Add(this.btnSegol);
            this.Controls.Add(this.btnTzere);
            this.Controls.Add(this.btnHirik);
            this.Controls.Add(this.btnSheva);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtNikud);
            this.Controls.Add(this.lblNikud);
            this.Controls.Add(this.txtWord);
            this.Controls.Add(this.lblWord);
            this.Name = "AddWordForm";
            this.RightToLeftLayout = true;
            this.Text = "AddWordForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWord;
        private System.Windows.Forms.TextBox txtWord;
        private System.Windows.Forms.Label lblNikud;
        private System.Windows.Forms.TextBox txtNikud;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSheva;
        private System.Windows.Forms.Button btnHirik;
        private System.Windows.Forms.Button btnTzere;
        private System.Windows.Forms.Button btnSegol;
        private System.Windows.Forms.Button btnPatach;
        private System.Windows.Forms.Button btnKamatz;
        private System.Windows.Forms.Button btnCholam;
        private System.Windows.Forms.Button btnKubutz;
        private System.Windows.Forms.Button btnDagesh;
    }
}