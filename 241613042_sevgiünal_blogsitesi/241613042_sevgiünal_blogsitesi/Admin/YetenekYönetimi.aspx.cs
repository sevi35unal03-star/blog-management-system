using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity.DTO.Concrete;
using Provider.Business.Abstract;
using Provider.Business.Concrete;
using Provider.Data.Concrate;

namespace _241613042_sevgiünal_blogsitesi.Admin
{
    public partial class YetenekYönetimi : System.Web.UI.Page
    {
        // -----------------------------------------------------------
        // 1. VERİ YÜKLEME METODU
        // -----------------------------------------------------------
        private void LoadYetenekData()
        {
            try
            {
                // (Varsayım: IYetenekService, YetenekManager, YetenekRepository)
                IYetenekService yetenekService = new YetenekManager(new YetenekRepository());

                // Verileri yetenek adına göre sıralayarak çekmek iyi bir uygulama olabilir
                List<YetenekDTO> yetenekler = yetenekService.GetAll().OrderBy(y => y.YetenekAdi).ToList();

                YetenekGridView.DataSource = yetenekler;
                YetenekGridView.DataBind();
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
            if (!IsPostBack)
            {
                LoadYetenekData();
            }
        }

        // -----------------------------------------------------------
        // 3. YENİ KAYIT EKLEME (CREATE)
        // -----------------------------------------------------------
        protected void btnYetenekEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtYeniYetenekYuzdesi.Text, out int yetenekYuzdesi))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "yuzdeError", "alert('Yetenek Yüzdesi sayısal bir değer olmalıdır!');", true);
                return;
            }

            try
            {
                YetenekDTO yeniYetenek = new YetenekDTO
                {
                    YetenekAdi = txtYeniYetenekAdi.Text,
                    YetenekYüzdesi = yetenekYuzdesi
                };

                IYetenekService yetenekService = new YetenekManager(new YetenekRepository());
                yetenekService.Add(yeniYetenek);

                LoadYetenekData(); // Listeyi yenile

                // Formu temizle
                txtYeniYetenekAdi.Text = "";
                txtYeniYetenekYuzdesi.Text = "";

                ScriptManager.RegisterStartupScript(this, GetType(), "addSuccess", "alert('Yetenek başarıyla eklendi!');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "addError", $"alert('Ekleme sırasında hata oluştu: {ex.Message.Replace("'", "")}');", true);
            }
        }

        // -----------------------------------------------------------
        // 4. SİLME METODU (DELETE)
        // -----------------------------------------------------------
        protected void YetenekGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int yetenekId = Convert.ToInt32(YetenekGridView.DataKeys[e.RowIndex].Value);

                IYetenekService yetenekService = new YetenekManager(new YetenekRepository());
                yetenekService.Delete(yetenekId);

                LoadYetenekData();

                ScriptManager.RegisterStartupScript(this, GetType(), "deleteSuccess", "alert('Yetenek başarıyla silindi!');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "deleteError", $"alert('Silme sırasında hata oluştu: {ex.Message.Replace("'", "")}');", true);
            }
        }

        // -----------------------------------------------------------
        // 5. GÜNCELLEME METOTLARI (UPDATE)
        // -----------------------------------------------------------
        protected void YetenekGridView_RowEditing(object sender, GridViewEditEventArgs e)
        {
            YetenekGridView.EditIndex = e.NewEditIndex;
            LoadYetenekData();
        }

        protected void YetenekGridView_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            YetenekGridView.EditIndex = -1;
            LoadYetenekData();
        }

        protected void YetenekGridView_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int yetenekId = Convert.ToInt32(YetenekGridView.DataKeys[e.RowIndex].Value);
                GridViewRow row = YetenekGridView.Rows[e.RowIndex];

                // Sütun 0: Yetenek Adi (TextBox'ı al)
                string yeniYetenekAdi = ((TextBox)row.Cells[0].Controls[0]).Text;

                // Sütun 1: Yetenek Yüzdesi (TextBox'ı al)
                string yeniYuzdeStr = ((TextBox)row.Cells[1].Controls[0]).Text;

                // Yüzdeyi integer'a çevir
                if (!int.TryParse(yeniYuzdeStr, out int yeniYuzde))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "yuzdeUpdateError", "alert('Güncelleme hatası: Yüzde sayısal bir değer olmalıdır!');", true);
                    return;
                }

                YetenekDTO guncelYetenek = new YetenekDTO
                {
                    YetenekId = yetenekId,
                    YetenekAdi = yeniYetenekAdi,
                    YetenekYüzdesi = yeniYuzde // <-- Yüzde değeri artık doğru geliyor.
                };

                IYetenekService yetenekService = new YetenekManager(new YetenekRepository());
                yetenekService.Update(guncelYetenek);

                ScriptManager.RegisterStartupScript(this, GetType(), "updateSuccess", "alert('Yetenek başarıyla güncellendi!');", true);
            }
            catch (Exception ex)
            {
                string script = $"alert('GÜNCELLEME HATASI: {ex.Message.Replace("'", "")}');";
                ScriptManager.RegisterStartupScript(this, GetType(), "updateError", script, true);
            }
            finally
            {
                YetenekGridView.EditIndex = -1;
                // Bu çağrı, YetenekRepository.GetAll() metodunun çalıştırılmasını ve güncel verinin çekilmesini sağlar.
                LoadYetenekData();
            }
        }
    }
}