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
    public partial class DeneyimYönetimi : System.Web.UI.Page
    {
        // -----------------------------------------------------------
        // 1. VERİ YÜKLEME METODU
        // -----------------------------------------------------------
        private void LoadIsDeneyimiData()
        {
            try
            {
                IİsDeneyimService isDeneyimService = new İsDeneyimManager(new isDeneyimRepository());
                //getall hepsini getir.
                List<DeneyimDTO> deneyimler = isDeneyimService.GetAll();

                IsDeneyimiGridView.DataSource = deneyimler;
                IsDeneyimiGridView.DataBind();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "loadError", $"alert('Veri yüklenirken hata oluştu: {ex.Message.Replace("'", "")}');", true);
            }
        }

        // -----------------------------------------------------------
        // 2. SAYFA YÜKLEME (PAGE_LOAD)
        // -----------------------------------------------------------
        protected void Page_Load(object sender, EventArgs e)
        {
            // KRİTİK DÜZELTME: Veri yükleme sadece ilk defa (PostBack değilse) yapılmalıdır.
            if (!IsPostBack)
            {
                LoadIsDeneyimiData();
            }
            
        }

        // -----------------------------------------------------------
        // 3. YENİ KAYIT EKLEME (CREATE)
        // -----------------------------------------------------------
        protected void btnDeneyimEkle_Click(object sender, EventArgs e)
        {
            if (!DateTime.TryParse(txtYeniBaslangicTarihi.Text, out DateTime baslangicTarihi))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "dateError", "alert('Tarih formatı hatalı! GG.AA.YYYY formatında giriniz.');", true);
                return;
            }

            try
            {
                DeneyimDTO yeniDeneyim = new DeneyimDTO
                {
                    Pozisyon = txtYeniPozisyon.Text,
                    SirketAdi = txtYeniSirketAdi.Text,
                    BaslangicTarihi = baslangicTarihi,
                    Aciklama = txtYeniAciklama.Text
                };

                IİsDeneyimService isDeneyimService = new İsDeneyimManager(new isDeneyimRepository());
                isDeneyimService.Add(yeniDeneyim);

                // Listeyi yenile
                LoadIsDeneyimiData();

                // Formu temizle
                txtYeniPozisyon.Text = "";
                txtYeniSirketAdi.Text = "";
                txtYeniBaslangicTarihi.Text = "";
                txtYeniAciklama.Text = "";

                ScriptManager.RegisterStartupScript(this, GetType(), "addSuccess", "alert('Deneyim başarıyla eklendi!');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "addError", $"alert('Ekleme sırasında hata oluştu: {ex.Message.Replace("'", "")}');", true);
            }
        }

        // -----------------------------------------------------------
        // 4. SİLME METODU (DELETE)
        // -----------------------------------------------------------
        protected void IsDeneyimiGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int deneyimId = Convert.ToInt32(IsDeneyimiGridView.DataKeys[e.RowIndex].Value);

                IİsDeneyimService isDeneyimService = new İsDeneyimManager(new isDeneyimRepository());
                isDeneyimService.Delete(deneyimId);

                LoadIsDeneyimiData();

                ScriptManager.RegisterStartupScript(this, GetType(), "deleteSuccess", "alert('Deneyim başarıyla silindi!');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "deleteError", $"alert('Silme sırasında hata oluştu: {ex.Message.Replace("'", "")}');", true);
            }
        }


        // -----------------------------------------------------------
        // 5. GÜNCELLEME METOTLARI (UPDATE)
        // -----------------------------------------------------------
        protected void IsDeneyimiGridView_RowEditing(object sender, GridViewEditEventArgs e)
        {
            IsDeneyimiGridView.EditIndex = e.NewEditIndex;
            LoadIsDeneyimiData();
        }

        protected void IsDeneyimiGridView_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            IsDeneyimiGridView.EditIndex = -1;
            LoadIsDeneyimiData();
        }

        protected void IsDeneyimiGridView_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                // 1. GridView'dan ID'yi ve güncel satırı al
                int deneyimId = Convert.ToInt32(IsDeneyimiGridView.DataKeys[e.RowIndex].Value);
                GridViewRow row = IsDeneyimiGridView.Rows[e.RowIndex];

                // 2. BOUNDFIELD'lara GÜVENLİ ERİŞİM (Cells[index].Controls[0] yöntemi)
                string yeniPozisyon = ((TextBox)row.Cells[0].Controls[0]).Text;
                string yeniSirketAdi = ((TextBox)row.Cells[1].Controls[0]).Text;
                string yeniTarihStr = ((TextBox)row.Cells[2].Controls[0]).Text;
                string yeniAciklama = ((TextBox)row.Cells[3].Controls[0]).Text;

                DateTime yeniBaslangicTarihi;
                if (!DateTime.TryParse(yeniTarihStr, out yeniBaslangicTarihi))
                {
                    string dateErrorScript = "alert('Tarih formatı hatalı! Lütfen Başlangıç Tarihi formatını (GG.AA.YYYY) kontrol edin.');";
                    ScriptManager.RegisterStartupScript(this, GetType(), "dateError", dateErrorScript, true);
                    return;
                }

                // 3. DTO'yu güncelle
                DeneyimDTO guncelDeneyim = new DeneyimDTO
                {
                    İsDeneyimId = deneyimId,
                    Pozisyon = yeniPozisyon,
                    SirketAdi = yeniSirketAdi,
                    BaslangicTarihi = yeniBaslangicTarihi,
                    Aciklama = yeniAciklama
                };

                // 4. Servis katmanını çağır
                IİsDeneyimService isDeneyimService = new İsDeneyimManager(new isDeneyimRepository());
                isDeneyimService.Update(guncelDeneyim);

                // 5. Başarılı mesajı göster
                ScriptManager.RegisterStartupScript(this, GetType(), "updateSuccess", "alert('Deneyim başarıyla güncellendi!');", true);

            }
            catch (Exception ex)
            {
                string script = $"alert('GÜNCELLEME HATASI: {ex.Message.Replace("'", "")}');";
                ScriptManager.RegisterStartupScript(this, GetType(), "updateError", script, true);
            }
            finally
            {
                // Hata olsun veya olmasın, düzenleme modunu kapat ve listeyi yenile
                IsDeneyimiGridView.EditIndex = -1;
                LoadIsDeneyimiData();
            }
        }
    }
}