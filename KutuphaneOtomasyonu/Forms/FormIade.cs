using System;
using System.Linq;
using System.Windows.Forms;
using KutuphaneOtomasyonu.Data;
using KutuphaneOtomasyonu.Models;

namespace KutuphaneOtomasyonu.Forms
{
    public class FormIade : Form
    {
        private KutuphaneContext db;
        private DataGridView dgv;
        private Button btnIade;

        public FormIade()
        {
            Text = "Kitap İade";
            Width = 800;
            Height = 450;

            dgv = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 350,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            btnIade = new Button
            {
                Text = "Seçiliyi İade Et",
                Dock = DockStyle.Bottom,
                Height = 40
            };

            btnIade.Click += BtnIade_Click;

            Controls.Add(dgv);
            Controls.Add(btnIade);

            Load += (s, e) =>
            {
                try
                {
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "LoadData Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
        }

        // Yeni constructor davranışı: db oluşturulurken hata alınırsa kullanıcıya göster
        public FormIade(): this(false)
        {
        }

        // Yardımcı ctor: varsa parametreli kullanımlar için
        private FormIade(bool dummy)
        {
            try
            {
                db = new KutuphaneContext();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "FormIade Başlatma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        private void LoadData()
        {
            // Verilen ve henüz iade edilmemiş emanetleri getir
            var list = db.Emanet
                .Where(x => x.IadeTarihi == null)
                .Select(x => new
                {
                    x.Id,
                    Kitap = x.Kitap != null ? x.Kitap.Ad : (x.KitapId.ToString()),
                    Uye = x.Uye != null ? (x.Uye.Ad + " " + x.Uye.Soyad) : x.UyeId.ToString(),
                    x.VerilisTarihi
                })
                .ToList();

            dgv.DataSource = list;
            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;
        }

        private void BtnIade_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Lütfen iade etmek istediğiniz satırı seçin.", "Seçim Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var idObj = dgv.CurrentRow.Cells["Id"].Value;
            if (idObj == null || !int.TryParse(idObj.ToString(), out int emanetId))
            {
                MessageBox.Show("Seçilen emanet kimliği geçersiz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var emanet = db.Emanet.Find(emanetId);
            if (emanet == null)
            {
                MessageBox.Show("Seçilen emanet veritabanında bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadData();
                return;
            }

            var confirm = MessageBox.Show("Seçili kitabı iade etmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            emanet.IadeTarihi = DateTime.Now;
            db.SaveChanges();

            MessageBox.Show("Kitap iade edildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (db != null)
                {
                    db.Dispose();
                    db = null;
                }
            }
            base.Dispose(disposing);
        }
    }
}
