using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SinavSonucSistemi.Database;

namespace SinavSonucSistemi.Forms
{
    public class OgrenciForm : Form
    {
        private int ogrenciID;
        private Panel pnlHeader;
        private DataGridView dgvNotlar;
        private Panel pnlOzet;
        private Label lblOgrenciBilgi;
        private Label lblOrtalama;
        private Label lblDurum;
        private TextBox txtAra;

        public OgrenciForm(int ogrenciID)
        {
            this.ogrenciID = ogrenciID;
            InitializeComponent();
            LoadOgrenciBilgi();
            LoadNotlar();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Size = new Size(1000, 640);
            this.Text = "Sınav Sonuç Sistemi - Öğrenci Paneli";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // ── Header ──────────────────────────────────
            pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 55;
            pnlHeader.BackColor = Color.FromArgb(30, 80, 162);

            var lblBaslik = new Label();
            lblBaslik.Text = "🎓  Sınav Sonuç Sistemi - Öğrenci Paneli";
            lblBaslik.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Dock = DockStyle.Fill;
            lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
            lblBaslik.Padding = new Padding(20, 0, 0, 0);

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

            pnlHeader.Controls.Add(lblBaslik);
            pnlHeader.Controls.Add(btnCikis);

            // ── Özet Panel ──────────────────────────────
            pnlOzet = new Panel();
            pnlOzet.Dock = DockStyle.Top;
            pnlOzet.Height = 100;
            pnlOzet.BackColor = Color.White;
            pnlOzet.Padding = new Padding(20, 15, 20, 10);
            pnlOzet.Paint += PnlOzet_Paint;

            lblOgrenciBilgi = new Label();
            lblOgrenciBilgi.Left = 20;
            lblOgrenciBilgi.Top = 10;
            lblOgrenciBilgi.Width = 500;
            lblOgrenciBilgi.Height = 30;
            lblOgrenciBilgi.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblOgrenciBilgi.ForeColor = Color.FromArgb(30, 80, 162);

            var lblNumara = new Label();
            lblNumara.Name = "lblNumara";
            lblNumara.Left = 20;
            lblNumara.Top = 45;
            lblNumara.Width = 400;
            lblNumara.Height = 20;
            lblNumara.Font = new Font("Segoe UI", 9);
            lblNumara.ForeColor = Color.Gray;

            lblOrtalama = new Label();
            lblOrtalama.Left = 620;
            lblOrtalama.Top = 10;
            lblOrtalama.Width = 340;
            lblOrtalama.Height = 30;
            lblOrtalama.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblOrtalama.TextAlign = ContentAlignment.MiddleRight;

            lblDurum = new Label();
            lblDurum.Left = 620;
            lblDurum.Top = 45;
            lblDurum.Width = 340;
            lblDurum.Height = 25;
            lblDurum.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblDurum.TextAlign = ContentAlignment.MiddleRight;

            pnlOzet.Controls.AddRange(new Control[] { lblOgrenciBilgi, lblNumara, lblOrtalama, lblDurum });

            // ── Arama Satırı ────────────────────────────
            var pnlAra = new Panel();
            pnlAra.Dock = DockStyle.Top;
            pnlAra.Height = 48;
            pnlAra.BackColor = Color.FromArgb(245, 247, 250);
            pnlAra.Padding = new Padding(15, 10, 15, 5);

            var lblAra = new Label();
            lblAra.Text = "🔍 Ders Ara:";
            lblAra.Left = 0;
            lblAra.Top = 11;
            lblAra.Width = 90;
            lblAra.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            txtAra = new TextBox();
            txtAra.Left = 95;
            txtAra.Top = 8;
            txtAra.Width = 300;
            txtAra.Height = 28;
            txtAra.Font = new Font("Segoe UI", 10);
            txtAra.BorderStyle = BorderStyle.FixedSingle;
            txtAra.TextChanged += TxtAra_TextChanged;

            pnlAra.Controls.AddRange(new Control[] { lblAra, txtAra });

            // ── Not Tablosu ─────────────────────────────
            dgvNotlar = new DataGridView();
            dgvNotlar.Dock = DockStyle.Fill;
            dgvNotlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNotlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNotlar.ReadOnly = true;
            dgvNotlar.AllowUserToAddRows = false;
            dgvNotlar.BackgroundColor = Color.White;
            dgvNotlar.BorderStyle = BorderStyle.None;
            dgvNotlar.RowHeadersVisible = false;
            dgvNotlar.Font = new Font("Segoe UI", 10);
            dgvNotlar.RowTemplate.Height = 38;
            dgvNotlar.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(30, 80, 162),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0)
            };
            dgvNotlar.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 255)
            };

            // ── Alt Bilgi ───────────────────────────────
            var pnlAlt = new Panel();
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Height = 30;
            pnlAlt.BackColor = Color.FromArgb(30, 80, 162);

            var lblAlt = new Label();
            lblAlt.Text = "ℹ️  Öğrenciler notlarını yalnızca görüntüleyebilir. Not değişikliği için öğretmeninize başvurun.";
            lblAlt.Font = new Font("Segoe UI", 8);
            lblAlt.ForeColor = Color.FromArgb(180, 210, 255);
            lblAlt.Dock = DockStyle.Fill;
            lblAlt.TextAlign = ContentAlignment.MiddleCenter;
            pnlAlt.Controls.Add(lblAlt);

            // ── Controls ekleme sırası (Dock için önemli) 
            this.Controls.Add(dgvNotlar);
            this.Controls.Add(pnlAra);
            this.Controls.Add(pnlOzet);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlAlt);

            this.ResumeLayout(false);
        }

        // ── Event Handler'lar ────────────────────────────
        private void BtnCikis_Click(object sender, EventArgs e)
        {
            new GirisForm().Show();
            this.Close();
        }

        private void TxtAra_TextChanged(object sender, EventArgs e)
        {
            LoadNotlar(txtAra.Text);
        }

        private void PnlOzet_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawLine(
                new Pen(Color.FromArgb(220, 225, 235), 1),
                0, pnlOzet.Height - 1,
                pnlOzet.Width, pnlOzet.Height - 1);
        }

        // ── Veri Yükleme ─────────────────────────────────
        private void LoadOgrenciBilgi()
        {
            string q = "SELECT Ad, Soyad, Numara, Sinif FROM Ogrenciler WHERE OgrenciID = @ID";
            var dt = DatabaseHelper.ExecuteQuery(q, new[] { new MySqlParameter("@ID", ogrenciID) });

            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                lblOgrenciBilgi.Text = $"{row["Ad"]} {row["Soyad"]}";
                ((Label)pnlOzet.Controls["lblNumara"]).Text =
                    $"Öğrenci No: {row["Numara"]}  |  Sınıf: {row["Sinif"]}";
            }

            string qOrt = @"
                SELECT AVG(Ortalama) AS GenelOrt,
                       SUM(CASE WHEN SonDurum = 'GEÇTİ'  THEN 1 ELSE 0 END) AS Gecti,
                       SUM(CASE WHEN SonDurum = 'KALDI'   THEN 1 ELSE 0 END) AS Kaldi,
                       SUM(CASE WHEN SonDurum = 'TEKRAR'  THEN 1 ELSE 0 END) AS Tekrar
                FROM Notlar
                WHERE OgrenciID = @ID";

            var dtOrt = DatabaseHelper.ExecuteQuery(qOrt, new[] { new MySqlParameter("@ID", ogrenciID) });

            if (dtOrt.Rows.Count > 0 && dtOrt.Rows[0]["GenelOrt"] != DBNull.Value)
            {
                decimal genelOrt = Convert.ToDecimal(dtOrt.Rows[0]["GenelOrt"]);
                int gecti = Convert.ToInt32(dtOrt.Rows[0]["Gecti"]);
                int kaldi = Convert.ToInt32(dtOrt.Rows[0]["Kaldi"]);
                int tekrar = Convert.ToInt32(dtOrt.Rows[0]["Tekrar"]);

                lblOrtalama.Text = $"Genel Ortalama: {genelOrt:F2}";
                lblOrtalama.ForeColor = genelOrt >= 60
                    ? Color.FromArgb(30, 80, 162)
                    : Color.FromArgb(200, 50, 50);

                string durumText = $"✅ {gecti} Geçti  |  ❌ {kaldi} Kaldı";
                if (tekrar > 0) durumText += $"  |  🔁 {tekrar} Tekrar";
                lblDurum.Text = durumText;
            }
        }

        private void LoadNotlar(string ara = "")
        {
            string query = @"
                SELECT d.DersKodu        AS 'Ders Kodu',
                       d.DersAdi         AS 'Ders Adı',
                       n.Vize,
                       n.Final,
                       n.Butunleme       AS 'Bütünleme',
                       n.Ortalama,
                       n.HarfNotu        AS 'Harf Notu',
                       n.Durum           AS 'Final Durumu',
                       n.SonDurum        AS 'Son Durum'
                FROM Notlar n
                JOIN Dersler d ON n.DersID = d.DersID
                WHERE n.OgrenciID = @ID
                  AND (d.DersAdi LIKE @Ara OR d.DersKodu LIKE @Ara)
                ORDER BY d.DersAdi";

            var dt = DatabaseHelper.ExecuteQuery(query, new MySqlParameter[]
            {
                new MySqlParameter("@ID",  ogrenciID),
                new MySqlParameter("@Ara", $"%{ara}%")
            });

            dgvNotlar.DataSource = dt;

            foreach (DataGridViewRow row in dgvNotlar.Rows)
            {
                // Son Durum
                string sonDurum = row.Cells["Son Durum"].Value?.ToString();
                if (sonDurum == "GEÇTİ")
                {
                    row.Cells["Son Durum"].Style.ForeColor = Color.FromArgb(40, 167, 69);
                    row.Cells["Son Durum"].Style.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                }
                else if (sonDurum == "KALDI")
                {
                    row.Cells["Son Durum"].Style.ForeColor = Color.FromArgb(220, 53, 69);
                    row.Cells["Son Durum"].Style.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                }
                else if (sonDurum == "TEKRAR")
                {
                    row.Cells["Son Durum"].Style.ForeColor = Color.FromArgb(150, 0, 0);
                    row.Cells["Son Durum"].Style.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    row.Cells["Son Durum"].Style.BackColor = Color.FromArgb(255, 200, 200);
                }

                // Final Durumu
                string finalDurum = row.Cells["Final Durumu"].Value?.ToString();
                if (finalDurum == "GEÇTİ")
                    row.Cells["Final Durumu"].Style.ForeColor = Color.FromArgb(100, 180, 100);
                else if (finalDurum == "KALDI")
                    row.Cells["Final Durumu"].Style.ForeColor = Color.FromArgb(200, 100, 100);

                // Harf Notu
                string harf = row.Cells["Harf Notu"].Value?.ToString();
                if (harf == "AA" || harf == "BA")
                    row.Cells["Harf Notu"].Style.ForeColor = Color.FromArgb(0, 150, 80);
                else if (harf == "FF" || harf == "FD")
                    row.Cells["Harf Notu"].Style.ForeColor = Color.FromArgb(220, 53, 69);

                // Bütünleme
                var but = row.Cells["Bütünleme"].Value;
                if (but != DBNull.Value && but != null)
                    row.Cells["Bütünleme"].Style.BackColor = Color.FromArgb(255, 255, 200);
            }
        }
    }
}