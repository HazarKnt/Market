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
        public partial class Form1 : Form
        {
            sqlbaglantisi bgl = new sqlbaglantisi();
            public static string KullaniciRol;

            public Form1()
            {
                InitializeComponent();
            }

            private void BtnPersonel_Click(object sender, EventArgs e)
            {
                PersonelGirisYap();
            }

            private void BtnAdmin_Click(object sender, EventArgs e)
            {
                AdminGirisYap();
            }

            private void AdminGirisYap()
            {
                string kullaniciAdi = TxtKullanici.Text;
                string sifre = TxtSifre.Text;

                SqlCommand komut = new SqlCommand("SELECT * FROM Admin WHERE KullanıcıAdı=@kullaniciAdi AND Sifre=@sifre", bgl.baglanti());
                komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                komut.Parameters.AddWithValue("@sifre", sifre);

                SqlDataReader dr = komut.ExecuteReader();
                if (dr.Read())
                {
                    KullaniciRol = "Admin";
                    bgl.baglanti().Close();

                    Ana_Sayfa anaForm = new Ana_Sayfa();
                    anaForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Admin kullanıcı adı veya şifre yanlış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private void PersonelGirisYap()
            {
                string kullaniciAdi = TxtKullanici.Text;
                string sifre = TxtSifre.Text;

                SqlCommand komut = new SqlCommand("SELECT * FROM PersonelGiris WHERE KullanıcıAdı=@kullaniciAdi AND Sifre=@sifre", bgl.baglanti());
                komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                komut.Parameters.AddWithValue("@sifre", sifre);

                SqlDataReader dr = komut.ExecuteReader();
                if (dr.Read())
                {
                    KullaniciRol = "Personel";
                    bgl.baglanti().Close();

                    Ana_Sayfa anaForm = new Ana_Sayfa();
                    anaForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Personel kullanıcı adı veya şifre yanlış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
