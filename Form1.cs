using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KutuphaneYonetimSistemi
{
    public partial class Form1 : Form
    {
        // Veritabanı bağlantı cümleniz. (Sunucu adınız 'LUI' olarak ayarlandı)
        private const string connectionString = "Data Source=LUI; Initial Catalog=KutuphaneDB; Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        // Form ilk yüklendiğinde tüm listeleri doldurur.
        private void Form1_Load_1(object sender, EventArgs e)
        {
            TumListeleriGuncelle();
        }

        /// <summary>
        /// Tüm listeleri ve açılır kutuları tek seferde günceller.
        /// </summary>
        private void TumListeleriGuncelle()
        {
            KitaplariListele();
            UyeleriListele();
            OduncListesiniGuncelle();
            ComboBoxlariDoldur();
            // İstatistikler (Bonus) buradan kaldırıldı.
        }

        #region Kitap İşlemleri
        /// <summary>
        /// Kitaplar tablosundaki tüm verileri listeler. (Arama ve sıralama yok - En stabil hali)
        /// </summary>
        private void KitaplariListele(string aramaMetni = "") // aramaMetni parametresi burada, ancak kullanılmıyor.
        {
            // Arama ve sıralama kodları kaldırıldı.
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                try
                {
                    string sorgu = "SELECT * FROM Kitaplar"; // Sıralama (ORDER BY) kaldırıldı.
                    SqlDataAdapter adapter = new SqlDataAdapter(sorgu, baglanti);
                    DataTable kitapTablosu = new DataTable();
                    adapter.Fill(kitapTablosu);
                    dataGridViewKitaplar.DataSource = kitapTablosu;
                    // Görsel hata düzeltmeleri (Refresh, Visible vb.) kaldırıldı.
                }
                catch (Exception ex) { MessageBox.Show("Kitaplar listelenirken bir hata oluştu: " + ex.Message); }
            }
        }

        /// <summary>
        /// Arama kutusu. (İşlevselliği kaldırıldı, sadece metot duruyor)
        /// </summary>
        private void txtArama_TextChanged_1(object sender, EventArgs e)
        {
            // Arama fonksiyonu (KitaplariListele(txtArama.Text)) stabilite için kaldırıldı.
            // En stabil hale dönmek için burayı boş bırakıyoruz.
        }

        /// <summary>
        /// Yeni kitap ekler.
        /// </summary>
        private void btnKitapEkle_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKitapAdi.Text) || string.IsNullOrWhiteSpace(txtYazar.Text))
            {
                MessageBox.Show("Lütfen Kitap Adı ve Yazar alanlarını doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = "INSERT INTO Kitaplar (KitapAdi, Yazar, Durum) VALUES (@kitapAdi, @yazar, @durum)";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@kitapAdi", txtKitapAdi.Text);
                    komut.Parameters.AddWithValue("@yazar", txtYazar.Text);
                    komut.Parameters.AddWithValue("@durum", "Rafta");
                    komut.ExecuteNonQuery();

                    MessageBox.Show("Kitap başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TumListeleriGuncelle();
                    TextBoxlariTemizle();
                }
                catch (Exception ex) { MessageBox.Show("Kitap eklenirken bir hata oluştu: " + ex.Message); }
            }
        }

        /// <summary>
        /// Seçili kitabı siler.
        /// </summary>
        private void btnKitapSil_Click_1(object sender, EventArgs e)
        {
            if (dataGridViewKitaplar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek için bir kitap seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Seçili kitabı silmek istediğinizden emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.No)
            {
                return;
            }

            try
            {
                int seciliKitapID = Convert.ToInt32(dataGridViewKitaplar.CurrentRow.Cells["ID"].Value);

                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    baglanti.Open();
                    string sorgu = "DELETE FROM Kitaplar WHERE ID = @id";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@id", seciliKitapID);
                    komut.ExecuteNonQuery();

                    MessageBox.Show("Kitap başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TumListeleriGuncelle();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("FK_Odunc_Kitaplar"))
                {
                    MessageBox.Show("Bu kitap şu anda bir üyeye ödünç verildiği için silinemez! Önce iade alınmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Kitap silinirken bir veritabanı hatası oluştu: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap silinirken bir hata oluştu: " + ex.Message);
            }
        }

        /// <summary>
        /// Kitap ekleme/silme sonrası metin kutularını temizler.
        /// </summary>
        private void TextBoxlariTemizle()
        {
            txtKitapAdi.Clear();
            txtYazar.Clear();
        }
        #endregion

        #region Üye İşlemleri
        /// <summary>
        /// Üyeler tablosundaki tüm üyeleri listeler. (Sıralama yok - En stabil hali)
        /// </summary>
        private void UyeleriListele()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                try
                {
                    string sorgu = "SELECT * FROM Uyeler"; // Sıralama (ORDER BY) kaldırıldı.
                    SqlDataAdapter adapter = new SqlDataAdapter(sorgu, baglanti);

                    DataTable uyeTablosu = new DataTable();
                    adapter.Fill(uyeTablosu);
                    dataGridViewUyeler.DataSource = uyeTablosu;
                    // Görsel hata düzeltmeleri kaldırıldı.
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Üyeler listelenirken bir hata oluştu: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Yeni üye ekler.
        /// </summary>
        private void btnUyeEkle_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUyeAdSoyad.Text) || string.IsNullOrWhiteSpace(txtUyeTelefon.Text))
            {
                MessageBox.Show("Lütfen Ad Soyad ve Telefon alanlarını doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = "INSERT INTO Uyeler (AdSoyad, Telefon, KayitTarihi) VALUES (@adSoyad, @telefon, @kayitTarihi)";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@adSoyad", txtUyeAdSoyad.Text);
                    komut.Parameters.AddWithValue("@telefon", txtUyeTelefon.Text);
                    komut.Parameters.AddWithValue("@kayitTarihi", DateTime.Now);
                    komut.ExecuteNonQuery();

                    MessageBox.Show("Üye başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TumListeleriGuncelle();
                    txtUyeAdSoyad.Clear();
                    txtUyeTelefon.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Üye eklenirken bir hata oluştu: " + ex.Message);
                }
            }
        }
        #endregion

        #region Ödünç İşlemleri
        /// <summary>
        /// Hem Üye hem de Kitap ComboBox'larını (açılır listeler) güncel verilerle doldurur.
        /// </summary>
        private void ComboBoxlariDoldur()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                try
                {
                    // Üye ComboBox'ını doldur (Sıralama yok)
                    SqlDataAdapter uyeAdapter = new SqlDataAdapter("SELECT ID, AdSoyad FROM Uyeler", baglanti);
                    DataTable uyeTablosu = new DataTable();
                    uyeAdapter.Fill(uyeTablosu);
                    cmbUyeler.DataSource = uyeTablosu;
                    cmbUyeler.DisplayMember = "AdSoyad";
                    cmbUyeler.ValueMember = "ID";

                    // Kitap ComboBox'ını doldur (Sadece raftakiler, sıralama yok)
                    SqlDataAdapter kitapAdapter = new SqlDataAdapter("SELECT ID, KitapAdi FROM Kitaplar WHERE Durum = 'Rafta'", baglanti);
                    DataTable kitapTablosu = new DataTable();
                    kitapAdapter.Fill(kitapTablosu);
                    cmbKitaplar.DataSource = kitapTablosu;
                    cmbKitaplar.DisplayMember = "KitapAdi";
                    cmbKitaplar.ValueMember = "ID";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Listeler doldurulurken hata oluştu: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Şu anda kimde hangi kitapların olduğunu gösteren listeyi günceller.
        /// </summary>
        private void OduncListesiniGuncelle()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                try
                {
                    string sorgu = @"
                        SELECT 
                            O.ID, 
                            U.AdSoyad, 
                            K.KitapAdi, 
                            O.OduncTarihi 
                        FROM Odunc AS O
                        JOIN Uyeler AS U ON O.UyeID = U.ID
                        JOIN Kitaplar AS K ON O.KitapID = K.ID
                        WHERE O.IadeTarihi IS NULL";

                    SqlDataAdapter adapter = new SqlDataAdapter(sorgu, baglanti);
                    DataTable oduncTablosu = new DataTable();
                    adapter.Fill(oduncTablosu);
                    dataGridViewOdunc.DataSource = oduncTablosu;
                    // Görsel hata düzeltmeleri kaldırıldı.
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ödünç listesi güncellenirken hata oluştu: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Seçilen üyeye, seçilen kitabı ödünç verir.
        /// </summary>
        private void btnOduncVer_Click_1(object sender, EventArgs e)
        {
            if (cmbUyeler.SelectedValue == null || cmbKitaplar.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir üye ve bir kitap seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int uyeID = (int)cmbUyeler.SelectedValue;
            int kitapID = (int)cmbKitaplar.SelectedValue;

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                SqlTransaction transaction = null;
                try
                {
                    baglanti.Open();
                    transaction = baglanti.BeginTransaction();

                    // Kural Kontrolü: Üyenin elinde kaç kitap var?
                    string kuralSorgu = "SELECT COUNT(*) FROM Odunc WHERE UyeID = @uyeID AND IadeTarihi IS NULL";
                    SqlCommand kuralKomut = new SqlCommand(kuralSorgu, baglanti, transaction);
                    kuralKomut.Parameters.AddWithValue("@uyeID", uyeID);
                    int eldekiKitapSayisi = (int)kuralKomut.ExecuteScalar();

                    if (eldekiKitapSayisi >= 2)
                    {
                        MessageBox.Show("Bu üye zaten 2 kitap almış. Daha fazla kitap alamaz.", "Kural İhlali", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        transaction.Rollback();
                        return;
                    }

                    // 1. İşlem: Kitabı Ödünç tablosuna ekle
                    string oduncSorgu = "INSERT INTO Odunc (UyeID, KitapID, OduncTarihi) VALUES (@uyeID, @kitapID, @tarih)";
                    SqlCommand oduncKomut = new SqlCommand(oduncSorgu, baglanti, transaction);
                    oduncKomut.Parameters.AddWithValue("@uyeID", uyeID);
                    oduncKomut.Parameters.AddWithValue("@kitapID", kitapID);
                    oduncKomut.Parameters.AddWithValue("@tarih", DateTime.Now);
                    oduncKomut.ExecuteNonQuery();

                    // 2. İşlem: Kitabın durumunu "Ödünçte" yap
                    string durumSorgu = "UPDATE Kitaplar SET Durum = 'Ödünçte' WHERE ID = @kitapID";
                    SqlCommand durumKomut = new SqlCommand(durumSorgu, baglanti, transaction);
                    durumKomut.Parameters.AddWithValue("@kitapID", kitapID);
                    durumKomut.ExecuteNonQuery();

                    transaction.Commit();
                    MessageBox.Show("Kitap başarıyla ödünç verildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TumListeleriGuncelle();
                }
                catch (Exception ex)
                {
                    try { transaction?.Rollback(); } catch { }
                    MessageBox.Show("Ödünç verme işleminde hata: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Seçili ödünç kaydını iade alır.
        /// </summary>
        private void btnIadeAl_Click_1(object sender, EventArgs e)
        {
            if (dataGridViewOdunc.CurrentRow == null)
            {
                MessageBox.Show("Lütfen iade almak için bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int oduncID = (int)dataGridViewOdunc.CurrentRow.Cells["ID"].Value;

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                SqlTransaction transaction = null;
                try
                {
                    baglanti.Open();
                    transaction = baglanti.BeginTransaction();

                    // 1. İşlem: Kitabın ID'sini bul
                    string kitapIdSorgu = "SELECT KitapID FROM Odunc WHERE ID = @oduncID";
                    SqlCommand kitapIdKomut = new SqlCommand(kitapIdSorgu, baglanti, transaction);
                    kitapIdKomut.Parameters.AddWithValue("@oduncID", oduncID);
                    int kitapID = (int)kitapIdKomut.ExecuteScalar();

                    // 2. İşlem: Ödünç kaydına iade tarihi ekle
                    string iadeSorgu = "UPDATE Odunc SET IadeTarihi = @tarih WHERE ID = @oduncID";
                    SqlCommand iadeKomut = new SqlCommand(iadeSorgu, baglanti, transaction);
                    iadeKomut.Parameters.AddWithValue("@tarih", DateTime.Now);
                    iadeKomut.Parameters.AddWithValue("@oduncID", oduncID);
                    iadeKomut.ExecuteNonQuery();

                    // 3. İşlem: Kitabın durumunu "Rafta" yap
                    string durumSorgu = "UPDATE Kitaplar SET Durum = 'Rafta' WHERE ID = @kitapID";
                    SqlCommand durumKomut = new SqlCommand(durumSorgu, baglanti, transaction);
                    durumKomut.Parameters.AddWithValue("@kitapID", kitapID);
                    durumKomut.ExecuteNonQuery();

                    transaction.Commit();
                    MessageBox.Show("Kitap başarıyla iade alındı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TumListeleriGuncelle();
                }
                catch (Exception ex)
                {
                    try { transaction?.Rollback(); } catch { }
                    MessageBox.Show("İade işleminde hata: " + ex.Message);
                }
            }
        }
        #endregion

        // Bonus özellikler (İstatistik ve Arama) stabilite için kaldırıldı.

        // --- TASARIMCI HATASI DÜZELTMESİ ---
        // Bu boş metot, Form1.Designer.cs dosyasının hata vermemesi için gereklidir.
        // Olay, muhtemelen bonus özellikleri eklerken tasarımcıda oluşturuldu.
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // İçi boş kalabilir, bir işlevi yok. Sadece tasarımcının çökmesini engelliyor.
        }
    }
}