using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SinavSonucSistemi.Database;
using SinavSonucSistemi.Models;

namespace SinavSonucSistemi.Forms
{
    public class OgretmenForm : Form
    {
        private TabControl tabControl;
        private TabPage tabOgrenciler;
        private TabPage tabNotlar;
        private TabPage tabRapor;

        // Öğrenci Yönetimi kontrolleri
        private DataGridView dgvOgrenciler;
        private TextBox txtAraOgrenci;
        private Button btnAraOgrenci;
        private TextBox txtAd, txtSoyad, txtNumara, txtSinif, txtEmail;
        private Button btnOgrenciEkle, btnOgrenciGuncelle, btnOgrenciSil, btnOgrenciTemizle;

        // Not Yönetimi kontrolleri
        private DataGridView dgvNotlar;
        private TextBox txtAraNotOgrenci;
        private ComboBox cmbOgrenci, cmbDers;
        private TextBox txtVize, txtFinal;
        private Label lblOrtalama, lblHarfNotu, lblDurum;
        private Button btnNotEkle, btnNotGuncelle, btnNotSil, btnNotTemizle;

        // Bütünleme kontrolleri
        private DataGridView dgvButunleme;
        private TextBox txtAraButunleme;
        private ComboBox cmbButunlemeDers;
        private TextBox txtButunlemeNotu;
        private Label lblButunlemeOrtalama, lblButunlemeHarf, lblButunlemeSonDurum;
        private Button btnButunlemeKaydet, btnButunlemeTemizle;
        private int seciliButunlemeNotID = -1;

        // Rapor kontrolleri
        private DataGridView dgvRapor;
        private ComboBox cmbRaporDers;
        private Button btnRaporGoster;

        // Panel ve header
        private Panel pnlHeader;
        private Label lblHosgeldin;


        private int seciliOgrenciID = -1;
        private int seciliNotID = -1;

        public OgretmenForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Size = new Size(1200, 780);
            this.Text = "Sınav Sonuç Sistemi - Öğretmen Paneli";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Header
            pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 55;
            pnlHeader.BackColor = Color.FromArgb(30, 80, 162);

            lblHosgeldin = new Label();
            lblHosgeldin.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblHosgeldin.ForeColor = Color.White;
            lblHosgeldin.Dock = DockStyle.Fill;
            lblHosgeldin.TextAlign = ContentAlignment.MiddleLeft;
            lblHosgeldin.Padding = new Padding(20, 0, 0, 0);

            var btnCikis = new Button();
            btnCikis.Text = "Çıkış Yap";
            btnCikis.Dock = DockStyle.Right;
            btnCikis.Width = 110;
            btnCikis.BackColor = Color.FromArgb(200, 50, 50);
            btnCikis.ForeColor = Color.White;
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.Font = new Font("Segoe UI", 9);
            btnCikis.Cursor = Cursors.Hand;
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.Click += BtnCikis_Click;

            pnlHeader.Controls.Add(lblHosgeldin);
            pnlHeader.Controls.Add(btnCikis);

            // TabControl — 3 tab
            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI", 10);
            tabControl.Padding = new Point(15, 5);

            tabOgrenciler = new TabPage("  👥 Öğrenci Yönetimi  ");
            tabNotlar = new TabPage("  📝 Not & Bütünleme Yönetimi  ");
            tabRapor = new TabPage("  📊 Başarı Raporu  ");

            tabControl.TabPages.AddRange(new TabPage[] { tabOgrenciler, tabNotlar, tabRapor });

            this.Controls.Add(tabControl);
            this.Controls.Add(pnlHeader);

            this.ResumeLayout(false);
        }

        private void LoadData()
        {
            BuildOgrenciTab();
            BuildNotTab();
            BuildRaporTab();

            if (GirisForm.AktifKullanici != null)
                lblHosgeldin.Text = $"👩‍🏫  Hoş Geldiniz, {GirisForm.AktifKullanici.AdSoyad}  |  Öğretmen Paneli";

            LoadOgrenciler();
            LoadComboBoxes();
            LoadNotlar();
            LoadRaporDersler();
            LoadButunlemeListesi();
        }

        private void BtnCikis_Click(object sender, EventArgs e)
        {
            new GirisForm().Show();
            this.Hide();
        }

