using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ECZANEVERİTABANIYÖNETİMSİSTEMİ
{
    public partial class Form1 : Form
    {// Database Bağlantısı
        SqlConnection con = new SqlConnection(@"Server=DESKTOP-3B393TC;Database=EczaneDB;Trusted_Connection=True;");
        SqlDataAdapter da;
        DataTable dt;

        // Tab kontrol
        TabControl tabControl1;
        TabPage tabIlaclar, tabKategoriler, tabTedarikciler, tabMusteriler, tabSatis;

        // İlaçlar Kontrolleri
        DataGridView dgvIlaclar;
        TextBox txtIlacAdi;
        NumericUpDown numericFiyat, numericStok;
        ComboBox comboKategori, comboTedarikci;
        Button btnIlacEkle, btnIlacGuncelle, btnIlacSil;

        // Kategoriler Kontrolleri
        DataGridView dgvKategoriler;
        TextBox txtKategoriAdi;
        Button btnKategoriEkle, btnKategoriGuncelle, btnKategoriSil;

        // Tedarikçiler Kontrolleri
        DataGridView dgvTedarikciler;
        TextBox txtTedarikciAdi, txtTedarikciTel;
        Button btnTedarikciEkle, btnTedarikciGuncelle, btnTedarikciSil;

        // Müşteriler Kontrolleri
        DataGridView dgvMusteriler;
        TextBox txtMusteriAdi, txtMusteriTel;
        Button btnMusteriEkle, btnMusteriGuncelle, btnMusteriSil;

        // Satış Kontrolleri
        ComboBox comboSatIlac, comboSatMusteri;
        NumericUpDown numericSatAdet;
        Button btnSatisEkle;
        public Form1()
        {
            this.Text = "Eczane Otomasyon Sistemi";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            TabControlSetup();
            InitializeControls();
            ListeleTumTablolar();
            DoldurComboBoxlar();
        }
        // -----------------------------
        // TAB CONTROL OLUŞTUR
        // -----------------------------
        private void TabControlSetup()
        {
            tabControl1 = new TabControl() { Dock = DockStyle.Fill };
            tabIlaclar = new TabPage("İlaçlar");
            tabKategoriler = new TabPage("Kategoriler");
            tabTedarikciler = new TabPage("Tedarikçiler");
            tabMusteriler = new TabPage("Müşteriler");
            tabSatis = new TabPage("Satış");

            tabControl1.TabPages.AddRange(new TabPage[] { tabIlaclar, tabKategoriler, tabTedarikciler, tabMusteriler, tabSatis });
            this.Controls.Add(tabControl1);
        }

        private void SetPlaceholder(TextBox tb, string placeholder)
        {
            tb.Text = placeholder;
            tb.ForeColor = Color.Gray;
            tb.GotFocus += (s, e) => { if (tb.Text == placeholder) { tb.Text = ""; tb.ForeColor = Color.Black; } };
            tb.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(tb.Text)) { tb.Text = placeholder; tb.ForeColor = Color.Gray; } };
        }

        private void InitializeControls()
        {
            // ---------- İlaçlar Arayüzü ----------
            dgvIlaclar = new DataGridView() { Location = new Point(10, 10), Size = new Size(1100, 250), ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            txtIlacAdi = new TextBox() { Location = new Point(10, 270), Width = 200 }; SetPlaceholder(txtIlacAdi, "İlaç Adı");
            numericFiyat = new NumericUpDown() { Location = new Point(220, 270), Width = 100, DecimalPlaces = 2, Maximum = 10000 };
            numericStok = new NumericUpDown() { Location = new Point(330, 270), Width = 100, Maximum = 10000 };
            comboKategori = new ComboBox() { Location = new Point(440, 270), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            comboTedarikci = new ComboBox() { Location = new Point(600, 270), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            btnIlacEkle = new Button() { Text = "Ekle", Location = new Point(760, 270), Width = 80 };
            btnIlacGuncelle = new Button() { Text = "Güncelle", Location = new Point(850, 270), Width = 80 };
            btnIlacSil = new Button() { Text = "Sil", Location = new Point(940, 270), Width = 80 };
            tabIlaclar.Controls.AddRange(new Control[] { dgvIlaclar, txtIlacAdi, numericFiyat, numericStok, comboKategori, comboTedarikci, btnIlacEkle, btnIlacGuncelle, btnIlacSil });

            btnIlacEkle.Click += BtnIlacEkle_Click;
            btnIlacGuncelle.Click += BtnIlacGuncelle_Click;
            btnIlacSil.Click += BtnIlacSil_Click;

            // ---------- Kategoriler Arayüzü ----------
            dgvKategoriler = new DataGridView() { Location = new Point(10, 10), Size = new Size(1100, 250), ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            txtKategoriAdi = new TextBox() { Location = new Point(10, 270), Width = 200 }; SetPlaceholder(txtKategoriAdi, "Kategori Adı");
            btnKategoriEkle = new Button() { Text = "Ekle", Location = new Point(220, 270), Width = 80 };
            btnKategoriGuncelle = new Button() { Text = "Güncelle", Location = new Point(310, 270), Width = 80 };
            btnKategoriSil = new Button() { Text = "Sil", Location = new Point(400, 270), Width = 80 };
            tabKategoriler.Controls.AddRange(new Control[] { dgvKategoriler, txtKategoriAdi, btnKategoriEkle, btnKategoriGuncelle, btnKategoriSil });

            btnKategoriEkle.Click += BtnKategoriEkle_Click;
            btnKategoriGuncelle.Click += BtnKategoriGuncelle_Click;
            btnKategoriSil.Click += BtnKategoriSil_Click;

            // ---------- Tedarikçiler Arayüzü ----------
            dgvTedarikciler = new DataGridView() { Location = new Point(10, 10), Size = new Size(1100, 250), ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            txtTedarikciAdi = new TextBox() { Location = new Point(10, 270), Width = 200 }; SetPlaceholder(txtTedarikciAdi, "Firma Adı");
            txtTedarikciTel = new TextBox() { Location = new Point(220, 270), Width = 150 }; SetPlaceholder(txtTedarikciTel, "Telefon");
            btnTedarikciEkle = new Button() { Text = "Ekle", Location = new Point(380, 270), Width = 80 };
            btnTedarikciGuncelle = new Button() { Text = "Güncelle", Location = new Point(470, 270), Width = 80 };
            btnTedarikciSil = new Button() { Text = "Sil", Location = new Point(560, 270), Width = 80 };
            tabTedarikciler.Controls.AddRange(new Control[] { dgvTedarikciler, txtTedarikciAdi, txtTedarikciTel, btnTedarikciEkle, btnTedarikciGuncelle, btnTedarikciSil });

            btnTedarikciEkle.Click += BtnTedarikciEkle_Click;
            btnTedarikciGuncelle.Click += BtnTedarikciGuncelle_Click;
            btnTedarikciSil.Click += BtnTedarikciSil_Click;

            // ---------- Müşteriler Arayüzü ----------
            dgvMusteriler = new DataGridView() { Location = new Point(10, 10), Size = new Size(1100, 250), ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            txtMusteriAdi = new TextBox() { Location = new Point(10, 270), Width = 200 }; SetPlaceholder(txtMusteriAdi, "Ad Soyad");
            txtMusteriTel = new TextBox() { Location = new Point(220, 270), Width = 150 }; SetPlaceholder(txtMusteriTel, "Telefon");
            btnMusteriEkle = new Button() { Text = "Ekle", Location = new Point(380, 270), Width = 80 };
            btnMusteriGuncelle = new Button() { Text = "Güncelle", Location = new Point(470, 270), Width = 80 };
            btnMusteriSil = new Button() { Text = "Sil", Location = new Point(560, 270), Width = 80 };
            tabMusteriler.Controls.AddRange(new Control[] { dgvMusteriler, txtMusteriAdi, txtMusteriTel, btnMusteriEkle, btnMusteriGuncelle, btnMusteriSil });

            btnMusteriEkle.Click += BtnMusteriEkle_Click;
            btnMusteriGuncelle.Click += BtnMusteriGuncelle_Click;
            btnMusteriSil.Click += BtnMusteriSil_Click;

            // ---------- Satış Arayüzü ----------
            comboSatIlac = new ComboBox() { Location = new Point(10, 10), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            comboSatMusteri = new ComboBox() { Location = new Point(220, 10), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            numericSatAdet = new NumericUpDown() { Location = new Point(430, 10), Width = 100, Minimum = 1, Maximum = 1000 };
            btnSatisEkle = new Button() { Text = "Satış Yap", Location = new Point(540, 10), Width = 120 };
            tabSatis.Controls.AddRange(new Control[] { comboSatIlac, comboSatMusteri, numericSatAdet, btnSatisEkle });

            btnSatisEkle.Click += BtnSatisEkle_Click;
        }

        // ---------- LİSTELEME METOTLARI ----------
        private void ListeleIlaclar() { dt = new DataTable(); da = new SqlDataAdapter("EXEC sp_IlacListele", con); da.Fill(dt); dgvIlaclar.DataSource = dt; }
        private void ListeleKategoriler() { dt = new DataTable(); da = new SqlDataAdapter("EXEC sp_KategoriListele", con); da.Fill(dt); dgvKategoriler.DataSource = dt; }
        private void ListeleTedarikciler() { dt = new DataTable(); da = new SqlDataAdapter("EXEC sp_TedarikciListele", con); da.Fill(dt); dgvTedarikciler.DataSource = dt; }
        private void ListeleMusteriler() { dt = new DataTable(); da = new SqlDataAdapter("EXEC sp_MusteriListele", con); da.Fill(dt); dgvMusteriler.DataSource = dt; }
        private void ListeleTumTablolar() { ListeleIlaclar(); ListeleKategoriler(); ListeleTedarikciler(); ListeleMusteriler(); }

        private void DoldurComboBoxlar()
        {
            DataTable dtK = new DataTable(); new SqlDataAdapter("EXEC sp_KategoriListele", con).Fill(dtK);
            comboKategori.DataSource = dtK; comboKategori.DisplayMember = "KategoriAdi"; comboKategori.ValueMember = "KategoriID";

            DataTable dtT = new DataTable(); new SqlDataAdapter("EXEC sp_TedarikciListele", con).Fill(dtT);
            comboTedarikci.DataSource = dtT; comboTedarikci.DisplayMember = "FirmaAdi"; comboTedarikci.ValueMember = "TedarikciID";

            DataTable dtI = new DataTable(); new SqlDataAdapter("EXEC sp_IlacListele", con).Fill(dtI);
            comboSatIlac.DataSource = dtI; comboSatIlac.DisplayMember = "IlacAdi"; comboSatIlac.ValueMember = "IlacID";

            DataTable dtM = new DataTable(); new SqlDataAdapter("EXEC sp_MusteriListele", con).Fill(dtM);
            comboSatMusteri.DataSource = dtM; comboSatMusteri.DisplayMember = "AdSoyad"; comboSatMusteri.ValueMember = "MusteriID";
        }

        // ---------- BUTON OLAYLARI (CRUD) ----------

        // İLAÇ İŞLEMLERİ
        private void BtnIlacEkle_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("EXEC sp_IlacEkle @IlacAdi,@Fiyat,@Stok,@KategoriID,@TedarikciID", con);
            cmd.Parameters.AddWithValue("@IlacAdi", txtIlacAdi.Text);
            cmd.Parameters.AddWithValue("@Fiyat", numericFiyat.Value);
            cmd.Parameters.AddWithValue("@Stok", (int)numericStok.Value);
            cmd.Parameters.AddWithValue("@KategoriID", comboKategori.SelectedValue);
            cmd.Parameters.AddWithValue("@TedarikciID", comboTedarikci.SelectedValue);
            con.Open(); cmd.ExecuteNonQuery(); con.Close();
            ListeleIlaclar(); DoldurComboBoxlar(); MessageBox.Show("İlaç eklendi!");
        }

        private void BtnIlacGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvIlaclar.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvIlaclar.CurrentRow.Cells["IlacID"].Value);
            SqlCommand cmd = new SqlCommand("EXEC sp_IlacGuncelle @IlacID, @Fiyat, @Stok", con);
            cmd.Parameters.AddWithValue("@IlacID", id);
            cmd.Parameters.AddWithValue("@Fiyat", numericFiyat.Value);
            cmd.Parameters.AddWithValue("@Stok", (int)numericStok.Value);
            con.Open(); cmd.ExecuteNonQuery(); con.Close();
            ListeleIlaclar(); MessageBox.Show("İlaç güncellendi!");
        }

        private void BtnIlacSil_Click(object sender, EventArgs e)
        {
            if (dgvIlaclar.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvIlaclar.CurrentRow.Cells["IlacID"].Value);
            SqlCommand cmd = new SqlCommand("EXEC sp_IlacSil @IlacID", con);
            cmd.Parameters.AddWithValue("@IlacID", id);
            con.Open(); cmd.ExecuteNonQuery(); con.Close();
            ListeleIlaclar(); DoldurComboBoxlar(); MessageBox.Show("İlaç silindi!");
        }

        // KATEGORİ İŞLEMLERİ
        private void BtnKategoriEkle_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("EXEC sp_KategoriEkle @KategoriAdi", con);
            cmd.Parameters.AddWithValue("@KategoriAdi", txtKategoriAdi.Text);
            con.Open(); cmd.ExecuteNonQuery(); con.Close();
            ListeleKategoriler(); DoldurComboBoxlar(); MessageBox.Show("Kategori eklendi!");
        }

        private void BtnKategoriGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvKategoriler.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvKategoriler.CurrentRow.Cells["KategoriID"].Value);
            SqlCommand cmd = new SqlCommand("EXEC sp_KategoriGuncelle @ID, @Ad", con);
            cmd.Parameters.AddWithValue("@ID", id); cmd.Parameters.AddWithValue("@Ad", txtKategoriAdi.Text);
            con.Open(); cmd.ExecuteNonQuery(); con.Close();
            ListeleKategoriler(); DoldurComboBoxlar(); MessageBox.Show("Kategori güncellendi!");
        }

        private void BtnKategoriSil_Click(object sender, EventArgs e)
        {
            if (dgvKategoriler.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvKategoriler.CurrentRow.Cells["KategoriID"].Value);
            SqlCommand cmd = new SqlCommand("EXEC sp_KategoriSil @ID", con);
            cmd.Parameters.AddWithValue("@ID", id);
            con.Open(); cmd.ExecuteNonQuery(); con.Close();
            ListeleKategoriler(); DoldurComboBoxlar(); MessageBox.Show("Kategori silindi!");
        }

        // TEDARİKÇİ İŞLEMLERİ
        private void BtnTedarikciEkle_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("EXEC sp_TedarikciEkle @FirmaAdi, @Telefon", con);
            cmd.Parameters.AddWithValue("@FirmaAdi", txtTedarikciAdi.Text); cmd.Parameters.AddWithValue("@Telefon", txtTedarikciTel.Text);
            con.Open(); cmd.ExecuteNonQuery(); con.Close();
            ListeleTedarikciler(); DoldurComboBoxlar(); MessageBox.Show("Tedarikçi eklendi!");
        }

        private void BtnTedarikciGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvTedarikciler.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvTedarikciler.CurrentRow.Cells["TedarikciID"].Value);
            SqlCommand cmd = new SqlCommand("EXEC sp_TedarikciGuncelle @TedarikciID, @FirmaAdi, @Telefon", con);
            cmd.Parameters.AddWithValue("@TedarikciID", id); cmd.Parameters.AddWithValue("@FirmaAdi", txtTedarikciAdi.Text); cmd.Parameters.AddWithValue("@Telefon", txtTedarikciTel.Text);
            con.Open(); cmd.ExecuteNonQuery(); con.Close();
            ListeleTedarikciler(); MessageBox.Show("Tedarikçi güncellendi!");
        }

        private void BtnTedarikciSil_Click(object sender, EventArgs e)
        {
            if (dgvTedarikciler.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvTedarikciler.CurrentRow.Cells["TedarikciID"].Value);
            SqlCommand cmd = new SqlCommand("EXEC sp_TedarikciSil @TedarikciID", con);
            cmd.Parameters.AddWithValue("@TedarikciID", id);
            con.Open(); cmd.ExecuteNonQuery(); con.Close();
            ListeleTedarikciler(); DoldurComboBoxlar(); MessageBox.Show("Tedarikçi silindi!");
        }

        // MÜŞTERİ İŞLEMLERİ
        private void BtnMusteriEkle_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("EXEC sp_MusteriEkle @AdSoyad, @Telefon", con);
            cmd.Parameters.AddWithValue("@AdSoyad", txtMusteriAdi.Text); cmd.Parameters.AddWithValue("@Telefon", txtMusteriTel.Text);
            con.Open(); cmd.ExecuteNonQuery(); con.Close();
            ListeleMusteriler(); DoldurComboBoxlar(); MessageBox.Show("Müşteri eklendi!");
        }

        private void BtnMusteriGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvMusteriler.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvMusteriler.CurrentRow.Cells["MusteriID"].Value);
            SqlCommand cmd = new SqlCommand("EXEC sp_MusteriGuncelle @MusteriID, @AdSoyad, @Telefon", con);
            cmd.Parameters.AddWithValue("@MusteriID", id); cmd.Parameters.AddWithValue("@AdSoyad", txtMusteriAdi.Text); cmd.Parameters.AddWithValue("@Telefon", txtMusteriTel.Text);
            con.Open(); cmd.ExecuteNonQuery(); con.Close();
            ListeleMusteriler(); MessageBox.Show("Müşteri güncellendi!");
        }

        private void BtnMusteriSil_Click(object sender, EventArgs e)
        {
            if (dgvMusteriler.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvMusteriler.CurrentRow.Cells["MusteriID"].Value);
            SqlCommand cmd = new SqlCommand("EXEC sp_MusteriSil @MusteriID", con);
            cmd.Parameters.AddWithValue("@MusteriID", id);
            con.Open(); cmd.ExecuteNonQuery(); con.Close();
            ListeleMusteriler(); DoldurComboBoxlar(); MessageBox.Show("Müşteri silindi!");
        }

        // SATIŞ İŞLEMİ (Trigger Tetikleme)
        private void BtnSatisEkle_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Satislar (IlacID, MusteriID, Adet) VALUES (@IlacID, @MusteriID, @Adet)", con);
                cmd.Parameters.AddWithValue("@IlacID", comboSatIlac.SelectedValue);
                cmd.Parameters.AddWithValue("@MusteriID", comboSatMusteri.SelectedValue);
                cmd.Parameters.AddWithValue("@Adet", (int)numericSatAdet.Value);
                con.Open(); cmd.ExecuteNonQuery(); con.Close();
                ListeleIlaclar(); MessageBox.Show("Satış yapıldı! Stok düşürüldü.");
            }
            catch (Exception ex) { con.Close(); MessageBox.Show("Hata: " + ex.Message); }
        }
    }
}
        
    
    
