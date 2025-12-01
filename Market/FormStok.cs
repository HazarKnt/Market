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
    public partial class FormStok : Form
    {
        public FormStok()
        {
            InitializeComponent();
        }
        sqlbaglantisi bgl = new sqlbaglantisi();
        void Listele()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * from Stok", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }

        void kategorigetir()
        {
            SqlCommand komut = new SqlCommand("Select * from Kategori", bgl.baglanti());
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                CmbKategori.Properties.Items.Add(dr[1]);
            }
            bgl.baglanti().Close();
        }
        void temizle()
        {
            TxtID.Text = "";
            CmbKategori.Text = "";
            TxtMarka.Text = "";
            TxtAdet.Text = "";
            TxtFiyat.Text = "";
        }
        private void FormStok_Load(object sender, EventArgs e)
        {
            Listele();
            kategorigetir();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("insert into Stok (kategori,marka,adet,fiyat) values (@p1,@p2,@p3,@p4)", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", CmbKategori.Text);
            komut.Parameters.AddWithValue("@p2", TxtMarka.Text);
            komut.Parameters.AddWithValue("@p3", TxtAdet.Text);
            komut.Parameters.AddWithValue("@p4", TxtFiyat.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Stok Eklendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
        }

        private void gridView1_FocusedRowObjectChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowObjectChangedEventArgs e)
        {
            DataRow dr = gridView1.GetDataRow(gridView1.FocusedRowHandle);
            if (dr != null)
            {
                TxtID.Text = dr["STOKID"].ToString();
                CmbKategori.Text = dr["kategori"].ToString();
                TxtMarka.Text = dr["marka"].ToString();
                TxtAdet.Text = dr["adet"].ToString();
                TxtFiyat.Text = dr["fiyat"].ToString();
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("Delete from Stok where STOKID=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", TxtID.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Stok Silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Listele();
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("Update Stok set kategori=@p1, marka=@p2, adet=@p3, fiyat=@p4 where STOKID=@p5", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", CmbKategori.Text);
            komut.Parameters.AddWithValue("@p2", TxtMarka.Text);
            komut.Parameters.AddWithValue("@p3", TxtAdet.Text);
            komut.Parameters.AddWithValue("@p4", TxtFiyat.Text);
            komut.Parameters.AddWithValue("@p5", TxtID.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Personel Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            temizle();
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
