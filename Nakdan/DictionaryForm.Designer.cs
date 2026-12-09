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
            this.lblCount = new System.Windows.Forms.Label();
            this.btnClearDictionary = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lstWords = new System.Windows.Forms.ListBox();
            this.lstNikudOptions = new System.Windows.Forms.ListBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.SuspendLayout();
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
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtSearch.Location = new System.Drawing.Point(12, 21);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(468, 38);
            this.txtSearch.TabIndex = 11;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lstWords
            // 
            this.lstWords.FormattingEnabled = true;
            this.lstWords.ItemHeight = 16;
            this.lstWords.Location = new System.Drawing.Point(12, 82);
            this.lstWords.Name = "lstWords";
            this.lstWords.Size = new System.Drawing.Size(468, 116);
            this.lstWords.TabIndex = 12;
            this.lstWords.SelectedIndexChanged += new System.EventHandler(this.lstWords_SelectedIndexChanged);
            // 
            // lstNikudOptions
            // 
            this.lstNikudOptions.FormattingEnabled = true;
            this.lstNikudOptions.ItemHeight = 16;
            this.lstNikudOptions.Location = new System.Drawing.Point(12, 220);
            this.lstNikudOptions.Name = "lstNikudOptions";
            this.lstNikudOptions.Size = new System.Drawing.Size(468, 84);
            this.lstNikudOptions.TabIndex = 13;
            this.lstNikudOptions.SelectedIndexChanged += new System.EventHandler(this.lstNikudOptions_SelectedIndexChanged);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(21, 347);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 39);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.Text = "מחק";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // DictionaryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(492, 398);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lstNikudOptions);
            this.Controls.Add(this.lstWords);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnClearDictionary);
            this.Controls.Add(this.lblCount);
            this.Name = "DictionaryForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "מילון ניקוד";
            this.Load += new System.EventHandler(this.DictionaryForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnClearDictionary;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ListBox lstWords;
        private System.Windows.Forms.ListBox lstNikudOptions;
        private System.Windows.Forms.Button btnDelete;
    }
}