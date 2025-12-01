namespace Market
{
    partial class Ana_Sayfa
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Ana_Sayfa));
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.BtnAna = new DevExpress.XtraBars.BarButtonItem();
            this.BtnUrun = new DevExpress.XtraBars.BarButtonItem();
            this.BtnStok = new DevExpress.XtraBars.BarButtonItem();
            this.BtnPersonel = new DevExpress.XtraBars.BarButtonItem();
            this.BtnKullanici = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem1 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem2 = new DevExpress.XtraBars.BarButtonItem();
            this.BtnCikis = new DevExpress.XtraBars.BarButtonItem();
            this.BtnHesap = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.xtraTabbedMdiManager1 = new DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabbedMdiManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbon
            // 
            this.ribbon.ExpandCollapseItem.Id = 0;
            this.ribbon.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbon.ExpandCollapseItem,
            this.BtnAna,
            this.BtnUrun,
            this.BtnStok,
            this.BtnPersonel,
            this.BtnKullanici,
            this.barButtonItem1,
            this.barButtonItem2,
            this.BtnCikis,
            this.BtnHesap});
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ribbon.MaxItemId = 10;
            this.ribbon.Name = "ribbon";
            this.ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.ribbonPage1});
            this.ribbon.Size = new System.Drawing.Size(1589, 178);
            this.ribbon.StatusBar = this.ribbonStatusBar;
            // 
            // BtnAna
            // 
            this.BtnAna.Caption = "Ana Sayfa";
            this.BtnAna.Id = 1;
            this.BtnAna.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BtnAna.ImageOptions.Image")));
            this.BtnAna.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("BtnAna.ImageOptions.LargeImage")));
            this.BtnAna.ItemAppearance.Normal.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnAna.ItemAppearance.Normal.Options.UseFont = true;
            this.BtnAna.Name = "BtnAna";
            this.BtnAna.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnAna_ItemClick);
            // 
            // BtnUrun
            // 
            this.BtnUrun.Caption = "Ürünler";
            this.BtnUrun.Id = 2;
            this.BtnUrun.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BtnUrun.ImageOptions.Image")));
            this.BtnUrun.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("BtnUrun.ImageOptions.LargeImage")));
            this.BtnUrun.ItemAppearance.Normal.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnUrun.ItemAppearance.Normal.Options.UseFont = true;
            this.BtnUrun.Name = "BtnUrun";
            this.BtnUrun.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnUrun_ItemClick);
            // 
            // BtnStok
            // 
            this.BtnStok.Caption = "Stok Takip";
            this.BtnStok.Id = 3;
            this.BtnStok.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BtnStok.ImageOptions.Image")));
            this.BtnStok.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("BtnStok.ImageOptions.LargeImage")));
            this.BtnStok.ItemAppearance.Normal.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnStok.ItemAppearance.Normal.Options.UseFont = true;
            this.BtnStok.Name = "BtnStok";
            this.BtnStok.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnStok_ItemClick);
            // 
            // BtnPersonel
            // 
            this.BtnPersonel.Caption = "Personeller";
            this.BtnPersonel.Id = 4;
            this.BtnPersonel.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BtnPersonel.ImageOptions.Image")));
            this.BtnPersonel.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("BtnPersonel.ImageOptions.LargeImage")));
            this.BtnPersonel.ItemAppearance.Normal.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnPersonel.ItemAppearance.Normal.Options.UseFont = true;
            this.BtnPersonel.Name = "BtnPersonel";
            this.BtnPersonel.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnPersonel_ItemClick);
            // 
            // BtnKullanici
            // 
            this.BtnKullanici.Caption = "Kullanıcı Ekle";
            this.BtnKullanici.Id = 5;
            this.BtnKullanici.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BtnKullanici.ImageOptions.Image")));
            this.BtnKullanici.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("BtnKullanici.ImageOptions.LargeImage")));
            this.BtnKullanici.ItemAppearance.Normal.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnKullanici.ItemAppearance.Normal.Options.UseFont = true;
            this.BtnKullanici.Name = "BtnKullanici";
            this.BtnKullanici.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnKullanici_ItemClick);
            // 
            // barButtonItem1
            // 
            this.barButtonItem1.Caption = "Çıkış";
            this.barButtonItem1.Id = 6;
            this.barButtonItem1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItem1.ImageOptions.Image")));
            this.barButtonItem1.Name = "barButtonItem1";
            // 
            // barButtonItem2
            // 
            this.barButtonItem2.Caption = "Ayarlar";
            this.barButtonItem2.Id = 7;
            this.barButtonItem2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonItem2.ImageOptions.Image")));
            this.barButtonItem2.Name = "barButtonItem2";
            // 
            // BtnCikis
            // 
            this.BtnCikis.Caption = "Çıkış Yap";
            this.BtnCikis.Id = 8;
            this.BtnCikis.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BtnCikis.ImageOptions.Image")));
            this.BtnCikis.Name = "BtnCikis";
            this.BtnCikis.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnCikis_ItemClick);
            // 
            // BtnHesap
            // 
            this.BtnHesap.Caption = "Hesap Makinesi";
            this.BtnHesap.Id = 9;
            this.BtnHesap.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BtnHesap.ImageOptions.Image")));
            this.BtnHesap.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("BtnHesap.ImageOptions.LargeImage")));
            this.BtnHesap.Name = "BtnHesap";
            this.BtnHesap.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnHesap_ItemClick);
            // 
            // ribbonPage1
            // 
            this.ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroup1});
            this.ribbonPage1.Name = "ribbonPage1";
            this.ribbonPage1.Text = "KNT MARKET";
            // 
            // ribbonPageGroup1
            // 
            this.ribbonPageGroup1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("ribbonPageGroup1.ImageOptions.Image")));
            this.ribbonPageGroup1.ItemLinks.Add(this.BtnAna);
            this.ribbonPageGroup1.ItemLinks.Add(this.BtnUrun);
            this.ribbonPageGroup1.ItemLinks.Add(this.BtnStok);
            this.ribbonPageGroup1.ItemLinks.Add(this.BtnPersonel);
            this.ribbonPageGroup1.ItemLinks.Add(this.BtnKullanici);
            this.ribbonPageGroup1.ItemLinks.Add(this.BtnHesap);
            this.ribbonPageGroup1.ItemLinks.Add(this.BtnCikis);
            this.ribbonPageGroup1.Name = "ribbonPageGroup1";
            // 
            // ribbonStatusBar
            // 
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 1064);
            this.ribbonStatusBar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbon;
            this.ribbonStatusBar.Size = new System.Drawing.Size(1589, 37);
            // 
            // xtraTabbedMdiManager1
            // 
            this.xtraTabbedMdiManager1.MdiParent = this;
            // 
            // Ana_Sayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1589, 1101);
            this.Controls.Add(this.ribbonStatusBar);
            this.Controls.Add(this.ribbon);
            this.IsMdiContainer = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Ana_Sayfa";
            this.Ribbon = this.ribbon;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StatusBar = this.ribbonStatusBar;
            this.Text = "KANAT MARKET";
            this.Load += new System.EventHandler(this.Ana_Sayfa_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabbedMdiManager1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraBars.BarButtonItem BtnAna;
        private DevExpress.XtraBars.BarButtonItem BtnUrun;
        private DevExpress.XtraBars.BarButtonItem BtnStok;
        private DevExpress.XtraBars.BarButtonItem BtnPersonel;
        private DevExpress.XtraBars.BarButtonItem BtnKullanici;
        private DevExpress.XtraTabbedMdi.XtraTabbedMdiManager xtraTabbedMdiManager1;
        private DevExpress.XtraBars.BarButtonItem barButtonItem1;
        private DevExpress.XtraBars.BarButtonItem barButtonItem2;
        private DevExpress.XtraBars.BarButtonItem BtnCikis;
        private DevExpress.XtraBars.BarButtonItem BtnHesap;
    }
}