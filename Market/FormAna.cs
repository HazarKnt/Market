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
    public partial class FormAna : Form
    {
        public FormAna()
        {
            InitializeComponent();
        }
        
        //Sql bağlantısı
        sqlbaglantisi bgl = new sqlbaglantisi();
        void ListelePersonel()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * from Personel", bgl.baglanti());
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }
        void ListeleKategori()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * from Kategori", bgl.baglanti());
            da.Fill(dt);
            gridControl2.DataSource = dt;
        }

        private void FormAna_Load(object sender, EventArgs e)
        {
            ListelePersonel();
            ListeleKategori();
        }
    }
}
