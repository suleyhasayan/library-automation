using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace kütüphaneotomasyonv2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        uyeDBcontext db = new uyeDBcontext();

        private void btn_sil_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult sonuc = MessageBox.Show(
                            "Silmek istediğinize emin misiniz?",
                            "Silme Onayı",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                if (sonuc == DialogResult.Yes)
                {
                    if (dataGridView1.CurrentRow != null)
                    {
                        int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["uye_id"].Value);
                        uye uye = db.uyes.Find(selectedId);
                        if (uye != null)
                        {
                            db.uyes.Remove(uye);
                            db.SaveChanges();
                            MessageBox.Show("üye Silindi!");
                            btn_listele.PerformClick();

                        }
                    }
                    }

                }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata = {ex.Message}");
            }

        }

        private void btn_listele_Click(object sender, EventArgs e)
        {


            try
            {
                var uyes = db.uyes.ToList();
                dataGridView1.DataSource = uyes;

                // Sütun başlıklarını değiştirme
                dataGridView1.Columns["uye_id"].HeaderText = "Uye id";
                dataGridView1.Columns["uye_ad"].HeaderText = "Üye Adı";
                dataGridView1.Columns["uye_soyad"].HeaderText = "Üye Soyadı";
                dataGridView1.Columns["uye_telefon"].HeaderText = "Üye Telefon";


                dataGridView1.Columns["uye_id"].Visible = false;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata = {ex.Message}");

            }


        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            try
            {
                uye newuye = new uye()
                {
                    uye_ad = txt_isim.Text,
                    uye_soyad = txt_soyisim.Text,
                    uye_telefon = txt_telefon.Text
                };
                db.uyes.Add(newuye);
                db.SaveChanges();

                MessageBox.Show("Yeni Üye Eklendi!");
                btn_listele.PerformClick();

            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata = {ex.Message}");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            {
                txt_isim.Text = dataGridView1.Rows[e.RowIndex].Cells["uye_ad"].Value.ToString();
                txt_soyisim.Text = dataGridView1.Rows[e.RowIndex].Cells["uye_soyad"].Value.ToString();
                txt_telefon.Text = dataGridView1.Rows[e.RowIndex].Cells["uye_telefon"].Value.ToString();
            }

        }

        private void btn_guncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["uye_id"].Value);
                    uye uye = db.uyes.Find(selectedId);
                    if (uye != null)
                    {
                        uye.uye_ad = txt_isim.Text;
                        uye.uye_soyad = txt_soyisim.Text;
                        uye.uye_telefon = txt_telefon.Text;
                        db.SaveChanges();
                        MessageBox.Show("üye güncellendi!");
                        btn_listele.PerformClick();
                    }

                }
                {

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata = {ex.Message}");
            }

        }

        private void btn_form_uk_Click(object sender, EventArgs e)
        {
            form_uyekitap form_uk = new form_uyekitap();
            this.Hide();
            form_uk.ShowDialog();
            this.Close();
        }

        private void btnUyeKitap_Click(object sender, EventArgs e)
        {
            form_uyekitap uyeForm = new form_uyekitap(); // Form2'yi oluştur
            uyeForm.Show(); // Form2'yi göster
            this.Hide();    // Form1'i gizle (veya this.Close();)
        }


        private void button2_Click(object sender, EventArgs e)
        {
            {
                form_uyekitap form_uyekitap = new form_uyekitap(); // Form2 nesnesi oluştur
                form_uyekitap.Show();              // Form2'yi aç
                this.Hide();               // Form1'i gizle (isteğe bağlı)
            }
        }

        private void btn_form_cp_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
