using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SinavSonucSistemi.Database;
using SinavSonucSistemi.Models;

namespace SinavSonucSistemi.Forms
{
    public class GirisForm : Form
    {
        private Panel pnlHeader;
        private Panel pnlLogin;

        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblRol;
        private Label lblKullaniciAdi;
        private Label lblSifre;
        private Label lblHata;

        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;

        private ComboBox cmbRol;
        private Label lblVersion;
        private Button btnGiris;

        public static Kullanici AktifKullanici { get; private set; }

        public GirisForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            pnlLogin = new Panel();
            lblRol = new Label();
            cmbRol = new ComboBox();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            lblHata = new Label();
            btnGiris = new Button();
            lblVersion = new Label();
            pnlHeader.SuspendLayout();
            pnlLogin.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 80, 162);
            pnlHeader.Controls.Add(lblBaslik);
            pnlHeader.Controls.Add(lblAltBaslik);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(462, 140);
            pnlHeader.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.Dock = DockStyle.Fill;
            lblBaslik.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(0, 0);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(462, 110);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Sınav Sonuç Sistemi";
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Dock = DockStyle.Bottom;
            lblAltBaslik.Font = new Font("Segoe UI", 10F);
            lblAltBaslik.ForeColor = Color.FromArgb(200, 220, 255);
            lblAltBaslik.Location = new Point(0, 110);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(462, 30);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Doğuş Üniversitesi Meslek Yüksekokulu";
            lblAltBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlLogin
            // 
            pnlLogin.BackColor = Color.White;
            pnlLogin.Controls.Add(lblRol);
            pnlLogin.Controls.Add(cmbRol);
            pnlLogin.Controls.Add(lblKullaniciAdi);
            pnlLogin.Controls.Add(txtKullaniciAdi);
            pnlLogin.Controls.Add(lblSifre);
            pnlLogin.Controls.Add(txtSifre);
            pnlLogin.Controls.Add(lblHata);
            pnlLogin.Controls.Add(btnGiris);
            pnlLogin.Location = new Point(50, 165);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(370, 360);
            pnlLogin.TabIndex = 1;
            pnlLogin.Paint += PnlLogin_Paint;
            // 
            // lblRol
            // 
            lblRol.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRol.ForeColor = Color.FromArgb(60, 70, 90);
            lblRol.Location = new Point(30, 25);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(300, 23);
            lblRol.TabIndex = 0;
            lblRol.Text = "Giriş Türü";
            // 
            // cmbRol
            // 
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.Font = new Font("Segoe UI", 10F);
            cmbRol.Items.AddRange(new object[] { "🎓 Öğrenci Girişi", "👩‍🏫 Öğretmen Girişi" });
            cmbRol.Location = new Point(30, 50);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(310, 31);
            cmbRol.TabIndex = 1;
            cmbRol.SelectedIndexChanged += CmbRol_SelectedIndexChanged;
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKullaniciAdi.ForeColor = Color.FromArgb(60, 70, 90);
            lblKullaniciAdi.Location = new Point(30, 100);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(300, 23);
            lblKullaniciAdi.TabIndex = 2;
            lblKullaniciAdi.Text = "Öğrenci Numarası";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Font = new Font("Segoe UI", 10F);
            txtKullaniciAdi.Location = new Point(30, 125);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(310, 30);
            txtKullaniciAdi.TabIndex = 3;
            // 
            // lblSifre
            // 
            lblSifre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSifre.ForeColor = Color.FromArgb(60, 70, 90);
            lblSifre.Location = new Point(30, 175);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(300, 23);
            lblSifre.TabIndex = 4;
            lblSifre.Text = "Şifre";
            // 
            // txtSifre
            // 
            txtSifre.Font = new Font("Segoe UI", 10F);
            txtSifre.Location = new Point(30, 200);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '●';
            txtSifre.Size = new Size(310, 30);
            txtSifre.TabIndex = 5;
            // 
            // lblHata
            // 
            lblHata.ForeColor = Color.Red;
            lblHata.Location = new Point(30, 245);
            lblHata.Name = "lblHata";
            lblHata.Size = new Size(310, 25);
            lblHata.TabIndex = 6;
            lblHata.TextAlign = ContentAlignment.MiddleCenter;
            lblHata.Visible = false;
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.FromArgb(30, 80, 162);
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGiris.ForeColor = Color.White;
            btnGiris.Location = new Point(30, 285);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(310, 45);
            btnGiris.TabIndex = 7;
            btnGiris.Text = "GİRİŞ YAP";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += BtnGiris_Click;
            // 
            // lblVersion
            // 
            lblVersion.Dock = DockStyle.Bottom;
            lblVersion.Font = new Font("Segoe UI", 8F);
            lblVersion.ForeColor = Color.Gray;
            lblVersion.Location = new Point(0, 508);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(462, 25);
            lblVersion.TabIndex = 2;
            lblVersion.Text = "v1.0 | Görsel Programlama Dersi | 2025-2026";
            lblVersion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // GirisForm
            // 
            AcceptButton = btnGiris;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(462, 533);
            Controls.Add(pnlHeader);
            Controls.Add(pnlLogin);
            Controls.Add(lblVersion);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GirisForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sınav Sonuc Sistemi";
            pnlHeader.ResumeLayout(false);
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ResumeLayout(false);
        }

        private void PnlLogin_Paint(object sender, PaintEventArgs e)
        {
            Pen pen = new Pen(Color.FromArgb(220, 225, 235), 1);

            e.Graphics.DrawRectangle(
                pen,
                0,
                0,
                pnlLogin.Width - 1,
                pnlLogin.Height - 1
            );
        }

        private void CmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRol.SelectedIndex == 0)
            {
                lblKullaniciAdi.Text = "Öğrenci Numarası";
            }
            else
            {
                lblKullaniciAdi.Text = "Kullanıcı Adı";
            }
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            string secilenRol =
                cmbRol.SelectedIndex == 0
                ? "Ogrenci"
                : "Ogretmen";

            if (kullaniciAdi == "" || sifre == "")
            {
                lblHata.Text = "Kullanıcı adı ve şifre boş bırakılamaz!";
                lblHata.Visible = true;
                return;
            }

            try
            {
                string query = @"
                    SELECT KullaniciID, KullaniciAdi, Rol, OgrenciID, AdSoyad
                    FROM Kullanicilar
                    WHERE KullaniciAdi = @KullaniciAdi
                    AND Sifre = @Sifre
                    AND Rol = @Rol";

                MySqlParameter[] parameters =
                {
                    new MySqlParameter("@KullaniciAdi", kullaniciAdi),
                    new MySqlParameter("@Sifre", sifre),
                    new MySqlParameter("@Rol", secilenRol)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    AktifKullanici = new Kullanici
                    {
                        KullaniciID = Convert.ToInt32(row["KullaniciID"]),
                        KullaniciAdi = row["KullaniciAdi"].ToString(),
                        Rol = row["Rol"].ToString(),
                        OgrenciID = row["OgrenciID"] == DBNull.Value
                            ? (int?)null
                            : Convert.ToInt32(row["OgrenciID"]),
                        AdSoyad = row["AdSoyad"].ToString()
                    };

                    this.Hide();

                    if (AktifKullanici.Rol == "Ogretmen")
                    {
                        OgretmenForm frm = new OgretmenForm();
                        frm.FormClosed += (s, ev) => this.Close();
                        frm.Show();
                    }
                    else
                    {
                        OgrenciForm frm = new OgrenciForm(AktifKullanici.OgrenciID.Value);
                        frm.FormClosed += (s, ev) => this.Close();
                        frm.Show();
                    }
                }
                else
                {
                    lblHata.Text = "Hatalı kullanıcı adı veya şifre!";
                    lblHata.Visible = true;

                    txtSifre.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Bağlantı hatası:\n\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}