using KutuphaneOtomasyonu.Forms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public partial class Form1 : Form
    {
        private Button btnUyeler;
        private Button btnKitaplar;
        private Button btnEmanet;

        public Form1()
        {
            InitializeForm();
            CreateButtons();
        }

        private void InitializeForm()
        {
            Text = "Ana Menü";
            Size = new Size(400, 300);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // Arka plan rengi
            BackColor = Color.FromArgb(245, 245, 245);
        }

        private void CreateButtons()
        {
            btnUyeler = CreateButton("Üyeler", 60);
            btnKitaplar = CreateButton("Kitaplar", 110);
            btnEmanet = CreateButton("Emanet", 160);

            btnUyeler.Click += (s, e) => new FormUye().Show();
            btnKitaplar.Click += (s, e) => new FormKitap().Show();
            btnEmanet.Click += (s, e) => new FormEmanet().Show();

            Controls.Add(btnUyeler);
            Controls.Add(btnKitaplar);
            Controls.Add(btnEmanet);
        }

        private Button CreateButton(string text, int top)
        {
            return new Button
            {
                Text = text,
                Width = 200,
                Height = 35,
                Top = top,
                Left = (ClientSize.Width - 200) / 2,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // Ortalamayı resize sırasında korur
            if (btnUyeler != null)
            {
                btnUyeler.Left = (ClientSize.Width - btnUyeler.Width) / 2;
                btnKitaplar.Left = (ClientSize.Width - btnKitaplar.Width) / 2;
                btnEmanet.Left = (ClientSize.Width - btnEmanet.Width) / 2;
            }
        }
    }
}