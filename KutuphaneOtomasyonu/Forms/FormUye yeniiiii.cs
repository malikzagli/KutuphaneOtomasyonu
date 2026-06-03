using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using KutuphaneOtomasyonu.Data;
using KutuphaneOtomasyonu.Models;

namespace KutuphaneOtomasyonu.Forms
{
    public partial class FormUye : Form
    {
        KutuphaneContext db = new KutuphaneContext();

        // Inputs
        TextBox txtId = new TextBox();
        TextBox txtAd = new TextBox();
        TextBox txtSoyad = new TextBox();
        TextBox txtTelefon = new TextBox();

        // Buttons
        Button btnEkle = new Button();
        Button btnGuncelle = new Button();
        Button btnSil = new Button();

        // Grid
        DataGridView grid = new DataGridView();

        public FormUye()
        {
            InitializeForm();
            CreateLayout();
            LoadData();
        }

        private void InitializeForm()
        {
            Text = "Üye İşlemleri";
            Size = new Size(800, 500);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
        }

        private void CreateLayout()
        {
            // ===== LABEL + INPUT PANEL =====
            Label lblTitle = new Label
            {
                Text = "Üye Yönetimi",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Top = 10,
                Left = 10
            };

            int left = 20;
            int top = 60;

            CreateField("ID (Güncelle/Sil)", txtId, ref top);
            CreateField("Ad", txtAd, ref top);
            CreateField("Soyad", txtSoyad, ref top);
            CreateField("Telefon", txtTelefon, ref top);

            // ===== BUTTONS =====
            btnEkle = CreateButton("Ekle", 250);
            btnGuncelle = CreateButton("Güncelle", 330);
            btnSil = CreateButton("Sil", 410);

            btnEkle.Click += BtnEkle_Click;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnSil.Click += BtnSil_Click;

            // ===== GRID =====
            grid.Top = 60;
            grid.Left = 300;
            grid.Width = 460;
            grid.Height = 380;
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            Controls.Add(lblTitle);
            Controls.AddRange(new Control[]
            {
                txtId, txtAd, txtSoyad, txtTelefon,
                btnEkle, btnGuncelle, btnSil,
                grid
            });
        }

        private void CreateField(string labelText, TextBox txt, ref int top)
        {
            Label lbl = new Label
            {
                Text = labelText,
                Top = top,
                Left = 20,
                Width = 150,
                Font = new Font("Segoe UI", 9)
            };

            txt.Top = top;
            txt.Left = 180;
            txt.Width = 100;

            top += 35;

            Controls.Add(lbl);
        }

        private Button CreateButton(string text, int top)
        {
            return new Button
            {
                Text = text,
                Top = top,
                Left = 20,
                Width = 260,
                Height = 35,
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
        }

        private void LoadData()
        {
            grid.DataSource = db.Uyeler.ToList();
        }

        // ===== CRUD =====
        private void BtnEkle_Click(object sender, EventArgs e)
        {
            db.Uyeler.Add(new Uye
            {
                Ad = txtAd.Text,
                Soyad = txtSoyad.Text,
                Telefon = txtTelefon.Text
            });

            db.SaveChanges();
            LoadData();
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text?.Trim(), out int id))
            {
                MessageBox.Show("Lütfen geçerli bir Üye ID'si seçin veya girin.", "Geçersiz ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtId.Focus();
                return;
            }

            var u = db.Uyeler.Find(id);
            if (u == null)
            {
                MessageBox.Show("Belirtilen ID ile üye bulunamadı.", "Üye Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            u.Ad = txtAd.Text;
            u.Soyad = txtSoyad.Text;
            u.Telefon = txtTelefon.Text;

            db.SaveChanges();
            LoadData();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txtId.Text);

            var u = db.Uyeler.Find(id);
            if (u == null) return;

            db.Uyeler.Remove(u);
            db.SaveChanges();
            LoadData();
        }
    }
}