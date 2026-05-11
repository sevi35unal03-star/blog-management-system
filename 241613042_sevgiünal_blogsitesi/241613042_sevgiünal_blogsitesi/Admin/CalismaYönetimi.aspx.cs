using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity.DTO.Concrete;
using Provider.Business.Abstract;
using Provider.Business.Concrete;
using Provider.Data.Concrate;

namespace _241613042_sevgiünal_blogsitesi.Admin
{
    public partial class CalismaYönetimi : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) // Sayfa ilk kez yükleniyorsa çalışır
            {
                LoadCalismaData();
            }
        }

        private void LoadCalismaData()
        {
            // Kendi servis katmanınımızı çağırıytoruz her sayfa için.
            ICalismalarimServices calismalarimService = new CalismalarimManager(new CalismalarimRepository());
            List<CalismaDTO> calismalar = calismalarimService.GetAll();

            // GridView'a veriyi bağla
            CalismaGridView.DataSource = calismalar;
            CalismaGridView.DataBind();
        }
        protected void btnCalismaEkle_Click(object sender, EventArgs e)
        {
            // DTO'yu Çalışma verileriyle doldur
            CalismaDTO yeniCalisma = new CalismaDTO
            {
                CalismaBaslik = txtYeniCalismaAd.Text,
                CalismaAciklama = txtYeniCalismaAciklama.Text,
                
            };
            //Dizayn Pattern (Tasarım Deseni) aslında standart çözüm şablonlarıdır. ve factory desing pattern ise Nesne oluşturma işlemini "new" anahtar kelimesiyle doğrudan yapmak yerine,
            //bu süreci tek bir merkezden (fabrika sınıfı üzerinden) yöneten desendir.
            //return new CalismalarimManager(new CalismalarimRepository()); gibi 
            // Servis katmanını çağırarak kaydet  Servis Layer Pattern
            ICalismalarimServices calismaService = new CalismalarimManager(new CalismalarimRepository());
            calismaService.Add(yeniCalisma);

            // Listeyi yenile
            LoadCalismaData();

            // Formu temizle
            txtYeniCalismaAd.Text = "";
            txtYeniCalismaAciklama.Text = "";
        }
        protected void CalismaGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            // GridView'dan ID'yi al (DataKeyNames="CalismalarimId" olarak ayarladığınız varsayılır)
            int calismaId = Convert.ToInt32(CalismaGridView.DataKeys[e.RowIndex].Value);

            // Servis katmanını kullanarak sil
            ICalismalarimServices calismaService = new CalismalarimManager(new CalismalarimRepository());
            calismaService.Delete(calismaId);

            // Silme sonrası listeyi yeniden yükle
            LoadCalismaData();
        }
        // Satır düzenleme moduna geçerken
        protected void CalismaGridView_RowEditing(object sender, GridViewEditEventArgs e)
        {
            CalismaGridView.EditIndex = e.NewEditIndex;
            LoadCalismaData(); // Verileri düzenleme modunda yeniden yükle
        }

        // Düzenleme iptal edildiğinde
        protected void CalismaGridView_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            CalismaGridView.EditIndex = -1;
            LoadCalismaData(); // Normal moda dön ve yeniden yükle
        }

        // Güncelle butonu tıklandığında
        protected void CalismaGridView_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                // 1. GridView'dan ID'yi al
                int calismaId = Convert.ToInt32(CalismaGridView.DataKeys[e.RowIndex].Value);
                GridViewRow row = CalismaGridView.Rows[e.RowIndex];

                // 2. TextBox'lara FindControl ile GÜVENLİ erişim
                // ASPX'teki ID'ler (txtGvBaslik, txtGvAciklama) kullanılmalıdır!
                TextBox txtBaslik = (TextBox)row.FindControl("txtGvBaslik");
                TextBox txtAciklama = (TextBox)row.FindControl("txtGvAciklama");

                if (txtBaslik == null || txtAciklama == null)
                {
                    // Bu hata ASPX'teki ID'lerin yanlış yazıldığını gösterir.
                    throw new Exception("Güncelleme için gerekli alanlar (txtGvBaslik/txtGvAciklama) bulunamadı.");
                }

                // 3. DTO'yu güncelle
                CalismaDTO guncelCalisma = new CalismaDTO
                {
                    // NOT: DTO'da CalismalarimId alanı varsa bu satırı kullanın:
                    CalismalarimId = calismaId,
                    CalismaBaslik = txtBaslik.Text, // FindControl ile çekilen değer
                    CalismaAciklama = txtAciklama.Text 
                };

                // 4. Servis katmanını çağır (Servis adınızda Services yazdığınızı dikkate aldım)
                ICalismalarimServices calismaService = new CalismalarimManager(new CalismalarimRepository());
                calismaService.Update(guncelCalisma);

                // 5. Normal moda dön ve listeyi yenile
                CalismaGridView.EditIndex = -1;
                LoadCalismaData();

                ScriptManager.RegisterStartupScript(this, GetType(), "update", "alert('Çalışma başarıyla güncellendi!');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "updateError", $"alert('Güncelleme hatası: {ex.Message.Replace("'", "")}');", true);
            }
        }
    }
}