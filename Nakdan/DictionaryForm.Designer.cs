namespace Nakdan
{
    partial class DictionaryForm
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
            this.btnDeleteWord = new System.Windows.Forms.Button();
            this.dgvDictionary = new System.Windows.Forms.DataGridView();
            this.colWord = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNikud = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnDeleteVarient = new System.Windows.Forms.Button();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnClearDictionary = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDictionary)).BeginInit();
            this.SuspendLayout();
            // 
            // lblWord
            // 
            this.lblWord.AutoSize = true;
            this.lblWord.Location = new System.Drawing.Point(25, 40);
            this.lblWord.Name = "lblWord";
            this.lblWord.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblWord.Size = new System.Drawing.Size(38, 16);
            this.lblWord.TabIndex = 2;
            this.lblWord.Text = "מילון";
            this.lblWord.Click += new System.EventHandler(this.lblWord_Click);
            // 
            // btnDeleteWord
            // 
            this.btnDeleteWord.Location = new System.Drawing.Point(12, 347);
            this.btnDeleteWord.Name = "btnDeleteWord";
            this.btnDeleteWord.Size = new System.Drawing.Size(154, 39);
            this.btnDeleteWord.TabIndex = 5;
            this.btnDeleteWord.Text = "מחק מילה שלמה";
            this.btnDeleteWord.UseVisualStyleBackColor = true;
            this.btnDeleteWord.Click += new System.EventHandler(this.btnDeleteWord_Click);
            // 
            // dgvDictionary
            // 
            this.dgvDictionary.AllowUserToAddRows = false;
            this.dgvDictionary.AllowUserToDeleteRows = false;
            this.dgvDictionary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDictionary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDictionary.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colWord,
            this.colNikud});
            this.dgvDictionary.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvDictionary.Location = new System.Drawing.Point(0, 0);
            this.dgvDictionary.MultiSelect = false;
            this.dgvDictionary.Name = "dgvDictionary";
            this.dgvDictionary.ReadOnly = true;
            this.dgvDictionary.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvDictionary.RowHeadersWidth = 51;
            this.dgvDictionary.RowTemplate.Height = 24;
            this.dgvDictionary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDictionary.Size = new System.Drawing.Size(492, 318);
            this.dgvDictionary.TabIndex = 7;
            this.dgvDictionary.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDictionary_CellContentClick);
            // 
            // colWord
            // 
            this.colWord.FillWeight = 93.04813F;
            this.colWord.HeaderText = "מילה";
            this.colWord.MinimumWidth = 6;
            this.colWord.Name = "colWord";
            this.colWord.ReadOnly = true;
            this.colWord.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colNikud
            // 
            this.colNikud.FillWeight = 106.9519F;
            this.colNikud.HeaderText = "ניקוד";
            this.colNikud.MinimumWidth = 6;
            this.colNikud.Name = "colNikud";
            this.colNikud.ReadOnly = true;
            this.colNikud.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // btnDeleteVarient
            // 
            this.btnDeleteVarient.Location = new System.Drawing.Point(180, 347);
            this.btnDeleteVarient.Name = "btnDeleteVarient";
            this.btnDeleteVarient.Size = new System.Drawing.Size(164, 39);
            this.btnDeleteVarient.TabIndex = 8;
            this.btnDeleteVarient.Text = "מחק ניקוד";
            this.btnDeleteVarient.UseVisualStyleBackColor = true;
            this.btnDeleteVarient.Click += new System.EventHandler(this.btnDeleteVarient_Click);
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(-3, 321);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(157, 16);
            this.lblCount.TabIndex = 9;
            this.lblCount.Text = "בחר שורה כדי למחוק ניקוד";
            this.lblCount.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnClearDictionary
            // 
            this.btnClearDictionary.Location = new System.Drawing.Point(406, 347);
            this.btnClearDictionary.Name = "btnClearDictionary";
            this.btnClearDictionary.Size = new System.Drawing.Size(74, 39);
            this.btnClearDictionary.TabIndex = 10;
            this.btnClearDictionary.Text = "מחק מילון";
            this.btnClearDictionary.UseVisualStyleBackColor = true;
            this.btnClearDictionary.Click += new System.EventHandler(this.btnClearDictionary_Click);
            // 
            // DictionaryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(492, 398);
            this.Controls.Add(this.btnClearDictionary);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.btnDeleteVarient);
            this.Controls.Add(this.dgvDictionary);
            this.Controls.Add(this.btnDeleteWord);
            this.Controls.Add(this.lblWord);
            this.Name = "DictionaryForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "מילון ניקוד";
            this.Load += new System.EventHandler(this.DictionaryForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDictionary)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblWord;
        private System.Windows.Forms.Button btnDeleteWord;
        private System.Windows.Forms.DataGridView dgvDictionary;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWord;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNikud;
        private System.Windows.Forms.Button btnDeleteVarient;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnClearDictionary;
    }
}