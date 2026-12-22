using System;
using System.Windows.Forms;

namespace otomasyonkirtasiye
{
    public partial class GirisForm : Form
    {
        public GirisForm()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            Form1 satisEkrani = new Form1();
            satisEkrani.FormClosed += (s, args) => this.Close();
            satisEkrani.Show();
            this.Hide();
        }

        private void lblBaslik_Click(object sender, EventArgs e)
        {

        }

        private void GirisForm_Load(object sender, EventArgs e)
        {

        }

        private void lblSurum_Click(object sender, EventArgs e)
        {

        }
    }
}