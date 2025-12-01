namespace Market
{
    partial class FormKullanici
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormKullanici));
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridControl2 = new DevExpress.XtraGrid.GridControl();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.TxtKullaniciPer = new DevExpress.XtraEditors.TextEdit();
            this.TxtSifrePer = new DevExpress.XtraEditors.TextEdit();
            this.TxtKullaniciAdmin = new DevExpress.XtraEditors.TextEdit();
            this.TxtSifreAdmin = new DevExpress.XtraEditors.TextEdit();
            this.BtnKaydetPer = new DevExpress.XtraEditors.SimpleButton();
            this.BtnKaydetAdmin = new DevExpress.XtraEditors.SimpleButton();
            this.BtnSilPer = new DevExpress.XtraEditors.SimpleButton();
            this.BtnSilAdmin = new DevExpress.XtraEditors.SimpleButton();
            this.TxtIDper = new DevExpress.XtraEditors.TextEdit();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.TxtIDadmin = new DevExpress.XtraEditors.TextEdit();
            this.labelControl8 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtKullaniciPer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtSifrePer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtKullaniciAdmin.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtSifreAdmin.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtIDper.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtIDadmin.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // gridControl1
            // 
            this.gridControl1.Location = new System.Drawing.Point(12, 12);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(637, 280);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.FocusedRowObjectChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowObjectChangedEventHandler(this.gridView1_FocusedRowObjectChanged);
            // 
            // gridControl2
            // 
            this.gridControl2.Location = new System.Drawing.Point(12, 307);
            this.gridControl2.MainView = this.gridView2;
            this.gridControl2.Name = "gridControl2";
            this.gridControl2.Size = new System.Drawing.Size(637, 280);
            this.gridControl2.TabIndex = 1;
            this.gridControl2.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView2});
            // 
            // gridView2
            // 
            this.gridView2.GridControl = this.gridControl2;
            this.gridView2.Name = "gridView2";
            this.gridView2.OptionsView.ShowGroupPanel = false;
            this.gridView2.FocusedRowObjectChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowObjectChangedEventHandler(this.gridView2_FocusedRowObjectChanged);
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(703, 107);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(98, 19);
            this.labelControl1.TabIndex = 2;
            this.labelControl1.Text = "Kullanıcı Adı :";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(758, 145);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(43, 19);
            this.labelControl2.TabIndex = 3;
            this.labelControl2.Text = "Şifre :";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(703, 404);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(98, 19);
            this.labelControl3.TabIndex = 4;
            this.labelControl3.Text = "Kullanıcı Adı :";
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(758, 444);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(43, 19);
            this.labelControl4.TabIndex = 5;
            this.labelControl4.Text = "Şifre :";
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Location = new System.Drawing.Point(703, 307);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(326, 29);
            this.labelControl5.TabIndex = 6;
            this.labelControl5.Text = "ADMİN KULLANICISI EKLE";
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl6.Appearance.Options.UseFont = true;
            this.labelControl6.Location = new System.Drawing.Point(703, 12);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(369, 29);
            this.labelControl6.TabIndex = 7;
            this.labelControl6.Text = "PERSONEL KULLANICISI EKLE";
            // 
            // TxtKullaniciPer
            // 
            this.TxtKullaniciPer.Location = new System.Drawing.Point(828, 104);
            this.TxtKullaniciPer.Name = "TxtKullaniciPer";
            this.TxtKullaniciPer.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtKullaniciPer.Properties.Appearance.Options.UseFont = true;
            this.TxtKullaniciPer.Size = new System.Drawing.Size(170, 26);
            this.TxtKullaniciPer.TabIndex = 8;
            // 
            // TxtSifrePer
            // 
            this.TxtSifrePer.Location = new System.Drawing.Point(828, 142);
            this.TxtSifrePer.Name = "TxtSifrePer";
            this.TxtSifrePer.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtSifrePer.Properties.Appearance.Options.UseFont = true;
            this.TxtSifrePer.Size = new System.Drawing.Size(170, 26);
            this.TxtSifrePer.TabIndex = 9;
            // 
            // TxtKullaniciAdmin
            // 
            this.TxtKullaniciAdmin.Location = new System.Drawing.Point(828, 401);
            this.TxtKullaniciAdmin.Name = "TxtKullaniciAdmin";
            this.TxtKullaniciAdmin.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtKullaniciAdmin.Properties.Appearance.Options.UseFont = true;
            this.TxtKullaniciAdmin.Size = new System.Drawing.Size(170, 26);
            this.TxtKullaniciAdmin.TabIndex = 10;
            // 
            // TxtSifreAdmin
            // 
            this.TxtSifreAdmin.Location = new System.Drawing.Point(828, 441);
            this.TxtSifreAdmin.Name = "TxtSifreAdmin";
            this.TxtSifreAdmin.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtSifreAdmin.Properties.Appearance.Options.UseFont = true;
            this.TxtSifreAdmin.Size = new System.Drawing.Size(170, 26);
            this.TxtSifreAdmin.TabIndex = 11;
            // 
            // BtnKaydetPer
            // 
            this.BtnKaydetPer.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BtnKaydetPer.ImageOptions.Image")));
            this.BtnKaydetPer.Location = new System.Drawing.Point(891, 183);
            this.BtnKaydetPer.Name = "BtnKaydetPer";
            this.BtnKaydetPer.Size = new System.Drawing.Size(107, 38);
            this.BtnKaydetPer.TabIndex = 12;
            this.BtnKaydetPer.Text = "KAYDET";
            this.BtnKaydetPer.Click += new System.EventHandler(this.BtnKaydetPer_Click);
            // 
            // BtnKaydetAdmin
            // 
            this.BtnKaydetAdmin.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BtnKaydetAdmin.ImageOptions.Image")));
            this.BtnKaydetAdmin.Location = new System.Drawing.Point(891, 486);
            this.BtnKaydetAdmin.Name = "BtnKaydetAdmin";
            this.BtnKaydetAdmin.Size = new System.Drawing.Size(107, 38);
            this.BtnKaydetAdmin.TabIndex = 13;
            this.BtnKaydetAdmin.Text = "KAYDET";
            this.BtnKaydetAdmin.Click += new System.EventHandler(this.BtnKaydetAdmin_Click);
            // 
            // BtnSilPer
            // 
            this.BtnSilPer.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BtnSilPer.ImageOptions.Image")));
            this.BtnSilPer.Location = new System.Drawing.Point(891, 227);
            this.BtnSilPer.Name = "BtnSilPer";
            this.BtnSilPer.Size = new System.Drawing.Size(107, 38);
            this.BtnSilPer.TabIndex = 14;
            this.BtnSilPer.Text = "SİL";
            this.BtnSilPer.Click += new System.EventHandler(this.BtnSilPer_Click);
            // 
            // BtnSilAdmin
            // 
            this.BtnSilAdmin.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BtnSilAdmin.ImageOptions.Image")));
            this.BtnSilAdmin.Location = new System.Drawing.Point(891, 530);
            this.BtnSilAdmin.Name = "BtnSilAdmin";
            this.BtnSilAdmin.Size = new System.Drawing.Size(107, 38);
            this.BtnSilAdmin.TabIndex = 15;
            this.BtnSilAdmin.Text = "SİL";
            this.BtnSilAdmin.Click += new System.EventHandler(this.BtnSilAdmin_Click);
            // 
            // TxtIDper
            // 
            this.TxtIDper.Enabled = false;
            this.TxtIDper.Location = new System.Drawing.Point(828, 72);
            this.TxtIDper.Name = "TxtIDper";
            this.TxtIDper.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtIDper.Properties.Appearance.Options.UseFont = true;
            this.TxtIDper.Size = new System.Drawing.Size(170, 26);
            this.TxtIDper.TabIndex = 17;
            // 
            // labelControl7
            // 
            this.labelControl7.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl7.Appearance.Options.UseFont = true;
            this.labelControl7.Location = new System.Drawing.Point(773, 75);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(28, 19);
            this.labelControl7.TabIndex = 16;
            this.labelControl7.Text = "ID :";
            // 
            // TxtIDadmin
            // 
            this.TxtIDadmin.Enabled = false;
            this.TxtIDadmin.Location = new System.Drawing.Point(828, 358);
            this.TxtIDadmin.Name = "TxtIDadmin";
            this.TxtIDadmin.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtIDadmin.Properties.Appearance.Options.UseFont = true;
            this.TxtIDadmin.Size = new System.Drawing.Size(170, 26);
            this.TxtIDadmin.TabIndex = 19;
            // 
            // labelControl8
            // 
            this.labelControl8.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl8.Appearance.Options.UseFont = true;
            this.labelControl8.Location = new System.Drawing.Point(773, 361);
            this.labelControl8.Name = "labelControl8";
            this.labelControl8.Size = new System.Drawing.Size(28, 19);
            this.labelControl8.TabIndex = 18;
            this.labelControl8.Text = "ID :";
            // 
            // FormKullanici
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1116, 614);
            this.Controls.Add(this.TxtIDadmin);
            this.Controls.Add(this.labelControl8);
            this.Controls.Add(this.TxtIDper);
            this.Controls.Add(this.labelControl7);
            this.Controls.Add(this.BtnSilAdmin);
            this.Controls.Add(this.BtnSilPer);
            this.Controls.Add(this.BtnKaydetAdmin);
            this.Controls.Add(this.BtnKaydetPer);
            this.Controls.Add(this.TxtSifreAdmin);
            this.Controls.Add(this.TxtKullaniciAdmin);
            this.Controls.Add(this.TxtSifrePer);
            this.Controls.Add(this.TxtKullaniciPer);
            this.Controls.Add(this.labelControl6);
            this.Controls.Add(this.labelControl5);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.gridControl2);
            this.Controls.Add(this.gridControl1);
            this.Name = "FormKullanici";
            this.Text = "FormKullanici";
            this.Load += new System.EventHandler(this.FormKullanici_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtKullaniciPer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtSifrePer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtKullaniciAdmin.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtSifreAdmin.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtIDper.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TxtIDadmin.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.GridControl gridControl2;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.TextEdit TxtKullaniciPer;
        private DevExpress.XtraEditors.TextEdit TxtSifrePer;
        private DevExpress.XtraEditors.TextEdit TxtKullaniciAdmin;
        private DevExpress.XtraEditors.TextEdit TxtSifreAdmin;
        private DevExpress.XtraEditors.SimpleButton BtnKaydetPer;
        private DevExpress.XtraEditors.SimpleButton BtnKaydetAdmin;
        private DevExpress.XtraEditors.SimpleButton BtnSilPer;
        private DevExpress.XtraEditors.SimpleButton BtnSilAdmin;
        private DevExpress.XtraEditors.TextEdit TxtIDper;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.TextEdit TxtIDadmin;
        private DevExpress.XtraEditors.LabelControl labelControl8;
    }
}