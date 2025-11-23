using System;
using System.Data;
using System.Data.Entity; // Include için gerekli
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace kütüphaneotomasyonv2
{
    public partial class form_uyekitap : Form
    {
        public form_uyekitap()
        {
            InitializeComponent();
        }

        // Veritabanı context’i
        uyeDBcontext db = new uyeDBcontext();

        private void form_uyekitap_Load(object sender, EventArgs e)
        {

            try
            {
                combo_uye.DataSource = db.uyes
                .OrderBy(c => c.uye_ad)
                .Select(c => new
                {
                    c.uye_id,
                    FullName = c.uye_ad + " " + c.uye_soyad
                })
                .ToList();
                combo_uye.DisplayMember = "FullName";
                combo_uye.ValueMember = "uye_id";

                combo_kitap.DataSource = db.kitaps

                    .OrderBy(p => p.kitap_id)
                    .Select(p => new
                    {
                        p.kitap_id,
                        kitapInfo = p.kitap_id + " - " + p.kitap_alma_tarih + "₺ (" + p.kitap_id + ")"
                    }).ToList();
                combo_kitap.DisplayMember = "kitapInfo";
                combo_kitap.ValueMember = "kitap_id";
                btn_listele.PerformClick();
            }
            catch (Exception ex)
            { MessageBox.Show($"Hata = {ex.Message}"); }


        }

        // Form1'e geçiş butonu (btn_form_uye)
        private void btn_form_uye_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide(); // ya da this.Close();
        }

        // Listeleme butonu (btn_listele)
        private void btn_listele_Click(object sender, EventArgs e)
        {
            try
            {
                var list = db.uyekitaps
                  .Include(uk => uk.uye)
                   .Include(uk => uk.kitap)
                   .Select(uk => new
                   {
                       uk.uyekitap_id,
                       UyeAdi = uk.uye.uye_ad,
                       UyeSoyadi = uk.uye.uye_soyad,
                       Kitapid = uk.kitap.kitap_id,
                       Kitap_alma_tarihi = uk.kitap.kitap_alma_tarih
                   })
                      .ToList();

                dataGridView1.DataSource = list;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.Columns["uyekitap_id"].Visible = false;


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata = {ex.Message}");
            }
        }




        // Silme butonu örneği (btn_sil)
        private void btn_sil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CusPro_Id"].Value);
                var silinecek = db.uyekitaps.Find(id);

                if (silinecek != null)
                {
                    db.uyekitaps.Remove(silinecek);
                    db.SaveChanges();
                    MessageBox.Show("Kayıt silindi.");

                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                // Seçilen satırdaki CusPro_Id değerini alıyoruz
                int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["uyekitap_id"].Value);

                // İlgili veritabanı kaydını buluyoruz
                var recordToDelete = db.uyekitaps.Find(selectedId);

                if (recordToDelete != null)
                {
                    // Kaydı siliyoruz
                    db.uyekitaps.Remove(recordToDelete);
                    db.SaveChanges();

                    MessageBox.Show("Kayıt başarıyla silindi.");


                    btn_listele.PerformClick();
                }
                else
                {
                    MessageBox.Show("Kayıt bulunamadı.");
                }

            }
        }



        private void combo_uye_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Gerekirse combobox işlemleri
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Gerekirse
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radioButton1.Checked)
                {
                    var result = db.uyekitaps
                         .GroupBy(cp => new
                         {
                             cp.uye.uye_id,
                             cp.uye.uye_ad,
                             cp.uye.uye_soyad
                         })

                         .Select(g => new
                         {
                             FullName = g.Key.uye_ad + " " + g.Key.uye_soyad,
                             TotalCount = g.Count()
                         })
                         .OrderByDescending(x => x.TotalCount)
                         .FirstOrDefault();
                    if (result != null)
                    {
                        label1.Text = $"{result.FullName} {result.TotalCount} ürün almış";
                    }
                    else
                    { label1.Text = "Kayıt bulunamadı."; }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata = {ex.Message}");

            }

        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            try

            {   // ComboBox'lardan seçilen ID'lerini alıyoruz
                int selectedCustomerId = (int)combo_uye.SelectedValue;
                int selectedProductId = (int)combo_kitap.SelectedValue;

                // Yeni CustomerProduct nesnesi oluşturuyoruz
                var newRecord = new uyekitap
                {
                    uye_id = selectedCustomerId,
                    kitap_id = selectedProductId
                };
                // CustomerProduct tablosuna yeni kaydımızı ekliyoruz
                db.uyekitaps.Add(newRecord);
                db.SaveChanges();

                MessageBox.Show("Kayıt başarıyla eklendi.");

                // Listeleme işleminin tanımlı olduğu btn_listele'nin kodlarını çalıştırıyoruz
                btn_listele.PerformClick();
            }
            
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.InnerException?.InnerException?.Message);
            } 
        }

    }
}












