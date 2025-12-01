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
    public partial class FormPersonel : Form
    {
        public FormPersonel()
        {
            InitializeComponent();
        }

        //Sql bağlantısı
        sqlbaglantisi bgl = new sqlbaglantisi();
        
        //Tabloyu listele
        void Listele()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * from Personel", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }
        //Temizleme işlemi
        void temizle()
        {
            TxtID.Text = "";
            TxtAd.Text = "";
            TxtSoyad.Text = "";
            MskTelefon.Text = "";
            TxtMail.Text = "";
            Txtİl.Text = "";
        }
        //Load ekranı
        private void FormPersonel_Load(object sender, EventArgs e)
        {
            Listele();
        }

        //Kaydetme
        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("insert into Personel (PRSNLAD,PRSNLSOYAD,PRSNLNO,PRSNLMAİL,PRSNLİL) values (@p1,@p2,@p3,@p4,@p5)", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", TxtAd.Text);
            komut.Parameters.AddWithValue("@p2", TxtSoyad.Text);
            komut.Parameters.AddWithValue("@p3", MskTelefon.Text);
            komut.Parameters.AddWithValue("@p4", TxtMail.Text);
            komut.Parameters.AddWithValue("@p5", Txtİl.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Personel Eklendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
        }

        //Satıra tıklayınca gereken alanlarda bilgilerin gelmesi.
        private void personelGrid_FocusedRowObjectChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowObjectChangedEventArgs e)
        {
            DataRow dr = personelGrid.GetDataRow(personelGrid.FocusedRowHandle);
            if (dr != null)
            {
                TxtID.Text = dr["PRSNLID"].ToString();
                TxtAd.Text = dr["PRSNLAD"].ToString();
                TxtSoyad.Text = dr["PRSNLSOYAD"].ToString();
                MskTelefon.Text = dr["PRSNLNO"].ToString();
                TxtMail.Text = dr["PRSNLMAİL"].ToString();
                Txtİl.Text = dr["PRSNLİL"].ToString();
            }
        }

        //Güncelle işlemi
        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("Update Personel set PRSNLAD=@p1, PRSNLSOYAD=@p2, PRSNLNO=@p3, PRSNLMAİL=@p4, PRSNLİL=@p5 where PRSNLID=@p6", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", TxtAd.Text);
            komut.Parameters.AddWithValue("@p2", TxtSoyad.Text);
            komut.Parameters.AddWithValue("@p3", MskTelefon.Text);
            komut.Parameters.AddWithValue("@p4", TxtMail.Text);
            komut.Parameters.AddWithValue("@p5", Txtİl.Text);
            komut.Parameters.AddWithValue("@p6", TxtID.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Personel Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
        }

        //Silme işlemi
        private void BtnSil_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("Delete from Personel where PRSNLID=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", TxtID.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Personel Silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Listele();
        }

        //Temizle metodunu çağırma.
        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            temizle();
        }
    }
}
