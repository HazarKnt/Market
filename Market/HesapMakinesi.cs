using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Market
{
    public partial class HesapMakinesi : Form
    {
        public HesapMakinesi()
        {
            InitializeComponent();
        }

        private void textEdit1_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Double sayi1 = Convert.ToDouble(Txt1.Text);
            Double sayi2 = Convert.ToDouble(Txt2.Text);

            if (comboBoxEdit1.SelectedIndex == 0)//Comboboxtaki 0. indexi seçer.
                LblCevap.Text = (sayi1 + sayi2).ToString();
            else if (comboBoxEdit1.SelectedIndex == 1)
                LblCevap.Text = (sayi1 - sayi2).ToString();
            else if (comboBoxEdit1.SelectedIndex == 2)
                LblCevap.Text = (sayi1 / sayi2).ToString();
            else if (comboBoxEdit1.SelectedIndex == 3)
                LblCevap.Text = (sayi1 * sayi2).ToString();


            LblCevap.Visible = true;//label 4 ü yani sonucu görünür yapar.
        }
    }
}