        // ─────────────────────────────────────────────
        // ÖĞRENCİ YÖNETİMİ TAB
        // ─────────────────────────────────────────────
        private void BuildOgrenciTab()
        {
            var pnlSol = new Panel { Dock = DockStyle.Left, Width = 320, AutoScroll = true };
            var pnlSag = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            var lblAra = new Label { Text = "🔍 Öğrenci Ara (Ad / Soyad / Numara)", Top = 10, Left = 10, Width = 290, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtAraOgrenci = new TextBox { Top = 32, Left = 10, Width = 205, Height = 30, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            txtAraOgrenci.TextChanged += TxtAraOgrenci_TextChanged;
            btnAraOgrenci = new Button { Text = "Ara", Top = 30, Left = 220, Width = 80, Height = 32, BackColor = Color.FromArgb(30, 80, 162), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9), Cursor = Cursors.Hand };
            btnAraOgrenci.FlatAppearance.BorderSize = 0;
            btnAraOgrenci.Click += BtnAraOgrenci_Click;

            int y = 80;
            var fields = new[] { "Ad *", "Soyad *", "Numara *", "Sınıf", "E-posta" };
            var controls = new TextBox[5];
            for (int i = 0; i < fields.Length; i++)
            {
                var lbl = new Label { Text = fields[i], Top = y, Left = 10, Width = 290, Height = 18, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(60, 70, 90) };
                controls[i] = new TextBox { Top = y + 20, Left = 10, Width = 290, Height = 28, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
                pnlSol.Controls.Add(lbl);
                pnlSol.Controls.Add(controls[i]);
                y += 58;
            }
            txtAd = controls[0]; txtSoyad = controls[1]; txtNumara = controls[2]; txtSinif = controls[3]; txtEmail = controls[4];

            btnOgrenciEkle = CreateButton("➕ Ekle", Color.FromArgb(40, 167, 69), y + 5, 10, 135);
            btnOgrenciGuncelle = CreateButton("✏ Güncelle", Color.FromArgb(255, 140, 0), y + 5, 155, 135);
            btnOgrenciSil = CreateButton("🗑 Sil", Color.FromArgb(220, 53, 69), y + 45, 10, 135);
            btnOgrenciTemizle = CreateButton("↺ Temizle", Color.FromArgb(108, 117, 125), y + 45, 155, 135);

            btnOgrenciEkle.Click += BtnOgrenciEkle_Click;
            btnOgrenciGuncelle.Click += BtnOgrenciGuncelle_Click;
            btnOgrenciSil.Click += BtnOgrenciSil_Click;
            btnOgrenciTemizle.Click += BtnOgrenciTemizle_Click;

            pnlSol.Controls.AddRange(new Control[] { lblAra, txtAraOgrenci, btnAraOgrenci, btnOgrenciEkle, btnOgrenciGuncelle, btnOgrenciSil, btnOgrenciTemizle });

            dgvOgrenciler = CreateDataGridView();
            dgvOgrenciler.CellClick += DgvOgrenciler_CellClick;
            pnlSag.Controls.Add(dgvOgrenciler);

            tabOgrenciler.Controls.Add(pnlSag);
            tabOgrenciler.Controls.Add(pnlSol);
        }

        // ─────────────────────────────────────────────
        // NOT & BÜTÜNLEME TAB
        // ─────────────────────────────────────────────
        private void BuildNotTab()
        {
            // Scroll'lu tek panel — tüm sol içerik buraya gidiyor
            var pnlSol = new Panel { Dock = DockStyle.Left, Width = 372, AutoScroll = true };

            // Not formu kontrollerini geçici panele al, sonra pnlSol'a taşı
            var pnlNotFormu = new Panel { Width = 355, Height = 450, Location = new System.Drawing.Point(0, 0) };
            // Bütünleme formu kontrollerini not formunun hemen altına koy
            var pnlButFormu = new Panel { Width = 355, Height = 420, Location = new System.Drawing.Point(0, 450) };

            BuildNotFormu(pnlNotFormu);
            BuildButunlemeFormu(pnlButFormu);

            pnlSol.Controls.Add(pnlNotFormu);
            pnlSol.Controls.Add(pnlButFormu);

            var pnlSag = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6) };

            var pnlNotGrid = new Panel { Dock = DockStyle.Top, Height = 300 };
            var lblNotGrid = new Label
            {
                Text = "📝 Not Listesi",
                Dock = DockStyle.Top,
                Height = 24,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 162),
                Padding = new Padding(2, 4, 0, 0)
            };
            dgvNotlar = CreateDataGridView();
            dgvNotlar.CellClick += DgvNotlar_CellClick;
            pnlNotGrid.Controls.Add(dgvNotlar);
            pnlNotGrid.Controls.Add(lblNotGrid);

