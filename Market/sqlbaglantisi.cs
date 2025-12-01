using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
namespace Market
{
    class sqlbaglantisi
    {
        public SqlConnection baglanti()
        {
            SqlConnection baglan = new SqlConnection(@"Data Source = DESKTOP-GTO9OIJ; Initial Catalog = dbo.MarketOtomasyon; Integrated Security = True");
            baglan.Open();
            return baglan;
        }
    }
}
