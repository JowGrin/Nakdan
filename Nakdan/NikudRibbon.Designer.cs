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
            this.groupActions = this.Factory.CreateRibbonGroup();
            this.groupSearchNoNikuk = this.Factory.CreateRibbonGroup();
            this.label1 = this.Factory.CreateRibbonLabel();
            this.groupTaamim = this.Factory.CreateRibbonGroup();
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
            this.btnDictionary = this.Factory.CreateRibbonButton();
            this.btnAutoNokud = this.Factory.CreateRibbonButton();
            this.btnAddToDictionary = this.Factory.CreateRibbonButton();
            this.btnCleanNikud = this.Factory.CreateRibbonButton();
            this.btnNext = this.Factory.CreateRibbonButton();
            this.btnPrev = this.Factory.CreateRibbonButton();
            this.btnKadma = this.Factory.CreateRibbonButton();
            this.btnPashta = this.Factory.CreateRibbonButton();
            this.btnMunach = this.Factory.CreateRibbonButton();
            this.btnZarka = this.Factory.CreateRibbonButton();
            this.btnSegolT = this.Factory.CreateRibbonButton();
            this.btnReviei = this.Factory.CreateRibbonButton();
            this.btnMahapach = this.Factory.CreateRibbonButton();
            this.btnZakefKatan = this.Factory.CreateRibbonButton();
            this.btnZakefGadol = this.Factory.CreateRibbonButton();
            this.btnMercha = this.Factory.CreateRibbonButton();
            this.btnTipcha = this.Factory.CreateRibbonButton();
            this.btnEtnachta = this.Factory.CreateRibbonButton();
            this.btnPazer = this.Factory.CreateRibbonButton();
            this.btnTlishaKtana = this.Factory.CreateRibbonButton();
            this.btnTlishaGdola = this.Factory.CreateRibbonButton();
            this.btnKadma2 = this.Factory.CreateRibbonButton();
            this.btnAzla = this.Factory.CreateRibbonButton();
            this.btnAzlaGeresh = this.Factory.CreateRibbonButton();
            this.btnGershayim = this.Factory.CreateRibbonButton();
            this.btnDarga = this.Factory.CreateRibbonButton();
            this.btnTevir = this.Factory.CreateRibbonButton();
            this.btnYetiv = this.Factory.CreateRibbonButton();
            this.btnShalshelet = this.Factory.CreateRibbonButton();
            this.btnKarneyPara = this.Factory.CreateRibbonButton();
            this.btnMerchaKfula = this.Factory.CreateRibbonButton();
            this.btnYerachBrnYomo = this.Factory.CreateRibbonButton();
            this.btnMeteg = this.Factory.CreateRibbonButton();
            this.tabNikud.SuspendLayout();
            this.groupNikud.SuspendLayout();
            this.groupActions.SuspendLayout();
            this.groupSearchNoNikuk.SuspendLayout();
            this.groupTaamim.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabNikud
            // 
            this.tabNikud.Groups.Add(this.groupNikud);
            this.tabNikud.Groups.Add(this.groupActions);
            this.tabNikud.Groups.Add(this.groupSearchNoNikuk);
            this.tabNikud.Groups.Add(this.groupTaamim);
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
            // groupActions
            // 
            this.groupActions.Items.Add(this.btnDictionary);
            this.groupActions.Items.Add(this.btnAutoNokud);
            this.groupActions.Items.Add(this.btnAddToDictionary);
            this.groupActions.Items.Add(this.btnCleanNikud);
            this.groupActions.Label = "פעולות";
            this.groupActions.Name = "groupActions";
            // 
            // groupSearchNoNikuk
            // 
            this.groupSearchNoNikuk.Items.Add(this.label1);
            this.groupSearchNoNikuk.Items.Add(this.btnNext);
            this.groupSearchNoNikuk.Items.Add(this.btnPrev);
            this.groupSearchNoNikuk.Label = "חיפוש ללא ניקוד";
            this.groupSearchNoNikuk.Name = "groupSearchNoNikuk";
            // 
            // label1
            // 
            this.label1.Label = "חפש ללא ניקוד";
            this.label1.Name = "label1";
            // 
            // groupTaamim
            // 
            this.groupTaamim.Items.Add(this.btnKadma);
            this.groupTaamim.Items.Add(this.btnPashta);
            this.groupTaamim.Items.Add(this.btnMunach);
            this.groupTaamim.Items.Add(this.btnZarka);
            this.groupTaamim.Items.Add(this.btnSegolT);
            this.groupTaamim.Items.Add(this.btnReviei);
            this.groupTaamim.Items.Add(this.btnMahapach);
            this.groupTaamim.Items.Add(this.btnZakefKatan);
            this.groupTaamim.Items.Add(this.btnZakefGadol);
            this.groupTaamim.Items.Add(this.btnMercha);
            this.groupTaamim.Items.Add(this.btnTipcha);
            this.groupTaamim.Items.Add(this.btnEtnachta);
            this.groupTaamim.Items.Add(this.btnPazer);
            this.groupTaamim.Items.Add(this.btnTlishaKtana);
            this.groupTaamim.Items.Add(this.btnTlishaGdola);
            this.groupTaamim.Items.Add(this.btnKadma2);
            this.groupTaamim.Items.Add(this.btnAzla);
            this.groupTaamim.Items.Add(this.btnAzlaGeresh);
            this.groupTaamim.Items.Add(this.btnGershayim);
            this.groupTaamim.Items.Add(this.btnDarga);
            this.groupTaamim.Items.Add(this.btnTevir);
            this.groupTaamim.Items.Add(this.btnYetiv);
            this.groupTaamim.Items.Add(this.btnShalshelet);
            this.groupTaamim.Items.Add(this.btnKarneyPara);
            this.groupTaamim.Items.Add(this.btnMerchaKfula);
            this.groupTaamim.Items.Add(this.btnYerachBrnYomo);
            this.groupTaamim.Items.Add(this.btnMeteg);
            this.groupTaamim.Label = "טעמי המקרא";
            this.groupTaamim.Name = "groupTaamim";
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
            // btnDictionary
            // 
            this.btnDictionary.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnDictionary.Image = ((System.Drawing.Image)(resources.GetObject("btnDictionary.Image")));
            this.btnDictionary.Label = "מילון";
            this.btnDictionary.Name = "btnDictionary";
            this.btnDictionary.ShowImage = true;
            this.btnDictionary.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnDictionary_Click);
            // 
            // btnAutoNokud
            // 
            this.btnAutoNokud.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnAutoNokud.Image = ((System.Drawing.Image)(resources.GetObject("btnAutoNokud.Image")));
            this.btnAutoNokud.Label = "ניקוד אוטומטי";
            this.btnAutoNokud.Name = "btnAutoNokud";
            this.btnAutoNokud.ShowImage = true;
            this.btnAutoNokud.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnAutoNikud_Click);
            // 
            // btnAddToDictionary
            // 
            this.btnAddToDictionary.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.btnAddToDictionary.Image = ((System.Drawing.Image)(resources.GetObject("btnAddToDictionary.Image")));
            this.btnAddToDictionary.Label = "הוסף למילון";
            this.btnAddToDictionary.Name = "btnAddToDictionary";
            this.btnAddToDictionary.ShowImage = true;
            this.btnAddToDictionary.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnAddToDictionary_Click);
            // 
            // btnCleanNikud
            // 
            this.btnCleanNikud.Image = ((System.Drawing.Image)(resources.GetObject("btnCleanNikud.Image")));
            this.btnCleanNikud.Label = "הסר ניקוד";
            this.btnCleanNikud.Name = "btnCleanNikud";
            this.btnCleanNikud.ShowImage = true;
            this.btnCleanNikud.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnCleanNikud_Click);
            // 
            // btnNext
            // 
            this.btnNext.Image = ((System.Drawing.Image)(resources.GetObject("btnNext.Image")));
            this.btnNext.Label = "הבא";
            this.btnNext.Name = "btnNext";
            this.btnNext.ShowImage = true;
            this.btnNext.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnNext_Click_1);
            // 
            // btnPrev
            // 
            this.btnPrev.Image = ((System.Drawing.Image)(resources.GetObject("btnPrev.Image")));
            this.btnPrev.Label = "הקודם";
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.ShowImage = true;
            this.btnPrev.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnPrev_Click);
            // 
            // btnKadma
            // 
            this.btnKadma.Label = "קדמא";
            this.btnKadma.Name = "btnKadma";
            this.btnKadma.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnKadma_Click);
            // 
            // btnPashta
            // 
            this.btnPashta.Label = "פשטא";
            this.btnPashta.Name = "btnPashta";
            this.btnPashta.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnPashta_Click);
            // 
            // btnMunach
            // 
            this.btnMunach.Label = "מנח";
            this.btnMunach.Name = "btnMunach";
            this.btnMunach.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnMunachT);
            // 
            // btnZarka
            // 
            this.btnZarka.Label = "זרקא";
            this.btnZarka.Name = "btnZarka";
            this.btnZarka.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnZarka_Click);
            // 
            // btnSegolT
            // 
            this.btnSegolT.Label = "סגול";
            this.btnSegolT.Name = "btnSegolT";
            this.btnSegolT.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnSegolT_Click);
            // 
            // btnReviei
            // 
            this.btnReviei.Label = "רביעי";
            this.btnReviei.Name = "btnReviei";
            this.btnReviei.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnReviei_Click);
            // 
            // btnMahapach
            // 
            this.btnMahapach.Label = "מהפך";
            this.btnMahapach.Name = "btnMahapach";
            this.btnMahapach.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnMahapach_Click);
            // 
            // btnZakefKatan
            // 
            this.btnZakefKatan.Label = "זקף-קטן";
            this.btnZakefKatan.Name = "btnZakefKatan";
            this.btnZakefKatan.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnZakefKatan_Click);
            // 
            // btnZakefGadol
            // 
            this.btnZakefGadol.Label = "זקף-גדול";
            this.btnZakefGadol.Name = "btnZakefGadol";
            this.btnZakefGadol.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnZakefGadol_Click);
            // 
            // btnMercha
            // 
            this.btnMercha.Label = "מרכא";
            this.btnMercha.Name = "btnMercha";
            this.btnMercha.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnMercha_Click);
            // 
            // btnTipcha
            // 
            this.btnTipcha.Label = "טפחא";
            this.btnTipcha.Name = "btnTipcha";
            this.btnTipcha.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnTipcha_Click);
            // 
            // btnEtnachta
            // 
            this.btnEtnachta.Label = "אתנחתא";
            this.btnEtnachta.Name = "btnEtnachta";
            this.btnEtnachta.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnEtnachta_Click);
            // 
            // btnPazer
            // 
            this.btnPazer.Label = "פזר";
            this.btnPazer.Name = "btnPazer";
            this.btnPazer.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnPazer_Click);
            // 
            // btnTlishaKtana
            // 
            this.btnTlishaKtana.Label = "תלישא-קטנה";
            this.btnTlishaKtana.Name = "btnTlishaKtana";
            this.btnTlishaKtana.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnTlishaKtana_Click);
            // 
            // btnTlishaGdola
            // 
            this.btnTlishaGdola.Label = "תלישא-גדולה";
            this.btnTlishaGdola.Name = "btnTlishaGdola";
            this.btnTlishaGdola.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnTlishaGdola_Click);
            // 
            // btnKadma2
            // 
            this.btnKadma2.Label = "קדמא";
            this.btnKadma2.Name = "btnKadma2";
            this.btnKadma2.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnKadma_Click);
            // 
            // btnAzla
            // 
            this.btnAzla.Label = "אזלא";
            this.btnAzla.Name = "btnAzla";
            this.btnAzla.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnAzla_Click);
            // 
            // btnAzlaGeresh
            // 
            this.btnAzlaGeresh.Label = "אזלא-גרש";
            this.btnAzlaGeresh.Name = "btnAzlaGeresh";
            this.btnAzlaGeresh.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnAzla_Click);
            // 
            // btnGershayim
            // 
            this.btnGershayim.Label = "גרשיים";
            this.btnGershayim.Name = "btnGershayim";
            this.btnGershayim.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnGershayim_Click);
            // 
            // btnDarga
            // 
            this.btnDarga.Label = "דרגא";
            this.btnDarga.Name = "btnDarga";
            this.btnDarga.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnDarga_Click);
            // 
            // btnTevir
            // 
            this.btnTevir.Label = "תביר";
            this.btnTevir.Name = "btnTevir";
            this.btnTevir.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnTevir_Click);
            // 
            // btnYetiv
            // 
            this.btnYetiv.Label = "יתיב";
            this.btnYetiv.Name = "btnYetiv";
            this.btnYetiv.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnYetiv_Click);
            // 
            // btnShalshelet
            // 
            this.btnShalshelet.Label = "שלשלת";
            this.btnShalshelet.Name = "btnShalshelet";
            this.btnShalshelet.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnShalshelet_Click);
            // 
            // btnKarneyPara
            // 
            this.btnKarneyPara.Label = "קרני-פרה";
            this.btnKarneyPara.Name = "btnKarneyPara";
            this.btnKarneyPara.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnKarneyPara_Click);
            // 
            // btnMerchaKfula
            // 
            this.btnMerchaKfula.Label = "מרכא-כפולה";
            this.btnMerchaKfula.Name = "btnMerchaKfula";
            this.btnMerchaKfula.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnMerchaKfula_Click);
            // 
            // btnYerachBrnYomo
            // 
            this.btnYerachBrnYomo.Label = "ירח-בן-יומו";
            this.btnYerachBrnYomo.Name = "btnYerachBrnYomo";
            this.btnYerachBrnYomo.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnYerachBrnYomo_Click);
            // 
            // btnMeteg
            // 
            this.btnMeteg.Label = "מתג";
            this.btnMeteg.Name = "btnMeteg";
            this.btnMeteg.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnMeteg_Click);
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
            this.groupSearchNoNikuk.ResumeLayout(false);
            this.groupSearchNoNikuk.PerformLayout();
            this.groupTaamim.ResumeLayout(false);
            this.groupTaamim.PerformLayout();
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
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnKadma;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnPashta;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnMunach;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnZarka;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnSegolT;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnReviei;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnMahapach;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnZakefKatan;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnZakefGadol;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnTipcha;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnEtnachta;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnPazer;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnTlishaKtana;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnTlishaGdola;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnAzlaGeresh;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnGershayim;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnDarga;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnTevir;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnShalshelet;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnKarneyPara;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnMerchaKfula;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnYerachBrnYomo;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnMeteg;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnMercha;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnKadma2;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnAzla;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnYetiv;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnCleanNikud;
        internal Microsoft.Office.Tools.Ribbon.RibbonGroup groupSearchNoNikuk;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnNext;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton btnPrev;
        internal Microsoft.Office.Tools.Ribbon.RibbonLabel label1;
    }

    partial class ThisRibbonCollection
    {
        internal NikudRibbon Ribbon1
        {
            get { return this.GetRibbon<NikudRibbon>(); }
        }
    }
}
