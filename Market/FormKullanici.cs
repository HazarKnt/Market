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
    public partial class FormKullanici : Form
    {
        public FormKullanici()
        {
            InitializeComponent();
        }
        sqlbaglantisi bgl = new sqlbaglantisi();

        void ListelePersonelGiris()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * from PersonelGiris", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }
        void ListeleAdminGiris()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * from Admin", bgl.baglanti());
            da.Fill(dt);
            gridControl2.DataSource = dt;
        }

        private void FormKullanici_Load(object sender, EventArgs e)
        {
            ListelePersonelGiris();
            ListeleAdminGiris();
        }
        private void gridView1_FocusedRowObjectChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowObjectChangedEventArgs e)
        {
            DataRow dr = gridView1.GetDataRow(gridView1.FocusedRowHandle);
            if (dr != null)
            {
                TxtIDper.Text = dr["PersonelD"].ToString();
                TxtKullaniciPer.Text = dr["KullanıcıAdı"].ToString();
                TxtSifrePer.Text = dr["Sifre"].ToString();
            }
        }
        private void BtnKaydetPer_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("insert into PersonelGiris (KullanıcıAdı,Sifre) values (@p1,@p2)", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", TxtKullaniciPer.Text);
            komut.Parameters.AddWithValue("@p2", TxtSifrePer.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Personel Kullanıcısı Eklendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ListelePersonelGiris();
        }

        private void BtnSilPer_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("Delete from PersonelGiris where PersonelD=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", TxtIDper.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Personel Kullanıcısı Silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ListelePersonelGiris();
        }


        private void gridView2_FocusedRowObjectChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowObjectChangedEventArgs e)
        {
            DataRow dr = gridView2.GetDataRow(gridView2.FocusedRowHandle);
            if (dr != null)
            {
                TxtIDadmin.Text = dr["AdminID"].ToString();
                TxtKullaniciAdmin.Text = dr["KullanıcıAdı"].ToString();
                TxtSifreAdmin.Text = dr["Sifre"].ToString();
            }
        }


        private void BtnKaydetAdmin_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("insert into Admin (KullanıcıAdı,Sifre) values (@p1,@p2)", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", TxtKullaniciAdmin.Text);
            komut.Parameters.AddWithValue("@p2", TxtSifreAdmin.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Admin Kullanıcısı Eklendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ListeleAdminGiris();
        }

        private void BtnSilAdmin_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("Delete from Admin where AdminID=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", TxtIDadmin.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Admin Kullanıcısı Silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ListeleAdminGiris();
        }   

        
    }
}
