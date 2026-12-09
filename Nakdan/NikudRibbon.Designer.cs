namespace Nakdan
{
    partial class NikudRibbon : Microsoft.Office.Tools.Ribbon.RibbonBase
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        public NikudRibbon()
            : base(Globals.Factory.GetRibbonFactory())
        {
            InitializeComponent();
        }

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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NikudRibbon));
            this.tabNikud = this.Factory.CreateRibbonTab();
            this.groupNikud = this.Factory.CreateRibbonGroup();
            this.btnDagesh = this.Factory.CreateRibbonButton();
            this.btnShva = this.Factory.CreateRibbonButton();
            this.btnKamatz = this.Factory.CreateRibbonButton();
            this.btnPatach = this.Factory.CreateRibbonButton();
            this.btnTzire = this.Factory.CreateRibbonButton();
            this.btnSegol = this.Factory.CreateRibbonButton();
            this.btnChirik = this.Factory.CreateRibbonButton();
            this.btnCholam = this.Factory.CreateRibbonButton();
            this.btnKubutz = this.Factory.CreateRibbonButton();
            this.btnHatafKamatz = this.Factory.CreateRibbonButton();
            this.btnHatafPatach = this.Factory.CreateRibbonButton();
            this.btnHatafSegol = this.Factory.CreateRibbonButton();
            this.btnCholamHaser = this.Factory.CreateRibbonButton();
            this.groupTaamim = this.Factory.CreateRibbonGroup();
            this.groupActions = this.Factory.CreateRibbonGroup();
            this.btnDictionary = this.Factory.CreateRibbonButton();
            this.btnAutoNokud = this.Factory.CreateRibbonButton();
            this.btnAddToDictionary = this.Factory.CreateRibbonButton();
            this.tabNikud.SuspendLayout();
            this.groupNikud.SuspendLayout();
            this.groupActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabNikud
            // 
            this.tabNikud.Groups.Add(this.groupNikud);
            this.tabNikud.Groups.Add(this.groupTaamim);
            this.tabNikud.Groups.Add(this.groupActions);
            this.tabNikud.Label = "ניקוד";
            this.tabNikud.Name = "tabNikud";
            // 
            // groupNikud
            // 
            this.groupNikud.Items.Add(this.btnDagesh);
            this.groupNikud.Items.Add(this.btnShva);
            this.groupNikud.Items.Add(this.btnKamatz);
            this.groupNikud.Items.Add(this.btnPatach);
            this.groupNikud.Items.Add(this.btnTzire);
            this.groupNikud.Items.Add(this.btnSegol);
            this.groupNikud.Items.Add(this.btnChirik);
            this.groupNikud.Items.Add(this.btnCholam);
            this.groupNikud.Items.Add(this.btnKubutz);
            this.groupNikud.Items.Add(this.btnHatafKamatz);
            this.groupNikud.Items.Add(this.btnHatafPatach);
            this.groupNikud.Items.Add(this.btnHatafSegol);
            this.groupNikud.Items.Add(this.btnCholamHaser);
            this.groupNikud.Label = "ניקוד";
            this.groupNikud.Name = "groupNikud";
            // 
            // btnDagesh
            // 
            this.btnDagesh.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnDagesh.Image = ((System.Drawing.Image)(resources.GetObject("btnDagesh.Image")));
            this.btnDagesh.Label = "דגש";
            this.btnDagesh.Name = "btnDagesh";
            this.btnDagesh.ShowImage = true;
            this.btnDagesh.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnDagesh_Click);
            // 
            // btnShva
            // 
            this.btnShva.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnShva.Image = ((System.Drawing.Image)(resources.GetObject("btnShva.Image")));
            this.btnShva.Label = "שווה";
            this.btnShva.Name = "btnShva";
            this.btnShva.ShowImage = true;
            this.btnShva.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnShva_Click);
            // 
            // btnKamatz
            // 
            this.btnKamatz.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnKamatz.Image = ((System.Drawing.Image)(resources.GetObject("btnKamatz.Image")));
            this.btnKamatz.Label = "קמץ";
            this.btnKamatz.Name = "btnKamatz";
            this.btnKamatz.ShowImage = true;
            this.btnKamatz.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnKamatz_Click);
            // 
            // btnPatach
            // 
            this.btnPatach.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnPatach.Image = ((System.Drawing.Image)(resources.GetObject("btnPatach.Image")));
            this.btnPatach.Label = "פתח";
            this.btnPatach.Name = "btnPatach";
            this.btnPatach.ShowImage = true;
            this.btnPatach.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnPatach_Click);
            // 
            // btnTzire
            // 
            this.btnTzire.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnTzire.Image = ((System.Drawing.Image)(resources.GetObject("btnTzire.Image")));
            this.btnTzire.Label = "צירה";
            this.btnTzire.Name = "btnTzire";
            this.btnTzire.ShowImage = true;
            this.btnTzire.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnTzire_Click);
            // 
            // btnSegol
            // 
            this.btnSegol.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnSegol.Image = ((System.Drawing.Image)(resources.GetObject("btnSegol.Image")));
            this.btnSegol.Label = "סגול";
            this.btnSegol.Name = "btnSegol";
            this.btnSegol.ShowImage = true;
            this.btnSegol.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnSegol_Click);
            // 
            // btnChirik
            // 
            this.btnChirik.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnChirik.Image = ((System.Drawing.Image)(resources.GetObject("btnChirik.Image")));
            this.btnChirik.Label = "חיריק";
            this.btnChirik.Name = "btnChirik";
            this.btnChirik.ShowImage = true;
            this.btnChirik.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnChirik_Click);
            // 
            // btnCholam
            // 
            this.btnCholam.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnCholam.Image = ((System.Drawing.Image)(resources.GetObject("btnCholam.Image")));
            this.btnCholam.Label = "חולם";
            this.btnCholam.Name = "btnCholam";
            this.btnCholam.ShowImage = true;
            this.btnCholam.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnCholam_Click);
            // 
            // btnKubutz
            // 
            this.btnKubutz.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnKubutz.Image = ((System.Drawing.Image)(resources.GetObject("btnKubutz.Image")));
            this.btnKubutz.Label = "קובוץ";
            this.btnKubutz.Name = "btnKubutz";
            this.btnKubutz.ShowImage = true;
            this.btnKubutz.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnKubutz_Click);
            // 
            // btnHatafKamatz
            // 
            this.btnHatafKamatz.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnHatafKamatz.Image = ((System.Drawing.Image)(resources.GetObject("btnHatafKamatz.Image")));
            this.btnHatafKamatz.Label = "חטף קמץ";
            this.btnHatafKamatz.Name = "btnHatafKamatz";
            this.btnHatafKamatz.ShowImage = true;
            this.btnHatafKamatz.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnHatafKamatz_Click);
            // 
            // btnHatafPatach
            // 
            this.btnHatafPatach.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnHatafPatach.Image = ((System.Drawing.Image)(resources.GetObject("btnHatafPatach.Image")));
            this.btnHatafPatach.Label = "חטף פתח";
            this.btnHatafPatach.Name = "btnHatafPatach";
            this.btnHatafPatach.ShowImage = true;
            this.btnHatafPatach.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnHatafPatach_Click);
            // 
            // btnHatafSegol
            // 
            this.btnHatafSegol.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnHatafSegol.Image = ((System.Drawing.Image)(resources.GetObject("btnHatafSegol.Image")));
            this.btnHatafSegol.Label = "חטף סגול";
            this.btnHatafSegol.Name = "btnHatafSegol";
            this.btnHatafSegol.ShowImage = true;
            this.btnHatafSegol.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnHatafSegol_Click);
            // 
            // btnCholamHaser
            // 
            this.btnCholamHaser.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnCholamHaser.Image = ((System.Drawing.Image)(resources.GetObject("btnCholamHaser.Image")));
            this.btnCholamHaser.Label = "חולם חסר";
            this.btnCholamHaser.Name = "btnCholamHaser";
            this.btnCholamHaser.ShowImage = true;
            this.btnCholamHaser.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnCholamHaser_Click);
            // 
            // groupTaamim
            // 
            this.groupTaamim.Label = "טעמי המקרא";
            this.groupTaamim.Name = "groupTaamim";
            // 
            // groupActions
            // 
            this.groupActions.Items.Add(this.btnDictionary);
            this.groupActions.Items.Add(this.btnAutoNokud);
            this.groupActions.Items.Add(this.btnAddToDictionary);
            this.groupActions.Label = "פעולות";
            this.groupActions.Name = "groupActions";
            // 
            // btnDictionary
            // 
            this.btnDictionary.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnDictionary.Label = "מילון";
            this.btnDictionary.Name = "btnDictionary";
            this.btnDictionary.ShowImage = true;
            this.btnDictionary.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnDictionary_Click);
            // 
            // btnAutoNokud
            // 
            this.btnAutoNokud.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnAutoNokud.Label = "ניקוד אוטומטי";
            this.btnAutoNokud.Name = "btnAutoNokud";
            this.btnAutoNokud.ShowImage = true;
            this.btnAutoNokud.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnAutoNikud_Click);
            // 
            // btnAddToDictionary
            // 
            this.btnAddToDictionary.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnAddToDictionary.Label = "הוסף למילון";
            this.btnAddToDictionary.Name = "btnAddToDictionary";
            this.btnAddToDictionary.ShowImage = true;
            this.btnAddToDictionary.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnAddToDictionary_Click);
            // 
            // NikudRibbon
            // 
            this.Name = "NikudRibbon";
            this.RibbonType = "Microsoft.Word.Document";
            this.Tabs.Add(this.tabNikud);
            this.Load += new Microsoft.Office.Tools.Ribbon.RibbonUIEventHandler(this.Ribbon1_Load);
            this.tabNikud.ResumeLayout(false);
            this.tabNikud.PerformLayout();
            this.groupNikud.ResumeLayout(false);
            this.groupNikud.PerformLayout();
            this.groupActions.ResumeLayout(false);
            this.groupActions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal Microsoft.Office.Tools.Ribbon.RibbonTab tabNikud;
        internal Microsoft.Office.Tools.Ribbon.RibbonGroup groupNikud;
        internal Microsoft.Office.Tools.Ribbon.RibbonGroup groupTaamim;
        internal Microsoft.Office.Tools.Ribbon.RibbonGroup groupActions;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnShva;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnHatafSegol;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnHatafPatach;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnHatafKamatz;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnChirik;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnTzire;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnSegol;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnPatach;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnKamatz;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnCholam;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnCholamHaser;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnKubutz;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnDagesh;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnDictionary;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnAutoNokud;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnAddToDictionary;
    }

    partial class ThisRibbonCollection
    {
        internal NikudRibbon Ribbon1
        {
            get { return this.GetRibbon<NikudRibbon>(); }
        }
    }
}
