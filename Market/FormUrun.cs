using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Market
{
    public partial class FormUrun : Form
    {
        public FormUrun()
        {
            InitializeComponent();
        }
        sqlbaglantisi bgl = new sqlbaglantisi();
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            ListeleTemizlikUrunleri();
        }

        void ListeleTemizlikUrunleri()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Stok WHERE kategori = 'Temizlik'", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            ListeleAtistirmalik();
        }
        void ListeleAtistirmalik()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Stok WHERE kategori = 'Atıştırmalık'", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }

        private void BtnSut_Click(object sender, EventArgs e)
        {
            ListeleSutUrunleri();
        }

        void ListeleSutUrunleri()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Stok WHERE kategori = 'Süt ürünleri'", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }

        private void BtnDondurma_Click(object sender, EventArgs e)
        {
            ListeleDondurma();
        }
        void ListeleDondurma()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Stok WHERE kategori = 'Dondurma'", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }


       


        private void BtnTemel_Click(object sender, EventArgs e)
        {
            ListeleTemelGida();
        }
        void ListeleTemelGida()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Stok WHERE kategori = 'Temel Gıda'", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }
        private void BtnYiyecek_Click(object sender, EventArgs e)
        {
            ListeleYiyecek();
        }
        void ListeleYiyecek()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Stok WHERE kategori = 'Yiyecek'", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }
        private void BtnKisisel_Click(object sender, EventArgs e)
        {
            ListeleKisiselBakim();
        }
        void ListeleKisiselBakim()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Stok WHERE kategori = 'Kişisel Bakım'", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }
        private void BtnMeyve_Click(object sender, EventArgs e)
        {
            ListeleMeyve();
        }
        void ListeleMeyve()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Stok WHERE kategori = 'Meyve'", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }
        private void BtnSebze_Click(object sender, EventArgs e)
        {
            ListeleSebze();
        }
        void ListeleSebze()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Stok WHERE kategori = 'Sebze'", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }
        private void BtnIcecek_Click(object sender, EventArgs e)
        {
            ListeleIcecek();
        }
        void ListeleIcecek()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Stok WHERE kategori = 'İçecek'", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }
        private void BtnAlkol_Click(object sender, EventArgs e)
        {
            ListeleAlkol();
        }

        void ListeleAlkol()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Stok WHERE kategori = 'Alkol'", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }
        private void BtnFirin_Click(object sender, EventArgs e)
        {
            ListeleFirin();
        }

        void ListeleFirin()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Stok WHERE kategori = 'Fırın'", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }

        private void TxtFiltrele_EditValueChanged(object sender, EventArgs e)
        {
            Filtrele(TxtFiltrele.Text);
        }

        void Filtrele(string aramaTerimi)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter($"Select * from Stok WHERE Marka LIKE '%{aramaTerimi}%' OR Kategori LIKE '%{aramaTerimi}%' ORDER BY STOKID ASC", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
            gridControl1.Refresh(); // GridControl'ü yenile
        }
    }
}



