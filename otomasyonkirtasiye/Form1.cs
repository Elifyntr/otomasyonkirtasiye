using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace otomasyonkirtasiye
{
    public partial class Form1 : Form
    {
        private readonly string _connString =
            ConfigurationManager.ConnectionStrings["KirtasiyeConn"].ConnectionString;

        private int _seciliSaleId = 0;

        public Form1()
        {
            InitializeComponent();
            cmbUrun.SelectedIndexChanged += cmbUrun_SelectedIndexChanged;
            txtAdet.TextChanged += txtAdet_TextChanged;

        }
        

        private void Form1_Load(object sender, EventArgs e)
        {
            UrunleriYukle();
            MusterileriYukle();
            SatislariListele();
        }

        private void UrunleriYukle()
        {
            using (SqlConnection conn = new SqlConnection(_connString))
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT product_id, product_name FROM Table_Products ORDER BY product_name", conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbUrun.DisplayMember = "product_name";
                cmbUrun.ValueMember = "product_id";
                cmbUrun.DataSource = dt;
            }
        }
        
        private void MusterileriYukle()
        {
            using (SqlConnection conn = new SqlConnection(_connString))
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT customer_id, full_name FROM Table_Customers ORDER BY full_name", conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbMusteri.DisplayMember = "full_name";
                cmbMusteri.ValueMember = "customer_id";
                cmbMusteri.DataSource = dt;
            }
        }

        private void SatislariListele()
        {
            using (SqlConnection conn = new SqlConnection(_connString))
            using (SqlCommand cmd = new SqlCommand("sp_select_Table_Sales", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSatislar.DataSource = dt;
                    BasliklariDuzenle();
                }
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            SatislariListele();
        }
            private void BasliklariDuzenle()
        {
            if (dgvSatislar.Columns["sale_id"] != null)
                dgvSatislar.Columns["sale_id"].HeaderText = "Satış ID";
            if (dgvSatislar.Columns["full_name"] != null)
                dgvSatislar.Columns["full_name"].HeaderText = "Müşteri Adı";
            if (dgvSatislar.Columns["product_name"] != null)
                dgvSatislar.Columns["product_name"].HeaderText = "Ürün Adı";
            if (dgvSatislar.Columns["customer_name"] != null)
            {
                dgvSatislar.Columns["customer_name"].Visible = true;
                dgvSatislar.Columns["customer_name"].HeaderText = "Müşteri Adı";
            }
            if (dgvSatislar.Columns["quantity"] != null)
                dgvSatislar.Columns["quantity"].HeaderText = "Adet";
            if (dgvSatislar.Columns["unit_price"] != null)
            {
                dgvSatislar.Columns["unit_price"].HeaderText = "Birim Fiyat";
                dgvSatislar.Columns["unit_price"].DefaultCellStyle.Format = "N2";
            }
            if (dgvSatislar.Columns["total_price"] != null)
            {
                dgvSatislar.Columns["total_price"].HeaderText = "Toplam Tutar";
                dgvSatislar.Columns["total_price"].DefaultCellStyle.Format = "N2";
            }
            if (dgvSatislar.Columns["sale_date"] != null)
            {
                dgvSatislar.Columns["sale_date"].HeaderText = "Satış Tarihi";
                dgvSatislar.Columns["sale_date"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            }
            string[] gizlenecekler = { "product_id", "category_name", "customer_id"};
            foreach (string kolon in gizlenecekler)
            {
                if (dgvSatislar.Columns[kolon] != null)
                    dgvSatislar.Columns[kolon].Visible = false;
            }
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtAdet.Text.Trim(), out int adet) || adet <= 0)
            {
                MessageBox.Show("Geçerli bir adet gir.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                using (SqlCommand cmd = new SqlCommand("sp_insert_Table_Sales", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@product_id", SqlDbType.Int).Value = Convert.ToInt32(cmbUrun.SelectedValue);
                    cmd.Parameters.Add("@customer_id", SqlDbType.Int).Value = Convert.ToInt32(cmbMusteri.SelectedValue);
                    cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = adet;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                txtAdet.Clear();
                SatislariListele();
                MessageBox.Show("Satış eklendi ve stok güncellendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
        private decimal seciliBirimFiyat = 0;

        private void cmbUrun_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbUrun.SelectedItem is DataRowView row && row.Row.Table.Columns.Contains("unit_price"))
            {
                seciliBirimFiyat = Convert.ToDecimal(row["unit_price"]);
            }
            HesaplaFiyat();
        }

        private void txtAdet_TextChanged(object sender, EventArgs e)
        {
            HesaplaFiyat();
        }

        private void HesaplaFiyat()
        {
            int adet = int.TryParse(txtAdet.Text.Trim(), out int parsed) && parsed > 0 ? parsed : 0;
            decimal toplam = seciliBirimFiyat * adet;
            lblFiyatOzet.Text = $"Birim Fiyat: {seciliBirimFiyat:N2} ₺ | Toplam: {toplam:N2} ₺";
        }
        private void dgvSatislar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvSatislar.Rows[e.RowIndex];
            _seciliSaleId = Convert.ToInt32(row.Cells["sale_id"].Value);
            cmbUrun.SelectedValue = Convert.ToInt32(row.Cells["product_id"].Value);
            cmbMusteri.SelectedValue = Convert.ToInt32(row.Cells["customer_id"].Value);
            txtAdet.Text = row.Cells["quantity"].Value.ToString();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliSaleId == 0)
            {
                MessageBox.Show("Önce tablodan bir satış seç.");
                return;
            }

            if (!int.TryParse(txtAdet.Text.Trim(), out int adet) || adet <= 0)
            {
                MessageBox.Show("Geçerli bir adet gir.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                using (SqlCommand cmd = new SqlCommand("sp_update_Table_Sales", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@sale_id", SqlDbType.Int).Value = _seciliSaleId;
                    cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = adet;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                SatislariListele();
                MessageBox.Show("Satış güncellendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliSaleId == 0)
            {
                MessageBox.Show("Önce tablodan bir satış seç.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                using (SqlCommand cmd = new SqlCommand("sp_delete_Table_Sales", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@sale_id", SqlDbType.Int).Value = _seciliSaleId;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                _seciliSaleId = 0;
                txtAdet.Clear();
                SatislariListele();
                MessageBox.Show("Satış silindi ve stok iade edildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void dgvSatislar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLİstele_Click(object sender, EventArgs e)
        {

        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}