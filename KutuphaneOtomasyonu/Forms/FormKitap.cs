using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using KutuphaneOtomasyonu.Data;
using KutuphaneOtomasyonu.Models;

namespace KutuphaneOtomasyonu
{
    public class FormKitap : Form
    {
        KutuphaneContext db = new KutuphaneContext();

        TextBox txtId = new TextBox();
        TextBox txtAd = new TextBox();
        TextBox txtYazar = new TextBox();
        TextBox txtSayfa = new TextBox(); // 🔥 YENİ

        Button btnEkle;
        Button btnGuncelle;
        Button btnSil;

        DataGridView grid = new DataGridView();

        public FormKitap()
        {
            InitializeForm();
            CreateLayout();
            LoadData();
        }

        private void InitializeForm()
        {
            Text = "Kitap Yönetimi";
            Size = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
        }

        private void CreateLayout()
        {
            Label title = new Label
            {
                Text = "Kitap Yönetimi",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Top = 10,
                Left = 10
            };

            int top = 70;

            CreateField("ID (Güncelle/Sil)", txtId, ref top);
            CreateField("Kitap Adı", txtAd, ref top);
            CreateField("Yazar", txtYazar, ref top);
            CreateField("Sayfa Sayısı", txtSayfa, ref top); // 🔥 YENİ ALAN

            // ================= BUTTONS =================
            btnEkle = CreateButton("Ekle", 300);
            btnGuncelle = CreateButton("Güncelle", 360);
            btnSil = CreateButton("Sil", 420);

            btnEkle.Click += BtnEkle_Click;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnSil.Click += BtnSil_Click;

            // ================= GRID =================
            grid.Top = 70;
            grid.Left = 350;
            grid.Width = 600;
            grid.Height = 450;

            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            Controls.Add(title);
            Controls.AddRange(new Control[]
            {
                txtId, txtAd, txtYazar, txtSayfa,
                btnEkle, btnGuncelle, btnSil,
                grid
            });
        }

        private void CreateField(string labelText, TextBox txt, ref int top)
        {
            Controls.Add(new Label
            {
                Text = labelText,
                Top = top,
                Left = 20,
                Width = 150,
                Font = new Font("Segoe UI", 10)
            });

            txt.Top = top;
            txt.Left = 200;
            txt.Width = 130;

            top += 40;

            Controls.Add(txt);
        }

        private Button CreateButton(string text, int top)
        {
            return new Button
            {
                Text = text,
                Top = top,
                Left = 20,
                Width = 300,
                Height = 35,
                BackColor = Color.DarkSlateBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
        }

        private void LoadData()
        {
            grid.DataSource = db.Kitaplar
                .Select(x => new
                {
                    x.KitapId,
                    x.KitapAdi,
                    x.Yazar,
                    x.SayfaSayisi // 🔥 GRID’E EKLENDİ
                })
                .ToList();
        }

        // ===== CRUD =====
        private void BtnEkle_Click(object sender, EventArgs e)
        {
            db.Kitaplar.Add(new Kitap
            {
                KitapAdi = txtAd.Text,
                Yazar = txtYazar.Text,
                SayfaSayisi = int.TryParse(txtSayfa.Text, out int s) ? s : 0
            });

            db.SaveChanges();
            LoadData();
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id)) return;

            var k = db.Kitaplar.Find(id);
            if (k == null) return;

            k.KitapAdi = txtAd.Text;
            k.Yazar = txtYazar.Text;
            k.SayfaSayisi = int.TryParse(txtSayfa.Text, out int s) ? s : k.SayfaSayisi;

            db.SaveChanges();
            LoadData();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id)) return;

            var k = db.Kitaplar.Find(id);
            if (k == null) return;

            db.Kitaplar.Remove(k);
            db.SaveChanges();
            LoadData();
        }
    }
}