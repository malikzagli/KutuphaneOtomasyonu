using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using KutuphaneOtomasyonu.Data;
using KutuphaneOtomasyonu.Models;

namespace KutuphaneOtomasyonu
{
    public partial class FormEmanet : Form
    {
        KutuphaneContext db = new KutuphaneContext();

        ComboBox cmbUye = new ComboBox();
        ComboBox cmbKitap = new ComboBox();
        TextBox txtId = new TextBox();

        Button btnEkle;
        Button btnSil;
        Button btnUyeKitap;
        Button btnTeslim;
        Button btnEnCokAlanUye;

        Label lblSonuc = new Label();
        DataGridView grid = new DataGridView();

        public FormEmanet()
        {
            InitializeForm();
            CreateLayout();
            LoadData();
            LoadCombos();
        }

        private void InitializeForm()
        {
            Text = "Emanet Yönetimi";
            Size = new Size(900, 550);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
        }

        private void CreateLayout()
        {
            Label title = new Label
            {
                Text = "Emanet İşlemleri",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Top = 10,
                Left = 10,
                AutoSize = true
            };

            int top = 60;

            CreateField("Üye", cmbUye, ref top);
            CreateField("Kitap", cmbKitap, ref top);
            CreateField("Emanet ID (Sil)", txtId, ref top);

            // BUTTONS
            btnEkle = CreateButton("Ekle", 250);
            btnSil = CreateButton("Sil", 320);
            btnUyeKitap = CreateButton("Üyenin Kitapları (LINQ)", 390);
            btnTeslim = CreateButton("Teslim Edilmeyen (LINQ)", 450);
            btnEnCokAlanUye = CreateButton("En Çok Kitap Alan Üye (LINQ)", 510);

            btnEkle.Click += BtnEkle_Click;
            btnSil.Click += BtnSil_Click;
            btnUyeKitap.Click += BtnUyeKitap_Click;
            btnTeslim.Click += BtnTeslim_Click;
            btnEnCokAlanUye.Click += BtnEnCokAlanUye_Click;

            // LABEL
            lblSonuc.Top = 280;
            lblSonuc.Left = 300;
            lblSonuc.Width = 550;
            lblSonuc.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            // GRID
            grid.Top = 60;
            grid.Left = 300;
            grid.Width = 550;
            grid.Height = 200;
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Controls.Add(title);
            Controls.Add(lblSonuc);
            Controls.AddRange(new Control[]
            {
                cmbUye, cmbKitap, txtId,
                btnEkle, btnSil, btnUyeKitap, btnTeslim, btnEnCokAlanUye,
                grid
            });
        }

        private void CreateField(string label, Control ctrl, ref int top)
        {
            Controls.Add(new Label
            {
                Text = label,
                Top = top,
                Left = 20,
                Width = 150
            });

            ctrl.Top = top;
            ctrl.Left = 180;
            ctrl.Width = 100;

            top += 35;
        }

        private Button CreateButton(string text, int top)
        {
            return new Button
            {
                Text = text,
                Top = top,
                Left = 20,
                Width = 260,
                Height = 30,
                BackColor = Color.DarkSlateBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
        }

        private void LoadCombos()
        {
            cmbUye.DataSource = db.Uyeler.ToList();
            cmbUye.DisplayMember = "Ad";
            cmbUye.ValueMember = "UyeId";

            cmbKitap.DataSource = db.Kitaplar.ToList();
            cmbKitap.DisplayMember = "KitapAdi";
            cmbKitap.ValueMember = "KitapId";
        }

        private void LoadData()
        {
            grid.DataSource = db.Emanetler
                .Select(x => new
                {
                    x.EmanetId,
                    Uye = x.Uye.Ad,
                    Kitap = x.Kitap.KitapAdi,
                    x.AlisTarihi,
                    x.IadeTarihi
                })
                .ToList();
        }

        // ================= CRUD =================

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            db.Emanetler.Add(new Emanet
            {
                UyeId = (int)cmbUye.SelectedValue,
                KitapId = (int)cmbKitap.SelectedValue,
                AlisTarihi = DateTime.Now
            });

            db.SaveChanges();
            LoadData();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id)) return;

            var em = db.Emanetler.Find(id);
            if (em == null) return;

            db.Emanetler.Remove(em);
            db.SaveChanges();
            LoadData();
        }

        // ================= LINQ 1 =================
        private void BtnUyeKitap_Click(object sender, EventArgs e)
        {
            var kitaplar = db.Emanetler
                .Where(x => x.UyeId == (int)cmbUye.SelectedValue)
                .Select(x => x.Kitap.KitapAdi)
                .ToList();

            lblSonuc.Text = "Üyenin kitapları: " + string.Join(", ", kitaplar);
        }

        // ================= LINQ 2 =================
        private void BtnTeslim_Click(object sender, EventArgs e)
        {
            int sayi = db.Emanetler
                .Count(x => x.IadeTarihi == null);

            lblSonuc.Text = $"Teslim edilmeyen kitap sayısı: {sayi}";
        }

        // ================= LINQ 3 =================
        private void BtnEnCokAlanUye_Click(object sender, EventArgs e)
        {
            var sonuc = db.Emanetler
                .GroupBy(x => x.Uye.Ad)
                .Select(x => new
                {
                    Uye = x.Key,
                    KitapSayisi = x.Count()
                })
                .OrderByDescending(x => x.KitapSayisi)
                .FirstOrDefault();

            if (sonuc != null)
            {
                lblSonuc.Text = $"En çok kitap alan üye: {sonuc.Uye} ({sonuc.KitapSayisi} kitap)";
            }
        }
    }
}