            var pnlButGrid = new Panel { Dock = DockStyle.Fill };
            var lblButGrid = new Label
            {
                Text = "📋 Bütünleme Listesi  (Final'den 'KALDI' olanlar)",
                Dock = DockStyle.Top,
                Height = 24,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 162),
                Padding = new Padding(2, 4, 0, 0)
            };
            dgvButunleme = CreateDataGridView();
            dgvButunleme.CellClick += DgvButunleme_CellClick;
            pnlButGrid.Controls.Add(dgvButunleme);
            pnlButGrid.Controls.Add(lblButGrid);

            pnlSag.Controls.Add(pnlButGrid);
            pnlSag.Controls.Add(pnlNotGrid);

            tabNotlar.Controls.Add(pnlSag);
            tabNotlar.Controls.Add(pnlSol);
        }

        // ── Sol üst: Not Girişi formu ────────────────────────────────
        private void BuildNotFormu(Panel panel)
        {
            int p = 10;

            var lblNotBaslik = new Label
            {
                Text = "📝 Not Girişi",
                Left = p,
                Top = 18,
                Width = 330,
                Height = 22,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 162)
            };

            var lblAra = new Label { Text = "🔍 Öğrenci Ara (Ad / Numara)", Left = p, Top = 45, Width = 330, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtAraNotOgrenci = new TextBox { Left = p, Top = 63, Width = 330, Height = 28, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            txtAraNotOgrenci.TextChanged += TxtAraNotOgrenci_TextChanged;

            var lblOgr = new Label { Text = "Öğrenci *", Left = p, Top = 100, Width = 330, Height = 18, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(60, 70, 90) };
            cmbOgrenci = new ComboBox { Left = p, Top = 120, Width = 330, Height = 30, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            var lblDrs = new Label { Text = "Ders *", Left = p, Top = 158, Width = 330, Height = 18, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(60, 70, 90) };
            cmbDers = new ComboBox { Left = p, Top = 178, Width = 330, Height = 30, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            var lblVize = new Label { Text = "Vize Notu (0-100) *", Left = p, Top = 216, Width = 160, Height = 18, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(60, 70, 90) };
            txtVize = new TextBox { Left = p, Top = 236, Width = 160, Height = 28, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };

            var lblFinal = new Label { Text = "Final Notu (0-100) *", Left = p + 170, Top = 216, Width = 160, Height = 18, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(60, 70, 90) };
            txtFinal = new TextBox { Left = p + 170, Top = 236, Width = 160, Height = 28, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };

            var pnlSonuc = new Panel { Left = p, Top = 273, Width = 330, Height = 65, BackColor = Color.FromArgb(235, 245, 255) };
            pnlSonuc.Paint += PnlSonuc_Paint;
            lblOrtalama = new Label { Top = 5, Left = 5, Width = 315, Height = 20, Font = new Font("Segoe UI", 9), Text = "Ortalama: -" };
            lblHarfNotu = new Label { Top = 22, Left = 5, Width = 155, Height = 20, Font = new Font("Segoe UI", 9, FontStyle.Bold), Text = "Harf Notu: -" };
            lblDurum = new Label { Top = 22, Left = 165, Width = 155, Height = 20, Font = new Font("Segoe UI", 9, FontStyle.Bold), Text = "Durum: -" };
            pnlSonuc.Controls.AddRange(new Control[] { lblOrtalama, lblHarfNotu, lblDurum });

            txtVize.TextChanged += HesaplaOnizleme;
            txtFinal.TextChanged += HesaplaOnizleme;

            int yBtn = 350;
            btnNotEkle = CreateButton("➕ Not Ekle", Color.FromArgb(40, 167, 69), yBtn, p, 160);
            btnNotGuncelle = CreateButton("✏ Güncelle", Color.FromArgb(255, 140, 0), yBtn, p + 170, 160);
            btnNotSil = CreateButton("🗑 Sil", Color.FromArgb(220, 53, 69), yBtn + 42, p, 160);
            btnNotTemizle = CreateButton("↺ Temizle", Color.FromArgb(108, 117, 125), yBtn + 42, p + 170, 160);

            btnNotEkle.Click += BtnNotEkle_Click;
            btnNotGuncelle.Click += BtnNotGuncelle_Click;
            btnNotSil.Click += BtnNotSil_Click;
            btnNotTemizle.Click += BtnNotTemizle_Click;

            panel.Controls.AddRange(new Control[]
            {
                lblNotBaslik, lblAra, txtAraNotOgrenci,
                lblOgr, cmbOgrenci, lblDrs, cmbDers,
                lblVize, txtVize, lblFinal, txtFinal,
                pnlSonuc,
                btnNotEkle, btnNotGuncelle, btnNotSil, btnNotTemizle
            });
        }

        // ── Sol alt: Bütünleme Girişi formu ─────────────────────────
        private void BuildButunlemeFormu(Panel panel)
        {
            int p = 10;

            var lblButBaslik = new Label
            {
                Text = "📋 Bütünleme Sınavı",
                Left = p,
                Top = 8,
                Width = 330,
                Height = 22,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 162)
            };

            var pnlBilgi = new Panel { Left = p, Top = 34, Width = 330, Height = 40, BackColor = Color.FromArgb(255, 243, 205) };
            pnlBilgi.Paint += PnlBilgi_Paint;
            var lblBilgi = new Label
            {
                Text = "ℹ️  Yalnızca Final sonrası 'KALDI' durumundaki öğrenciler bütünlemeye girebilir.",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 70, 0),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0)
            };
            pnlBilgi.Controls.Add(lblBilgi);

            var lblAraB = new Label { Text = "🔍 Öğrenci / Ders Ara", Left = p, Top = 82, Width = 330, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtAraButunleme = new TextBox { Left = p, Top = 100, Width = 330, Height = 28, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            txtAraButunleme.TextChanged += TxtAraButunleme_TextChanged;

            var lblDrsB = new Label { Text = "Ders Filtresi", Left = p, Top = 136, Width = 330, Height = 18, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(60, 70, 90) };
            cmbButunlemeDers = new ComboBox { Left = p, Top = 156, Width = 330, Height = 30, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbButunlemeDers.Items.Add("-- Tüm Dersler --");
            cmbButunlemeDers.SelectedIndex = 0;
            var dtDers = DatabaseHelper.ExecuteQuery("SELECT DersID, CONCAT(DersKodu,' - ',DersAdi) AS DersGoster FROM Dersler ORDER BY DersAdi");
            foreach (DataRow dr in dtDers.Rows)
                cmbButunlemeDers.Items.Add(new DersItem { DersID = Convert.ToInt32(dr["DersID"]), DersGoster = dr["DersGoster"].ToString() });
            cmbButunlemeDers.DisplayMember = "DersGoster";
            cmbButunlemeDers.SelectedIndexChanged += CmbButunlemeDers_SelectedIndexChanged;

            var lblNotB = new Label { Text = "Bütünleme Notu (0-100) *", Left = p, Top = 194, Width = 330, Height = 18, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(60, 70, 90) };
            txtButunlemeNotu = new TextBox { Left = p, Top = 214, Width = 330, Height = 28, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };

            var pnlOnizleme = new Panel { Left = p, Top = 250, Width = 330, Height = 70, BackColor = Color.FromArgb(235, 245, 255) };
            pnlOnizleme.Paint += PnlOnizleme_Paint;
            lblButunlemeOrtalama = new Label { Top = 5, Left = 5, Width = 315, Height = 18, Font = new Font("Segoe UI", 9), Text = "Yeni Ortalama: -" };
            lblButunlemeHarf = new Label { Top = 25, Left = 5, Width = 155, Height = 18, Font = new Font("Segoe UI", 9, FontStyle.Bold), Text = "Harf Notu: -" };
            lblButunlemeSonDurum = new Label { Top = 25, Left = 165, Width = 155, Height = 18, Font = new Font("Segoe UI", 9, FontStyle.Bold), Text = "Son Durum: -" };
            var lblAciklama = new Label { Top = 49, Left = 5, Width = 315, Height = 16, Font = new Font("Segoe UI", 7.5f, FontStyle.Italic), ForeColor = Color.Gray, Text = "Ortalama = (%40 Vize) + (%60 Bütünleme)" };
            pnlOnizleme.Controls.AddRange(new Control[] { lblButunlemeOrtalama, lblButunlemeHarf, lblButunlemeSonDurum, lblAciklama });

            txtButunlemeNotu.TextChanged += HesaplaButunlemeOnizleme;

            int yBtnB = 328;
            btnButunlemeKaydet = CreateButton("💾 Kaydet", Color.FromArgb(30, 80, 162), yBtnB, p, 160);
            btnButunlemeTemizle = CreateButton("↺ Temizle", Color.FromArgb(108, 117, 125), yBtnB, p + 170, 160);
            btnButunlemeKaydet.Click += BtnButunlemeKaydet_Click;
            btnButunlemeTemizle.Click += BtnButunlemeTemizle_Click;

            panel.Controls.AddRange(new Control[]
            {
                lblButBaslik, pnlBilgi,
                lblAraB, txtAraButunleme, lblDrsB, cmbButunlemeDers,
                lblNotB, txtButunlemeNotu, pnlOnizleme,
                btnButunlemeKaydet, btnButunlemeTemizle
            });
        }

        // ─────────────────────────────────────────────
        // RAPOR TAB
        // ─────────────────────────────────────────────
        private void BuildRaporTab()
        {
            var pnlUst = new Panel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(10, 10, 10, 0) };
            var lblDrs = new Label { Text = "Ders Seçin:", Left = 0, Top = 12, Width = 90, Height = 30, Font = new Font("Segoe UI", 10, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
            cmbRaporDers = new ComboBox { Left = 95, Top = 10, Width = 300, Height = 30, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            btnRaporGoster = CreateButton("📊 Raporu Göster", Color.FromArgb(30, 80, 162), 8, 410, 180);
            btnRaporGoster.Click += BtnRaporGoster_Click;
            var btnTumRapor = CreateButton("📋 Tüm Öğrenciler", Color.FromArgb(100, 100, 100), 8, 600, 180);
            btnTumRapor.Click += BtnTumRapor_Click;
            pnlUst.Controls.AddRange(new Control[] { lblDrs, cmbRaporDers, btnRaporGoster, btnTumRapor });

            dgvRapor = CreateDataGridView();
            tabRapor.Controls.Add(dgvRapor);
            tabRapor.Controls.Add(pnlUst);
        }

        // ─────────────────────────────────────────────
        // EVENT HANDLER'LAR
        // ─────────────────────────────────────────────
        private void TxtAraOgrenci_TextChanged(object sender, EventArgs e) => LoadOgrenciler(txtAraOgrenci.Text);
        private void BtnAraOgrenci_Click(object sender, EventArgs e) => LoadOgrenciler(txtAraOgrenci.Text);
        private void TxtAraNotOgrenci_TextChanged(object sender, EventArgs e) => LoadNotlar(txtAraNotOgrenci.Text);
        private void TxtAraButunleme_TextChanged(object sender, EventArgs e) => LoadButunlemeListesi(txtAraButunleme.Text);
        private void CmbButunlemeDers_SelectedIndexChanged(object sender, EventArgs e) => LoadButunlemeListesi(txtAraButunleme.Text);
        private void BtnOgrenciTemizle_Click(object sender, EventArgs e) => TemizleOgrenciForm();
        private void BtnNotTemizle_Click(object sender, EventArgs e) => TemizleNotForm();
        private void BtnButunlemeTemizle_Click(object sender, EventArgs e) => TemizleButunlemeForm();
        private void BtnRaporGoster_Click(object sender, EventArgs e) { if (cmbRaporDers.SelectedIndex >= 0) LoadRapor((int)cmbRaporDers.SelectedValue); }
        private void BtnTumRapor_Click(object sender, EventArgs e) => LoadRapor(-1);

        private void PnlSonuc_Paint(object sender, PaintEventArgs e)
        {
            var pnl = (Panel)sender;
            e.Graphics.DrawRectangle(new Pen(Color.FromArgb(180, 210, 255)), 0, 0, pnl.Width - 1, pnl.Height - 1);
        }
        private void PnlBilgi_Paint(object sender, PaintEventArgs e)
        {
            var pnl = (Panel)sender;
            e.Graphics.DrawRectangle(new Pen(Color.FromArgb(255, 193, 7)), 0, 0, pnl.Width - 1, pnl.Height - 1);
        }
        private void PnlOnizleme_Paint(object sender, PaintEventArgs e)
        {
            var pnl = (Panel)sender;
            e.Graphics.DrawRectangle(new Pen(Color.FromArgb(180, 210, 255)), 0, 0, pnl.Width - 1, pnl.Height - 1);
        }

        // ─────────────────────────────────────────────
        // VERİ YÜKLEME
        // ─────────────────────────────────────────────
        private void LoadOgrenciler(string ara = "")
        {
            string query = @"SELECT OgrenciID, Ad, Soyad, Numara, Sinif, Email FROM Ogrenciler
                             WHERE Ad LIKE @ara OR Soyad LIKE @ara OR Numara LIKE @ara
                             ORDER BY Soyad, Ad";
            var dt = DatabaseHelper.ExecuteQuery(query, new[] { new MySqlParameter("@ara", $"%{ara}%") });
            dgvOgrenciler.DataSource = dt;
            FormatColumns(dgvOgrenciler, new[] { "OgrenciID", "Ad", "Soyad", "Numara", "Sınıf", "E-posta" });
        }

        private void LoadComboBoxes()
        {
            var dtOgr = DatabaseHelper.ExecuteQuery(
                "SELECT OgrenciID, CONCAT(Ad,' ',Soyad,' (',Numara,')') AS TamAd FROM Ogrenciler ORDER BY Soyad");
            cmbOgrenci.DataSource = dtOgr;
            cmbOgrenci.DisplayMember = "TamAd";
            cmbOgrenci.ValueMember = "OgrenciID";

            var dtDers = DatabaseHelper.ExecuteQuery(
                "SELECT DersID, CONCAT(DersKodu,' - ',DersAdi) AS DersGoster FROM Dersler ORDER BY DersAdi");
            cmbDers.DataSource = dtDers;
            cmbDers.DisplayMember = "DersGoster";
            cmbDers.ValueMember = "DersID";
        }

        private void LoadNotlar(string ara = "")
        {
            string query = @"SELECT n.NotID, 
                                    CONCAT(o.Ad,' ',o.Soyad) AS OgrenciAdi, 
                                    o.Numara, d.DersAdi, 
                                    n.Vize, n.Final, n.Ortalama,      
                                    n.HarfNotu, n.Durum, n.SonDurum
                             FROM Notlar n
                             JOIN Ogrenciler o ON n.OgrenciID = o.OgrenciID
                             JOIN Dersler d    ON n.DersID    = d.DersID
                             WHERE o.Ad LIKE @ara OR o.Soyad LIKE @ara 
                                OR o.Numara LIKE @ara OR d.DersAdi LIKE @ara
                             ORDER BY o.Soyad, o.Ad";

            var dt = DatabaseHelper.ExecuteQuery(query, new[] { new MySqlParameter("@ara", $"%{ara}%") });
            dgvNotlar.DataSource = dt;
            FormatColumns(dgvNotlar, new[] { "NotID", "Öğrenci Adı", "Numara", "Ders", "Vize", "Final", "Ortalama", "Harf Notu", "Durum", "Son Durum" });

            foreach (DataGridViewRow row in dgvNotlar.Rows)
            {
                ColorDurumHucresi(row, 8, row.Cells[8].Value?.ToString());
                ColorDurumHucresi(row, 9, row.Cells[9].Value?.ToString());
            }
        }

        private void LoadButunlemeListesi(string ara = "")
        {
            string dersFilter = "";
            MySqlParameter dersParam = null;
            if (cmbButunlemeDers != null && cmbButunlemeDers.SelectedIndex > 0
                && cmbButunlemeDers.SelectedItem is DersItem di)
            {
                dersFilter = "AND n.DersID = @DersID";
                dersParam = new MySqlParameter("@DersID", di.DersID);
            }

            string query = $@"
                SELECT n.NotID,
                       CONCAT(o.Ad,' ',o.Soyad) AS 'Öğrenci',
                       o.Numara                  AS 'Numara',
                       d.DersAdi                 AS 'Ders',
                       n.Vize,
                       n.Final,
                       n.Butunleme               AS 'Bütünleme',
                       n.Ortalama,
                       n.HarfNotu                AS 'Harf Notu',
                       n.Durum                   AS 'Final Durumu',
                       n.SonDurum                AS 'Son Durum'
                FROM Notlar n
                JOIN Ogrenciler o ON n.OgrenciID = o.OgrenciID
                JOIN Dersler d    ON n.DersID    = d.DersID
                WHERE n.Durum = 'KALDI'
                  {dersFilter}
                  AND (o.Ad LIKE @ara OR o.Soyad LIKE @ara OR o.Numara LIKE @ara OR d.DersAdi LIKE @ara)
                ORDER BY n.SonDurum DESC, o.Soyad, o.Ad";

            var paramList = new System.Collections.Generic.List<MySqlParameter>
            {
                new MySqlParameter("@ara", $"%{ara}%")
            };
            if (dersParam != null) paramList.Add(dersParam);

            var dt = DatabaseHelper.ExecuteQuery(query, paramList.ToArray());
            dgvButunleme.DataSource = dt;

            foreach (DataGridViewRow row in dgvButunleme.Rows)
            {
                string sonDurum = row.Cells[10].Value?.ToString();
                if (sonDurum == "GEÇTİ")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(235, 255, 235);
                else if (sonDurum == "KALDI" || sonDurum == "TEKRAR")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);

                if (row.Cells["Bütünleme"].Value == DBNull.Value || row.Cells["Bütünleme"].Value == null)
                    row.Cells["Bütünleme"].Style.BackColor = Color.FromArgb(255, 255, 200);

                ColorDurumHucresiBySonDurum(row, "Son Durum");
            }
        }

        private void LoadRaporDersler()
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT DersID, CONCAT(DersKodu,' - ',DersAdi) AS DersGoster FROM Dersler ORDER BY DersAdi");
            cmbRaporDers.DataSource = dt;
            cmbRaporDers.DisplayMember = "DersGoster";
            cmbRaporDers.ValueMember = "DersID";
        }

        private void LoadRapor(int dersID)
        {
            string where = dersID > 0 ? "WHERE n.DersID = @DersID" : "";
            string query = $@"
                SELECT CONCAT(o.Ad,' ',o.Soyad) AS 'Öğrenci',
                       o.Numara AS 'Numara',
                       d.DersAdi AS 'Ders',
                       n.Vize, n.Final,
                       n.Butunleme AS 'Bütünleme',
                       n.Ortalama,
                       n.HarfNotu AS 'Harf Notu',
                       n.Durum    AS 'Final Durumu',
                       n.SonDurum AS 'Son Durum'
                FROM Notlar n
                JOIN Ogrenciler o ON n.OgrenciID = o.OgrenciID
                JOIN Dersler d    ON n.DersID    = d.DersID
                {where}
                ORDER BY n.Ortalama DESC";

            var p = dersID > 0 ? new[] { new MySqlParameter("@DersID", dersID) } : null;
            dgvRapor.DataSource = DatabaseHelper.ExecuteQuery(query, p);

            foreach (DataGridViewRow row in dgvRapor.Rows)
            {
                string sonDurum = row.Cells["Son Durum"].Value?.ToString();
                if (sonDurum == "GEÇTİ")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(235, 255, 235);
                else if (sonDurum == "KALDI" || sonDurum == "TEKRAR")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
            }
        }

        // ─────────────────────────────────────────────
        // CRUD İŞLEMLERİ
        // ─────────────────────────────────────────────
        private void BtnOgrenciEkle_Click(object sender, EventArgs e)
        {
            if (!ValidateOgrenci()) return;
            try
            {
                string q = "INSERT INTO Ogrenciler (Ad, Soyad, Numara, Sinif, Email) VALUES (@Ad,@Soyad,@Numara,@Sinif,@Email)";
                DatabaseHelper.ExecuteNonQuery(q, OgrenciParams());

                string qKul = @"INSERT INTO Kullanicilar (KullaniciAdi,Sifre,Rol,OgrenciID,AdSoyad)
                                SELECT @Numara,@Numara,'Ogrenci',OgrenciID,CONCAT(@Ad,' ',@Soyad)
                                FROM Ogrenciler WHERE Numara=@Numara";
                DatabaseHelper.ExecuteNonQuery(qKul, new[]
                {
                    new MySqlParameter("@Numara", txtNumara.Text.Trim()),
                    new MySqlParameter("@Ad",     txtAd.Text.Trim()),
                    new MySqlParameter("@Soyad",  txtSoyad.Text.Trim())
                });

                MessageBox.Show("✅ Öğrenci başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadOgrenciler(); LoadComboBoxes(); TemizleOgrenciForm();
            }
            catch (Exception ex) { MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnOgrenciGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliOgrenciID < 0) { MessageBox.Show("Lütfen güncellenecek öğrenciyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!ValidateOgrenci()) return;
            try
            {
                string q = "UPDATE Ogrenciler SET Ad=@Ad,Soyad=@Soyad,Numara=@Numara,Sinif=@Sinif,Email=@Email WHERE OgrenciID=@ID";
                var p = OgrenciParams();
                Array.Resize(ref p, p.Length + 1);
                p[p.Length - 1] = new MySqlParameter("@ID", seciliOgrenciID);
                DatabaseHelper.ExecuteNonQuery(q, p);
                MessageBox.Show("✅ Öğrenci güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadOgrenciler(); TemizleOgrenciForm();
            }
            catch (Exception ex) { MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnOgrenciSil_Click(object sender, EventArgs e)
        {
            if (seciliOgrenciID < 0) { MessageBox.Show("Lütfen silinecek öğrenciyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (MessageBox.Show("Bu öğrenci ve tüm notları silinecek. Emin misiniz?", "Onay",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Ogrenciler WHERE OgrenciID=@ID",
                    new[] { new MySqlParameter("@ID", seciliOgrenciID) });
                MessageBox.Show("✅ Öğrenci silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadOgrenciler(); TemizleOgrenciForm();
            }
        }

        private void BtnNotEkle_Click(object sender, EventArgs e)
        {
            if (!ValidateNot()) return;
            decimal vize = decimal.Parse(txtVize.Text);
            decimal final = decimal.Parse(txtFinal.Text);
            decimal ort = Math.Round(vize * 0.4m + final * 0.6m, 2);
            string harf = HesaplaHarf(ort);
            string durum = ort >= 60 ? "GEÇTİ" : "KALDI";

            try
            {
                string q = @"INSERT INTO Notlar (OgrenciID,DersID,Vize,Final,HarfNotu,Durum,SonDurum)
                             VALUES (@OgrenciID,@DersID,@Vize,@Final,@Harf,@Durum,@SonDurum)
                             ON DUPLICATE KEY UPDATE
                                 Vize=@Vize, Final=@Final, Butunleme=NULL,
                                 HarfNotu=@Harf, Durum=@Durum, SonDurum=@SonDurum";
                DatabaseHelper.ExecuteNonQuery(q, new MySqlParameter[]
                {
                    new MySqlParameter("@OgrenciID", cmbOgrenci.SelectedValue),
                    new MySqlParameter("@DersID",    cmbDers.SelectedValue),
                    new MySqlParameter("@Vize",      vize),
                    new MySqlParameter("@Final",     final),
                    new MySqlParameter("@Harf",      harf),
                    new MySqlParameter("@Durum",     durum),
                    new MySqlParameter("@SonDurum",  durum)
                });
                MessageBox.Show("✅ Not eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadNotlar(); LoadButunlemeListesi(); TemizleNotForm();
            }
            catch (Exception ex) { MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnNotGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliNotID < 0) { MessageBox.Show("Lütfen güncellenecek notu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!ValidateNot()) return;
            decimal vize = decimal.Parse(txtVize.Text);
            decimal final = decimal.Parse(txtFinal.Text);
            decimal ort = Math.Round(vize * 0.4m + final * 0.6m, 2);
            string harf = HesaplaHarf(ort);
            string durum = ort >= 60 ? "GEÇTİ" : "KALDI";
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Notlar SET Vize=@V, Final=@F, Butunleme=NULL, HarfNotu=@H, Durum=@D, SonDurum=@D WHERE NotID=@ID",
                    new MySqlParameter[]
                    {
                        new MySqlParameter("@V",  vize),
                        new MySqlParameter("@F",  final),
                        new MySqlParameter("@H",  harf),
                        new MySqlParameter("@D",  durum),
                        new MySqlParameter("@ID", seciliNotID)
                    });
                MessageBox.Show("✅ Not güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadNotlar(); LoadButunlemeListesi(); TemizleNotForm();
            }
            catch (Exception ex) { MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnNotSil_Click(object sender, EventArgs e)
        {
            if (seciliNotID < 0) { MessageBox.Show("Lütfen silinecek notu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (MessageBox.Show("Bu not kaydı silinecek. Emin misiniz?", "Onay",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Notlar WHERE NotID=@ID",
                    new[] { new MySqlParameter("@ID", seciliNotID) });
                MessageBox.Show("✅ Not silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadNotlar(); LoadButunlemeListesi(); TemizleNotForm();
            }
        }

        private void BtnButunlemeKaydet_Click(object sender, EventArgs e)
        {
            if (seciliButunlemeNotID < 0)
            {
                MessageBox.Show("Lütfen alt listeden bir öğrenci seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtButunlemeNotu.Text, out decimal butunleme)
                || butunleme < 0 || butunleme > 100)
            {
                MessageBox.Show("Bütünleme notu 0-100 arasında bir sayı olmalıdır!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT Vize FROM Notlar WHERE NotID = @ID",
                new[] { new MySqlParameter("@ID", seciliButunlemeNotID) });

            if (dt.Rows.Count == 0) return;

            decimal vize = Convert.ToDecimal(dt.Rows[0]["Vize"]);
            decimal yeniOrt = Math.Round(vize * 0.4m + butunleme * 0.6m, 2);
            string harf = HesaplaHarf(yeniOrt);
            string sonDurum = yeniOrt >= 60 ? "GEÇTİ" : "TEKRAR";

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Notlar SET Butunleme=@B, HarfNotu=@H, SonDurum=@S WHERE NotID=@ID",
                    new MySqlParameter[]
                    {
                        new MySqlParameter("@B",  butunleme),
                        new MySqlParameter("@H",  harf),
                        new MySqlParameter("@S",  sonDurum),
                        new MySqlParameter("@ID", seciliButunlemeNotID)
                    });

                string mesaj = sonDurum == "GEÇTİ"
                    ? $"✅ Bütünleme kaydedildi.\nYeni Ortalama: {yeniOrt:F2} → {harf} → GEÇTİ"
                    : $"❌ Bütünleme kaydedildi.\nYeni Ortalama: {yeniOrt:F2} → {harf} → TEKRAR\n(Öğrencinin dersi tekrar alması gerekiyor.)";

                MessageBox.Show(mesaj, "Sonuç", MessageBoxButtons.OK,
                    sonDurum == "GEÇTİ" ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                LoadNotlar();
                LoadButunlemeListesi(txtAraButunleme.Text);
                TemizleButunlemeForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────
        // YARDIMCI METODLAR
        // ─────────────────────────────────────────────
        private void HesaplaOnizleme(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtVize.Text, out decimal vize)
                && decimal.TryParse(txtFinal.Text, out decimal final))
            {
                decimal ort = Math.Round(vize * 0.4m + final * 0.6m, 2);
                string harf = HesaplaHarf(ort);
                string durum = ort >= 60 ? "GEÇTİ ✓" : "KALDI ✗";
                lblOrtalama.Text = $"Ortalama: {ort:F2}  (%40 Vize + %60 Final)";
                lblHarfNotu.Text = $"Harf Notu: {harf}";
                lblDurum.Text = $"Durum: {durum}";
                lblDurum.ForeColor = ort >= 60 ? Color.FromArgb(40, 167, 69) : Color.FromArgb(220, 53, 69);
            }
        }

        private void HesaplaButunlemeOnizleme(object sender, EventArgs e)
        {
            if (seciliButunlemeNotID < 0) return;
            if (!decimal.TryParse(txtButunlemeNotu.Text, out decimal but)) return;

            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT Vize FROM Notlar WHERE NotID = @ID",
                new[] { new MySqlParameter("@ID", seciliButunlemeNotID) });
            if (dt.Rows.Count == 0) return;

            decimal vize = Convert.ToDecimal(dt.Rows[0]["Vize"]);
            decimal yeniOrt = Math.Round(vize * 0.4m + but * 0.6m, 2);
            string harf = HesaplaHarf(yeniOrt);
            string sonDur = yeniOrt >= 60 ? "GEÇTİ ✓" : "TEKRAR ✗";

            lblButunlemeOrtalama.Text = $"Yeni Ortalama: {yeniOrt:F2}  (Vize: {vize:F0})";
            lblButunlemeHarf.Text = $"Harf Notu: {harf}";
            lblButunlemeSonDurum.Text = $"Son Durum: {sonDur}";
            lblButunlemeSonDurum.ForeColor = yeniOrt >= 60 ? Color.FromArgb(40, 167, 69) : Color.FromArgb(220, 53, 69);
        }

        private string HesaplaHarf(decimal ort)
        {
            if (ort >= 90) return "AA";
            if (ort >= 85) return "BA";
            if (ort >= 80) return "BB";
            if (ort >= 75) return "CB";
            if (ort >= 70) return "CC";
            if (ort >= 65) return "DC";
            if (ort >= 60) return "DD";
            if (ort >= 50) return "FD";
            return "FF";
        }

        private void ColorDurumHucresi(DataGridViewRow row, int colIdx, string val)
        {
            if (val == "GEÇTİ")
            {
                row.Cells[colIdx].Style.ForeColor = Color.FromArgb(40, 167, 69);
                row.Cells[colIdx].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }
            else if (val == "KALDI")
            {
                row.Cells[colIdx].Style.ForeColor = Color.FromArgb(220, 53, 69);
                row.Cells[colIdx].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }
            else if (val == "TEKRAR")
            {
                row.Cells[colIdx].Style.ForeColor = Color.FromArgb(150, 0, 0);
                row.Cells[colIdx].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                row.Cells[colIdx].Style.BackColor = Color.FromArgb(255, 200, 200);
            }
        }

        private void ColorDurumHucresiBySonDurum(DataGridViewRow row, string colName)
        {
            if (row.DataGridView == null || !row.DataGridView.Columns.Contains(colName)) return;
            string val = row.Cells[colName].Value?.ToString();
            if (val == "GEÇTİ")
            {
                row.Cells[colName].Style.ForeColor = Color.FromArgb(40, 167, 69);
                row.Cells[colName].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }
            else if (val == "KALDI")
            {
                row.Cells[colName].Style.ForeColor = Color.FromArgb(220, 53, 69);
                row.Cells[colName].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }
            else if (val == "TEKRAR")
            {
                row.Cells[colName].Style.ForeColor = Color.FromArgb(150, 0, 0);
                row.Cells[colName].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                row.Cells[colName].Style.BackColor = Color.FromArgb(255, 200, 200);
            }
        }

        private bool ValidateOgrenci()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text)
                || string.IsNullOrWhiteSpace(txtSoyad.Text)
                || string.IsNullOrWhiteSpace(txtNumara.Text))
            {
                MessageBox.Show("Ad, Soyad ve Numara alanları zorunludur!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private bool ValidateNot()
        {
            if (cmbOgrenci.SelectedIndex < 0 || cmbDers.SelectedIndex < 0)
            {
                MessageBox.Show("Öğrenci ve ders seçimi zorunludur!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(txtVize.Text, out decimal v) || v < 0 || v > 100 ||
                !decimal.TryParse(txtFinal.Text, out decimal f) || f < 0 || f > 100)
            {
                MessageBox.Show("Vize ve Final 0-100 arasında sayı olmalıdır!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private MySqlParameter[] OgrenciParams() => new MySqlParameter[]
        {
            new MySqlParameter("@Ad",     txtAd.Text.Trim()),
            new MySqlParameter("@Soyad",  txtSoyad.Text.Trim()),
            new MySqlParameter("@Numara", txtNumara.Text.Trim()),
            new MySqlParameter("@Sinif",  txtSinif.Text.Trim()),
            new MySqlParameter("@Email",  txtEmail.Text.Trim())
        };

        private void DgvOgrenciler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvOgrenciler.Rows[e.RowIndex];
            seciliOgrenciID = Convert.ToInt32(row.Cells["OgrenciID"].Value);
            txtAd.Text = row.Cells["Ad"].Value?.ToString();
            txtSoyad.Text = row.Cells["Soyad"].Value?.ToString();
            txtNumara.Text = row.Cells["Numara"].Value?.ToString();
            txtSinif.Text = row.Cells["Sınıf"].Value?.ToString();
            txtEmail.Text = row.Cells["E-posta"].Value?.ToString();
        }

        private void DgvNotlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvNotlar.Rows[e.RowIndex];
            seciliNotID = Convert.ToInt32(row.Cells["NotID"].Value);
            txtVize.Text = row.Cells["Vize"].Value?.ToString();
            txtFinal.Text = row.Cells["Final"].Value?.ToString();
        }

        private void DgvButunleme_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvButunleme.Rows[e.RowIndex];
            seciliButunlemeNotID = Convert.ToInt32(row.Cells["NotID"].Value);
            var but = row.Cells["Bütünleme"].Value;
            txtButunlemeNotu.Text = (but == DBNull.Value || but == null) ? "" : but.ToString();
        }

        private void TemizleOgrenciForm()
        {
            txtAd.Clear(); txtSoyad.Clear(); txtNumara.Clear(); txtSinif.Clear(); txtEmail.Clear();
            seciliOgrenciID = -1;
        }

        private void TemizleNotForm()
        {
            txtVize.Clear(); txtFinal.Clear();
            lblOrtalama.Text = "Ortalama: -";
            lblHarfNotu.Text = "Harf Notu: -";
            lblDurum.Text = "Durum: -";
            seciliNotID = -1;
        }

        private void TemizleButunlemeForm()
        {
            txtButunlemeNotu.Clear();
            lblButunlemeOrtalama.Text = "Yeni Ortalama: -";
            lblButunlemeHarf.Text = "Harf Notu: -";
            lblButunlemeSonDurum.Text = "Son Durum: -";
            seciliButunlemeNotID = -1;
        }

        private DataGridView CreateDataGridView()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9),
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(30, 80, 162),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleLeft
                },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(248, 250, 255)
                }
            };
        }

        private void FormatColumns(DataGridView dgv, string[] headers)
        {
            for (int i = 0; i < dgv.Columns.Count && i < headers.Length; i++)
                dgv.Columns[i].HeaderText = headers[i];
        }

        private Button CreateButton(string text, Color color, int top, int left, int width)
        {
            var btn = new Button
            {
                Text = text,
                Top = top,
                Left = left,
                Width = width,
                Height = 36,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private class DersItem
        {
            public int DersID { get; set; }
            public string DersGoster { get; set; }
            public override string ToString() => DersGoster;
        }
    }
}