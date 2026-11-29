using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_SpeechApp.Forms
{
    partial class MainForm
    {
        private IContainer components = null;

        private TableLayoutPanel tlpAnaGovde;
        private Panel pnlDurumSeridi;
        private Label lblAktifDurum;
        private TableLayoutPanel tlpIcerik;
        private Label lblAltBilgi;

        // Sol bölüm: Metinden Sese (TTS) bileşenleri
        private GroupBox grpTts;
        private TableLayoutPanel tlpTts;
        private Label lblTtsMetinBaslik;
        private RichTextBox rtbTtsMetin;
        private Label lblOkunanKelime;
        private TableLayoutPanel tlpTtsAyarlar;
        private Label lblSesSecimi;
        private ComboBox cmbTtsSesler;
        private Label lblSesHizi;
        private TrackBar trkSesHizi;
        private Label lblSesHiziDeger;
        private Label lblSesSeviyesi;
        private TrackBar trkSesSeviyesi;
        private Label lblSesSeviyesiDeger;
        private TableLayoutPanel tlpTtsButonlar;
        private Button btnTtsBaslat;
        private Button btnTtsDuraklatDevam;
        private Button btnTtsDurdur;
        private Button btnTtsTemizle;
        private Button btnTtsTxtYukle;
        private Button btnTtsWavKaydet;

        // Sağ bölüm: Sesten Metne (STT) bileşenleri
        private GroupBox grpStt;
        private TableLayoutPanel tlpStt;
        private TableLayoutPanel tlpSttAyarlar;
        private Label lblTanimaMotoru;
        private ComboBox cmbSttMotorlar;
        private Label lblMikrofonSeviyesi;
        private ProgressBar prgMikrofonSeviyesi;
        private Label lblMikrofonYuzde;
        private Label lblCanliTahmin;
        private TableLayoutPanel tlpSttButonlar;
        private Button btnSttBaslat;
        private Button btnSttDurdur;
        private Button btnSttWavTani;
        private Button btnSttTemizle;
        private Button btnSttTxtKaydet;
        private Label lblSttMetinBaslik;
        private RichTextBox rtbSttMetin;
        private Label lblGecmisBaslik;
        private ListBox lstTanimaGecmisi;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ServisleriTemizle();
                if (components != null)
                {
                    components.Dispose();
                }
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tlpAnaGovde = new TableLayoutPanel();
            pnlDurumSeridi = new Panel();
            lblAktifDurum = new Label();
            tlpIcerik = new TableLayoutPanel();
            lblAltBilgi = new Label();

            grpTts = new GroupBox();
            tlpTts = new TableLayoutPanel();
            lblTtsMetinBaslik = new Label();
            rtbTtsMetin = new RichTextBox();
            lblOkunanKelime = new Label();
            tlpTtsAyarlar = new TableLayoutPanel();
            lblSesSecimi = new Label();
            cmbTtsSesler = new ComboBox();
            lblSesHizi = new Label();
            trkSesHizi = new TrackBar();
            lblSesHiziDeger = new Label();
            lblSesSeviyesi = new Label();
            trkSesSeviyesi = new TrackBar();
            lblSesSeviyesiDeger = new Label();
            tlpTtsButonlar = new TableLayoutPanel();
            btnTtsBaslat = new Button();
            btnTtsDuraklatDevam = new Button();
            btnTtsDurdur = new Button();
            btnTtsTemizle = new Button();
            btnTtsTxtYukle = new Button();
            btnTtsWavKaydet = new Button();

            grpStt = new GroupBox();
            tlpStt = new TableLayoutPanel();
            tlpSttAyarlar = new TableLayoutPanel();
            lblTanimaMotoru = new Label();
            cmbSttMotorlar = new ComboBox();
            lblMikrofonSeviyesi = new Label();
            prgMikrofonSeviyesi = new ProgressBar();
            lblMikrofonYuzde = new Label();
            lblCanliTahmin = new Label();
            tlpSttButonlar = new TableLayoutPanel();
            btnSttBaslat = new Button();
            btnSttDurdur = new Button();
            btnSttWavTani = new Button();
            btnSttTemizle = new Button();
            btnSttTxtKaydet = new Button();
            lblSttMetinBaslik = new Label();
            rtbSttMetin = new RichTextBox();
            lblGecmisBaslik = new Label();
            lstTanimaGecmisi = new ListBox();

            tlpAnaGovde.SuspendLayout();
            pnlDurumSeridi.SuspendLayout();
            tlpIcerik.SuspendLayout();
            grpTts.SuspendLayout();
            tlpTts.SuspendLayout();
            tlpTtsAyarlar.SuspendLayout();
            ((ISupportInitialize)trkSesHizi).BeginInit();
            ((ISupportInitialize)trkSesSeviyesi).BeginInit();
            tlpTtsButonlar.SuspendLayout();
            grpStt.SuspendLayout();
            tlpStt.SuspendLayout();
            tlpSttAyarlar.SuspendLayout();
            tlpSttButonlar.SuspendLayout();
            SuspendLayout();

            // tlpAnaGovde
            tlpAnaGovde.ColumnCount = 1;
            tlpAnaGovde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpAnaGovde.Dock = DockStyle.Fill;
            tlpAnaGovde.Padding = new Padding(12, 10, 12, 8);
            tlpAnaGovde.RowCount = 3;
            tlpAnaGovde.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpAnaGovde.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpAnaGovde.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpAnaGovde.Controls.Add(pnlDurumSeridi, 0, 0);
            tlpAnaGovde.Controls.Add(tlpIcerik, 0, 1);
            tlpAnaGovde.Controls.Add(lblAltBilgi, 0, 2);

            // pnlDurumSeridi
            pnlDurumSeridi.BackColor = Color.FromArgb(71, 85, 105);
            pnlDurumSeridi.Dock = DockStyle.Fill;
            pnlDurumSeridi.Margin = new Padding(0, 0, 0, 4);
            pnlDurumSeridi.Padding = new Padding(14, 0, 14, 0);
            pnlDurumSeridi.Size = new Size(1000, 48);
            pnlDurumSeridi.Controls.Add(lblAktifDurum);

            // lblAktifDurum
            lblAktifDurum.AutoEllipsis = true;
            lblAktifDurum.Dock = DockStyle.Fill;
            lblAktifDurum.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblAktifDurum.ForeColor = Color.White;
            lblAktifDurum.Text = "HAZIR - Beklemede";
            lblAktifDurum.TextAlign = ContentAlignment.MiddleLeft;

            // tlpIcerik
            tlpIcerik.ColumnCount = 2;
            tlpIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpIcerik.Dock = DockStyle.Fill;
            tlpIcerik.Margin = new Padding(0, 4, 0, 4);
            tlpIcerik.RowCount = 1;
            tlpIcerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpIcerik.Controls.Add(grpTts, 0, 0);
            tlpIcerik.Controls.Add(grpStt, 1, 0);

            // grpTts
            grpTts.BackColor = Color.White;
            grpTts.Dock = DockStyle.Fill;
            grpTts.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            grpTts.ForeColor = Color.FromArgb(30, 41, 59);
            grpTts.Margin = new Padding(0, 0, 6, 0);
            grpTts.Padding = new Padding(12, 8, 12, 10);
            grpTts.Text = "Metinden Sese (Text-to-Speech)";
            grpTts.Controls.Add(tlpTts);

            // tlpTts
            tlpTts.ColumnCount = 1;
            tlpTts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTts.Dock = DockStyle.Fill;
            tlpTts.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            tlpTts.RowCount = 5;
            tlpTts.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpTts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTts.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpTts.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpTts.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpTts.Controls.Add(lblTtsMetinBaslik, 0, 0);
            tlpTts.Controls.Add(rtbTtsMetin, 0, 1);
            tlpTts.Controls.Add(lblOkunanKelime, 0, 2);
            tlpTts.Controls.Add(tlpTtsAyarlar, 0, 3);
            tlpTts.Controls.Add(tlpTtsButonlar, 0, 4);

            // lblTtsMetinBaslik
            lblTtsMetinBaslik.AutoEllipsis = true;
            lblTtsMetinBaslik.Dock = DockStyle.Fill;
            lblTtsMetinBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblTtsMetinBaslik.ForeColor = Color.FromArgb(51, 65, 85);
            lblTtsMetinBaslik.Size = new Size(400, 24);
            lblTtsMetinBaslik.Text = "Seslendirilecek Metin:";
            lblTtsMetinBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // rtbTtsMetin
            rtbTtsMetin.BackColor = Color.FromArgb(248, 250, 252);
            rtbTtsMetin.BorderStyle = BorderStyle.FixedSingle;
            rtbTtsMetin.Dock = DockStyle.Fill;
            rtbTtsMetin.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            rtbTtsMetin.ForeColor = Color.FromArgb(15, 23, 42);
            rtbTtsMetin.HideSelection = false;
            rtbTtsMetin.Margin = new Padding(0, 2, 0, 4);
            rtbTtsMetin.Text =
                "Merhaba! Bu uygulama, YMH 219 Nesne Tabanlı Programlama dersi ödevi olarak geliştirilmiştir. " +
                "Metin kutusuna yazdığınız ifadeleri seçtiğiniz ses profili, okuma hızı ve ses seviyesi ayarlarıyla " +
                "sesli olarak dinleyebilir veya WAV ses dosyası olarak kaydedebilirsiniz.";

            // lblOkunanKelime
            lblOkunanKelime.AutoEllipsis = true;
            lblOkunanKelime.Dock = DockStyle.Fill;
            lblOkunanKelime.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblOkunanKelime.ForeColor = Color.FromArgb(25, 118, 210);
            lblOkunanKelime.Size = new Size(400, 24);
            lblOkunanKelime.Text = "Okunan Kelime: -";
            lblOkunanKelime.TextAlign = ContentAlignment.MiddleLeft;

            // tlpTtsAyarlar
            tlpTtsAyarlar.AutoSize = true;
            tlpTtsAyarlar.ColumnCount = 3;
            tlpTtsAyarlar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpTtsAyarlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTtsAyarlar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpTtsAyarlar.Dock = DockStyle.Fill;
            tlpTtsAyarlar.Margin = new Padding(0, 2, 0, 4);
            tlpTtsAyarlar.RowCount = 3;
            tlpTtsAyarlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpTtsAyarlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpTtsAyarlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpTtsAyarlar.Controls.Add(lblSesSecimi, 0, 0);
            tlpTtsAyarlar.Controls.Add(cmbTtsSesler, 1, 0);
            tlpTtsAyarlar.SetColumnSpan(cmbTtsSesler, 2);
            tlpTtsAyarlar.Controls.Add(lblSesHizi, 0, 1);
            tlpTtsAyarlar.Controls.Add(trkSesHizi, 1, 1);
            tlpTtsAyarlar.Controls.Add(lblSesHiziDeger, 2, 1);
            tlpTtsAyarlar.Controls.Add(lblSesSeviyesi, 0, 2);
            tlpTtsAyarlar.Controls.Add(trkSesSeviyesi, 1, 2);
            tlpTtsAyarlar.Controls.Add(lblSesSeviyesiDeger, 2, 2);

            // lblSesSecimi
            lblSesSecimi.Anchor = AnchorStyles.Left;
            lblSesSecimi.AutoSize = true;
            lblSesSecimi.ForeColor = Color.FromArgb(51, 65, 85);
            lblSesSecimi.Margin = new Padding(0, 6, 8, 6);
            lblSesSecimi.Text = "Ses Seçimi:";

            // cmbTtsSesler
            cmbTtsSesler.Dock = DockStyle.Fill;
            cmbTtsSesler.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTtsSesler.Margin = new Padding(0, 4, 0, 4);
            cmbTtsSesler.SelectedIndexChanged += cmbTtsSesler_SelectedIndexChanged;

            // lblSesHizi
            lblSesHizi.Anchor = AnchorStyles.Left;
            lblSesHizi.AutoSize = true;
            lblSesHizi.ForeColor = Color.FromArgb(51, 65, 85);
            lblSesHizi.Margin = new Padding(0, 8, 8, 8);
            lblSesHizi.Text = "Ses Hızı (-10..10):";

            // trkSesHizi
            trkSesHizi.AutoSize = false;
            trkSesHizi.Dock = DockStyle.Fill;
            trkSesHizi.Size = new Size(200, 34);
            trkSesHizi.Minimum = -10;
            trkSesHizi.Maximum = 10;
            trkSesHizi.TickFrequency = 2;
            trkSesHizi.Value = 0;
            trkSesHizi.Margin = new Padding(0, 4, 0, 2);
            trkSesHizi.ValueChanged += trkSesHizi_ValueChanged;

            // lblSesHiziDeger
            lblSesHiziDeger.Anchor = AnchorStyles.Right;
            lblSesHiziDeger.AutoSize = true;
            lblSesHiziDeger.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblSesHiziDeger.ForeColor = Color.FromArgb(30, 41, 59);
            lblSesHiziDeger.Margin = new Padding(8, 8, 0, 8);
            lblSesHiziDeger.Text = "0 (Normal)";
            lblSesHiziDeger.TextAlign = ContentAlignment.MiddleRight;

            // lblSesSeviyesi
            lblSesSeviyesi.Anchor = AnchorStyles.Left;
            lblSesSeviyesi.AutoSize = true;
            lblSesSeviyesi.ForeColor = Color.FromArgb(51, 65, 85);
            lblSesSeviyesi.Margin = new Padding(0, 8, 8, 8);
            lblSesSeviyesi.Text = "Ses Seviyesi:";

            // trkSesSeviyesi
            trkSesSeviyesi.AutoSize = false;
            trkSesSeviyesi.Dock = DockStyle.Fill;
            trkSesSeviyesi.Size = new Size(200, 34);
            trkSesSeviyesi.Minimum = 0;
            trkSesSeviyesi.Maximum = 100;
            trkSesSeviyesi.TickFrequency = 10;
            trkSesSeviyesi.Value = 100;
            trkSesSeviyesi.Margin = new Padding(0, 4, 0, 2);
            trkSesSeviyesi.ValueChanged += trkSesSeviyesi_ValueChanged;

            // lblSesSeviyesiDeger
            lblSesSeviyesiDeger.Anchor = AnchorStyles.Right;
            lblSesSeviyesiDeger.AutoSize = true;
            lblSesSeviyesiDeger.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblSesSeviyesiDeger.ForeColor = Color.FromArgb(30, 41, 59);
            lblSesSeviyesiDeger.Margin = new Padding(8, 8, 0, 8);
            lblSesSeviyesiDeger.Text = "%100";
            lblSesSeviyesiDeger.TextAlign = ContentAlignment.MiddleRight;

            // tlpTtsButonlar
            tlpTtsButonlar.AutoSize = true;
            tlpTtsButonlar.ColumnCount = 3;
            tlpTtsButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpTtsButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpTtsButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tlpTtsButonlar.Dock = DockStyle.Fill;
            tlpTtsButonlar.Margin = new Padding(0, 2, 0, 0);
            tlpTtsButonlar.RowCount = 2;
            tlpTtsButonlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpTtsButonlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpTtsButonlar.Controls.Add(btnTtsBaslat, 0, 0);
            tlpTtsButonlar.Controls.Add(btnTtsDuraklatDevam, 1, 0);
            tlpTtsButonlar.Controls.Add(btnTtsDurdur, 2, 0);
            tlpTtsButonlar.Controls.Add(btnTtsTemizle, 0, 1);
            tlpTtsButonlar.Controls.Add(btnTtsTxtYukle, 1, 1);
            tlpTtsButonlar.Controls.Add(btnTtsWavKaydet, 2, 1);

            // btnTtsBaslat
            btnTtsBaslat.AutoSize = true;
            btnTtsBaslat.BackColor = Color.FromArgb(25, 118, 210);
            btnTtsBaslat.Cursor = Cursors.Hand;
            btnTtsBaslat.Dock = DockStyle.Fill;
            btnTtsBaslat.FlatAppearance.BorderSize = 0;
            btnTtsBaslat.FlatStyle = FlatStyle.Flat;
            btnTtsBaslat.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnTtsBaslat.ForeColor = Color.White;
            btnTtsBaslat.Margin = new Padding(0, 2, 4, 3);
            btnTtsBaslat.Padding = new Padding(4, 4, 4, 4);
            btnTtsBaslat.Size = new Size(120, 36);
            btnTtsBaslat.Text = "Seslendir";
            btnTtsBaslat.UseVisualStyleBackColor = false;
            btnTtsBaslat.Click += btnTtsBaslat_Click;

            // btnTtsDuraklatDevam
            btnTtsDuraklatDevam.AutoSize = true;
            btnTtsDuraklatDevam.BackColor = Color.FromArgb(217, 119, 6);
            btnTtsDuraklatDevam.Cursor = Cursors.Hand;
            btnTtsDuraklatDevam.Dock = DockStyle.Fill;
            btnTtsDuraklatDevam.FlatAppearance.BorderSize = 0;
            btnTtsDuraklatDevam.FlatStyle = FlatStyle.Flat;
            btnTtsDuraklatDevam.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnTtsDuraklatDevam.ForeColor = Color.White;
            btnTtsDuraklatDevam.Margin = new Padding(4, 2, 4, 3);
            btnTtsDuraklatDevam.Padding = new Padding(4, 4, 4, 4);
            btnTtsDuraklatDevam.Size = new Size(120, 36);
            btnTtsDuraklatDevam.Text = "Duraklat";
            btnTtsDuraklatDevam.UseVisualStyleBackColor = false;
            btnTtsDuraklatDevam.Click += btnTtsDuraklatDevam_Click;

            // btnTtsDurdur
            btnTtsDurdur.AutoSize = true;
            btnTtsDurdur.BackColor = Color.FromArgb(185, 28, 28);
            btnTtsDurdur.Cursor = Cursors.Hand;
            btnTtsDurdur.Dock = DockStyle.Fill;
            btnTtsDurdur.FlatAppearance.BorderSize = 0;
            btnTtsDurdur.FlatStyle = FlatStyle.Flat;
            btnTtsDurdur.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnTtsDurdur.ForeColor = Color.White;
            btnTtsDurdur.Margin = new Padding(4, 2, 0, 3);
            btnTtsDurdur.Padding = new Padding(4, 4, 4, 4);
            btnTtsDurdur.Size = new Size(120, 36);
            btnTtsDurdur.Text = "Durdur";
            btnTtsDurdur.UseVisualStyleBackColor = false;
            btnTtsDurdur.Click += btnTtsDurdur_Click;

            // btnTtsTemizle
            btnTtsTemizle.AutoSize = true;
            btnTtsTemizle.BackColor = Color.FromArgb(226, 232, 240);
            btnTtsTemizle.Cursor = Cursors.Hand;
            btnTtsTemizle.Dock = DockStyle.Fill;
            btnTtsTemizle.FlatAppearance.BorderSize = 0;
            btnTtsTemizle.FlatStyle = FlatStyle.Flat;
            btnTtsTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnTtsTemizle.ForeColor = Color.FromArgb(30, 41, 59);
            btnTtsTemizle.Margin = new Padding(0, 3, 4, 0);
            btnTtsTemizle.Padding = new Padding(4, 4, 4, 4);
            btnTtsTemizle.Size = new Size(120, 36);
            btnTtsTemizle.Text = "Metni Temizle";
            btnTtsTemizle.UseVisualStyleBackColor = false;
            btnTtsTemizle.Click += btnTtsTemizle_Click;

            // btnTtsTxtYukle
            btnTtsTxtYukle.AutoSize = true;
            btnTtsTxtYukle.BackColor = Color.FromArgb(71, 85, 105);
            btnTtsTxtYukle.Cursor = Cursors.Hand;
            btnTtsTxtYukle.Dock = DockStyle.Fill;
            btnTtsTxtYukle.FlatAppearance.BorderSize = 0;
            btnTtsTxtYukle.FlatStyle = FlatStyle.Flat;
            btnTtsTxtYukle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnTtsTxtYukle.ForeColor = Color.White;
            btnTtsTxtYukle.Margin = new Padding(4, 3, 4, 0);
            btnTtsTxtYukle.Padding = new Padding(4, 4, 4, 4);
            btnTtsTxtYukle.Size = new Size(120, 36);
            btnTtsTxtYukle.Text = "TXT Yükle";
            btnTtsTxtYukle.UseVisualStyleBackColor = false;
            btnTtsTxtYukle.Click += btnTtsTxtYukle_Click;

            // btnTtsWavKaydet
            btnTtsWavKaydet.AutoSize = true;
            btnTtsWavKaydet.BackColor = Color.FromArgb(15, 118, 110);
            btnTtsWavKaydet.Cursor = Cursors.Hand;
            btnTtsWavKaydet.Dock = DockStyle.Fill;
            btnTtsWavKaydet.FlatAppearance.BorderSize = 0;
            btnTtsWavKaydet.FlatStyle = FlatStyle.Flat;
            btnTtsWavKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnTtsWavKaydet.ForeColor = Color.White;
            btnTtsWavKaydet.Margin = new Padding(4, 3, 0, 0);
            btnTtsWavKaydet.Padding = new Padding(4, 4, 4, 4);
            btnTtsWavKaydet.Size = new Size(120, 36);
            btnTtsWavKaydet.Text = "WAV Kaydet";
            btnTtsWavKaydet.UseVisualStyleBackColor = false;
            btnTtsWavKaydet.Click += btnTtsWavKaydet_Click;

            // grpStt
            grpStt.BackColor = Color.White;
            grpStt.Dock = DockStyle.Fill;
            grpStt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            grpStt.ForeColor = Color.FromArgb(30, 41, 59);
            grpStt.Margin = new Padding(6, 0, 0, 0);
            grpStt.Padding = new Padding(12, 8, 12, 10);
            grpStt.Text = "Sesten Metne (Speech-to-Text)";
            grpStt.Controls.Add(tlpStt);

            // tlpStt
            tlpStt.ColumnCount = 1;
            tlpStt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStt.Dock = DockStyle.Fill;
            tlpStt.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            tlpStt.RowCount = 7;
            tlpStt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpStt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpStt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpStt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpStt.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            tlpStt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpStt.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            tlpStt.Controls.Add(tlpSttAyarlar, 0, 0);
            tlpStt.Controls.Add(lblCanliTahmin, 0, 1);
            tlpStt.Controls.Add(tlpSttButonlar, 0, 2);
            tlpStt.Controls.Add(lblSttMetinBaslik, 0, 3);
            tlpStt.Controls.Add(rtbSttMetin, 0, 4);
            tlpStt.Controls.Add(lblGecmisBaslik, 0, 5);
            tlpStt.Controls.Add(lstTanimaGecmisi, 0, 6);

            // tlpSttAyarlar
            tlpSttAyarlar.AutoSize = true;
            tlpSttAyarlar.ColumnCount = 3;
            tlpSttAyarlar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpSttAyarlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSttAyarlar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpSttAyarlar.Dock = DockStyle.Fill;
            tlpSttAyarlar.Margin = new Padding(0, 2, 0, 2);
            tlpSttAyarlar.RowCount = 2;
            tlpSttAyarlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSttAyarlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSttAyarlar.Controls.Add(lblTanimaMotoru, 0, 0);
            tlpSttAyarlar.Controls.Add(cmbSttMotorlar, 1, 0);
            tlpSttAyarlar.SetColumnSpan(cmbSttMotorlar, 2);
            tlpSttAyarlar.Controls.Add(lblMikrofonSeviyesi, 0, 1);
            tlpSttAyarlar.Controls.Add(prgMikrofonSeviyesi, 1, 1);
            tlpSttAyarlar.Controls.Add(lblMikrofonYuzde, 2, 1);

            // lblTanimaMotoru
            lblTanimaMotoru.Anchor = AnchorStyles.Left;
            lblTanimaMotoru.AutoSize = true;
            lblTanimaMotoru.ForeColor = Color.FromArgb(51, 65, 85);
            lblTanimaMotoru.Margin = new Padding(0, 6, 8, 6);
            lblTanimaMotoru.Text = "Tanıma Dili / Motor:";

            // cmbSttMotorlar
            cmbSttMotorlar.Dock = DockStyle.Fill;
            cmbSttMotorlar.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSttMotorlar.Margin = new Padding(0, 4, 0, 4);
            cmbSttMotorlar.SelectedIndexChanged += cmbSttMotorlar_SelectedIndexChanged;

            // lblMikrofonSeviyesi
            lblMikrofonSeviyesi.Anchor = AnchorStyles.Left;
            lblMikrofonSeviyesi.AutoSize = true;
            lblMikrofonSeviyesi.ForeColor = Color.FromArgb(51, 65, 85);
            lblMikrofonSeviyesi.Margin = new Padding(0, 6, 8, 6);
            lblMikrofonSeviyesi.Text = "Mikrofon Seviyesi:";

            // prgMikrofonSeviyesi
            prgMikrofonSeviyesi.Dock = DockStyle.Fill;
            prgMikrofonSeviyesi.Margin = new Padding(0, 6, 4, 6);
            prgMikrofonSeviyesi.Maximum = 100;
            prgMikrofonSeviyesi.Minimum = 0;
            prgMikrofonSeviyesi.Size = new Size(200, 22);
            prgMikrofonSeviyesi.Value = 0;

            // lblMikrofonYuzde
            lblMikrofonYuzde.Anchor = AnchorStyles.Right;
            lblMikrofonYuzde.AutoSize = true;
            lblMikrofonYuzde.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblMikrofonYuzde.ForeColor = Color.FromArgb(30, 41, 59);
            lblMikrofonYuzde.Margin = new Padding(8, 6, 0, 6);
            lblMikrofonYuzde.Text = "%0";
            lblMikrofonYuzde.TextAlign = ContentAlignment.MiddleRight;

            // lblCanliTahmin
            lblCanliTahmin.AutoEllipsis = true;
            lblCanliTahmin.Dock = DockStyle.Fill;
            lblCanliTahmin.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point);
            lblCanliTahmin.ForeColor = Color.FromArgb(46, 125, 50);
            lblCanliTahmin.Size = new Size(400, 24);
            lblCanliTahmin.Text = "Anlık Algılama: -";
            lblCanliTahmin.TextAlign = ContentAlignment.MiddleLeft;

            // tlpSttButonlar (üstte %50+%50 iki buton, altta %40+%30+%30 üç buton)
            tlpSttButonlar.AutoSize = true;
            tlpSttButonlar.ColumnCount = 6;
            tlpSttButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpSttButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpSttButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpSttButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpSttButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tlpSttButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tlpSttButonlar.Dock = DockStyle.Fill;
            tlpSttButonlar.Margin = new Padding(0, 2, 0, 4);
            tlpSttButonlar.RowCount = 2;
            tlpSttButonlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSttButonlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSttButonlar.Controls.Add(btnSttBaslat, 0, 0);
            tlpSttButonlar.SetColumnSpan(btnSttBaslat, 3);
            tlpSttButonlar.Controls.Add(btnSttDurdur, 3, 0);
            tlpSttButonlar.SetColumnSpan(btnSttDurdur, 3);
            tlpSttButonlar.Controls.Add(btnSttWavTani, 0, 1);
            tlpSttButonlar.SetColumnSpan(btnSttWavTani, 2);
            tlpSttButonlar.Controls.Add(btnSttTemizle, 2, 1);
            tlpSttButonlar.SetColumnSpan(btnSttTemizle, 2);
            tlpSttButonlar.Controls.Add(btnSttTxtKaydet, 4, 1);
            tlpSttButonlar.SetColumnSpan(btnSttTxtKaydet, 2);

            // btnSttBaslat
            btnSttBaslat.AutoSize = true;
            btnSttBaslat.BackColor = Color.FromArgb(46, 125, 50);
            btnSttBaslat.Cursor = Cursors.Hand;
            btnSttBaslat.Dock = DockStyle.Fill;
            btnSttBaslat.FlatAppearance.BorderSize = 0;
            btnSttBaslat.FlatStyle = FlatStyle.Flat;
            btnSttBaslat.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnSttBaslat.ForeColor = Color.White;
            btnSttBaslat.Margin = new Padding(0, 2, 4, 3);
            btnSttBaslat.Padding = new Padding(4, 4, 4, 4);
            btnSttBaslat.Size = new Size(160, 36);
            btnSttBaslat.Text = "Dinlemeyi Başlat";
            btnSttBaslat.UseVisualStyleBackColor = false;
            btnSttBaslat.Click += btnSttBaslat_Click;

            // btnSttDurdur
            btnSttDurdur.AutoSize = true;
            btnSttDurdur.BackColor = Color.FromArgb(185, 28, 28);
            btnSttDurdur.Cursor = Cursors.Hand;
            btnSttDurdur.Dock = DockStyle.Fill;
            btnSttDurdur.FlatAppearance.BorderSize = 0;
            btnSttDurdur.FlatStyle = FlatStyle.Flat;
            btnSttDurdur.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnSttDurdur.ForeColor = Color.White;
            btnSttDurdur.Margin = new Padding(4, 2, 0, 3);
            btnSttDurdur.Padding = new Padding(4, 4, 4, 4);
            btnSttDurdur.Size = new Size(160, 36);
            btnSttDurdur.Text = "Dinlemeyi Durdur";
            btnSttDurdur.UseVisualStyleBackColor = false;
            btnSttDurdur.Click += btnSttDurdur_Click;

            // btnSttWavTani
            btnSttWavTani.AutoSize = true;
            btnSttWavTani.BackColor = Color.FromArgb(29, 78, 216);
            btnSttWavTani.Cursor = Cursors.Hand;
            btnSttWavTani.Dock = DockStyle.Fill;
            btnSttWavTani.FlatAppearance.BorderSize = 0;
            btnSttWavTani.FlatStyle = FlatStyle.Flat;
            btnSttWavTani.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold, GraphicsUnit.Point);
            btnSttWavTani.ForeColor = Color.White;
            btnSttWavTani.Margin = new Padding(0, 3, 4, 0);
            btnSttWavTani.Padding = new Padding(4, 4, 4, 4);
            btnSttWavTani.Size = new Size(150, 36);
            btnSttWavTani.Text = "WAV Dosyasından Tanı";
            btnSttWavTani.UseVisualStyleBackColor = false;
            btnSttWavTani.Click += btnSttWavTani_Click;

            // btnSttTemizle
            btnSttTemizle.AutoSize = true;
            btnSttTemizle.BackColor = Color.FromArgb(226, 232, 240);
            btnSttTemizle.Cursor = Cursors.Hand;
            btnSttTemizle.Dock = DockStyle.Fill;
            btnSttTemizle.FlatAppearance.BorderSize = 0;
            btnSttTemizle.FlatStyle = FlatStyle.Flat;
            btnSttTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnSttTemizle.ForeColor = Color.FromArgb(30, 41, 59);
            btnSttTemizle.Margin = new Padding(4, 3, 4, 0);
            btnSttTemizle.Padding = new Padding(4, 4, 4, 4);
            btnSttTemizle.Size = new Size(115, 36);
            btnSttTemizle.Text = "Metni Temizle";
            btnSttTemizle.UseVisualStyleBackColor = false;
            btnSttTemizle.Click += btnSttTemizle_Click;

            // btnSttTxtKaydet
            btnSttTxtKaydet.AutoSize = true;
            btnSttTxtKaydet.BackColor = Color.FromArgb(15, 118, 110);
            btnSttTxtKaydet.Cursor = Cursors.Hand;
            btnSttTxtKaydet.Dock = DockStyle.Fill;
            btnSttTxtKaydet.FlatAppearance.BorderSize = 0;
            btnSttTxtKaydet.FlatStyle = FlatStyle.Flat;
            btnSttTxtKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnSttTxtKaydet.ForeColor = Color.White;
            btnSttTxtKaydet.Margin = new Padding(4, 3, 0, 0);
            btnSttTxtKaydet.Padding = new Padding(4, 4, 4, 4);
            btnSttTxtKaydet.Size = new Size(115, 36);
            btnSttTxtKaydet.Text = "TXT Kaydet";
            btnSttTxtKaydet.UseVisualStyleBackColor = false;
            btnSttTxtKaydet.Click += btnSttTxtKaydet_Click;

            // lblSttMetinBaslik
            lblSttMetinBaslik.AutoEllipsis = true;
            lblSttMetinBaslik.Dock = DockStyle.Fill;
            lblSttMetinBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblSttMetinBaslik.ForeColor = Color.FromArgb(51, 65, 85);
            lblSttMetinBaslik.Size = new Size(400, 24);
            lblSttMetinBaslik.Text = "Dönüştürülen Konuşma Metni:";
            lblSttMetinBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // rtbSttMetin
            rtbSttMetin.BackColor = Color.FromArgb(248, 250, 252);
            rtbSttMetin.BorderStyle = BorderStyle.FixedSingle;
            rtbSttMetin.Dock = DockStyle.Fill;
            rtbSttMetin.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            rtbSttMetin.ForeColor = Color.FromArgb(15, 23, 42);
            rtbSttMetin.Margin = new Padding(0, 2, 0, 4);

            // lblGecmisBaslik
            lblGecmisBaslik.AutoEllipsis = true;
            lblGecmisBaslik.Dock = DockStyle.Fill;
            lblGecmisBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblGecmisBaslik.ForeColor = Color.FromArgb(51, 65, 85);
            lblGecmisBaslik.Size = new Size(400, 24);
            lblGecmisBaslik.Text = "Zaman Damgalı Konuşma Tanıma Geçmişi (Toplam: 0):";
            lblGecmisBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // lstTanimaGecmisi
            lstTanimaGecmisi.BackColor = Color.FromArgb(248, 250, 252);
            lstTanimaGecmisi.BorderStyle = BorderStyle.FixedSingle;
            lstTanimaGecmisi.Dock = DockStyle.Fill;
            lstTanimaGecmisi.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lstTanimaGecmisi.ForeColor = Color.FromArgb(15, 23, 42);
            lstTanimaGecmisi.HorizontalScrollbar = true;
            lstTanimaGecmisi.IntegralHeight = false;
            lstTanimaGecmisi.Margin = new Padding(0, 2, 0, 0);

            // lblAltBilgi
            lblAltBilgi.AutoEllipsis = true;
            lblAltBilgi.Dock = DockStyle.Fill;
            lblAltBilgi.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblAltBilgi.ForeColor = Color.FromArgb(100, 116, 139);
            lblAltBilgi.Size = new Size(1000, 22);
            lblAltBilgi.Text = "YMH 219 Nesne Tabanlı Programlama - System.Speech Uygulaması";
            lblAltBilgi.TextAlign = ContentAlignment.MiddleLeft;

            // MainForm
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1124, 670);
            Controls.Add(tlpAnaGovde);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            MinimumSize = new Size(1040, 640);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH 219 - Metinden Sese ve Sesten Metne Uygulaması";
            Load += MainForm_Load;

            tlpAnaGovde.ResumeLayout(false);
            tlpAnaGovde.PerformLayout();
            pnlDurumSeridi.ResumeLayout(false);
            tlpIcerik.ResumeLayout(false);
            grpTts.ResumeLayout(false);
            tlpTts.ResumeLayout(false);
            tlpTts.PerformLayout();
            tlpTtsAyarlar.ResumeLayout(false);
            tlpTtsAyarlar.PerformLayout();
            ((ISupportInitialize)trkSesHizi).EndInit();
            ((ISupportInitialize)trkSesSeviyesi).EndInit();
            tlpTtsButonlar.ResumeLayout(false);
            tlpTtsButonlar.PerformLayout();
            grpStt.ResumeLayout(false);
            tlpStt.ResumeLayout(false);
            tlpStt.PerformLayout();
            tlpSttAyarlar.ResumeLayout(false);
            tlpSttAyarlar.PerformLayout();
            tlpSttButonlar.ResumeLayout(false);
            tlpSttButonlar.PerformLayout();
            ResumeLayout(false);
        }
    }
}
