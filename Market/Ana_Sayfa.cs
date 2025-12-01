using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraBars;

namespace Market
{
    public partial class Ana_Sayfa : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public Ana_Sayfa()
        {
            InitializeComponent();
        }

        private void Ana_Sayfa_Load(object sender, EventArgs e)
        {
            // Admin rolü için tüm butonlar etkin
            if (Form1.KullaniciRol == "Admin")
            {
                BtnPersonel.Enabled = true;
                BtnStok.Enabled = true;
                BtnUrun.Enabled = true;
                BtnAna.Enabled = true;
            }
            // Personel rolü için sadece Ürünler butonu etkin
            else if (Form1.KullaniciRol == "Personel")
            {
                BtnPersonel.Enabled = false;
                BtnStok.Enabled = false;
                BtnUrun.Enabled = true;
                BtnAna.Enabled = false;
            }
        }

        FormPersonel frm1;
        private void BtnPersonel_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (Form1.KullaniciRol == "Admin") // sadece Admin erişebilir
            {
                frm1 = new FormPersonel();
                frm1.MdiParent = this;
                frm1.Show();
            }
            else
            {
                MessageBox.Show("Bu sayfaya erişim yetkiniz yok!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        FormStok frm2;
        private void BtnStok_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (Form1.KullaniciRol == "Admin") // sadece Admin erişebilir
            {
                frm2 = new FormStok();
                frm2.MdiParent = this;
                frm2.Show();
            }
            else
            {
                MessageBox.Show("Bu sayfaya erişim yetkiniz yok!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        FormUrun frm3;
        private void BtnUrun_ItemClick(object sender, ItemClickEventArgs e)
        {
            frm3 = new FormUrun();
            frm3.MdiParent = this;
            frm3.Show();
        }

        FormAna frm4;
        private void BtnAna_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (Form1.KullaniciRol == "Admin") // sadece Admin erişebilir
            {
                frm4 = new FormAna();
                frm4.MdiParent = this;
                frm4.Show();
            }
            else
            {
                MessageBox.Show("Bu sayfaya erişim yetkiniz yok!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        FormKullanici frm5;
        private void BtnKullanici_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (Form1.KullaniciRol == "Admin") // sadece Admin erişebilir
            {
                frm5 = new FormKullanici();
                frm5.MdiParent = this;
                frm5.Show();
            }
            else
            {
                MessageBox.Show("Bu sayfaya erişim yetkiniz yok!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        HesapMakinesi frm6;
        private void BtnHesap_ItemClick(object sender, ItemClickEventArgs e)
        {
            frm6 = new HesapMakinesi();
            frm6.MdiParent = this;
            frm6.Show();
        }
        private void BtnCikis_ItemClick(object sender, ItemClickEventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Çıkmak istediğinizden emin misiniz?", "Çıkış Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                this.Close();
                Form1 loginForm = new Form1();
                loginForm.Show();
            }
        }

        private void Ana_Sayfa_Load_1(object sender, EventArgs e)
        {

        }
    }
}
