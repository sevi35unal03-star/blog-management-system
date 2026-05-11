using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity.DTO.Concrete;
using Provider.Business.Abstract;
using Provider.Business.Concrete;
using Provider.Data.Repository;

namespace _241613042_sevgiünal_blogsitesi.Admin
{
    public partial class GelenMesajYönetimi : System.Web.UI.Page
    {
        private void LoadGelenMesajData()
        {
            try
            {
                // Kendi servis katmanınızı çağırın
                IGelenMesajServices mesajService = new GelenMesajManager(new GelenMesajRepository());
                List<GelenMesajDTO> mesajlar = mesajService.GetAll();

                GelenMesajGridView.DataSource = mesajlar;
                GelenMesajGridView.DataBind();
            }
            catch (Exception ex)
            {
                // Hata yakalama: Veritabanı veya servis katmanında bir hata oluşursa
                // bu hatayı görmeli ve düzeltmelisiniz.
                // Gerçek uygulamada bu hatayı loglamak ve kullanıcıya dostça bir mesaj göstermek gerekir.
                // Response.Write("Veri yüklenirken hata oluştu: " + ex.Message); 

                // Hata ayıklama amaçlı:
                System.Diagnostics.Debug.WriteLine("HATA: Veri yüklenemedi: " + ex.Message);
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadGelenMesajData();
            }
        }
        protected void GelenMesajGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            // DataKeyNames="MesajId" olarak ayarlandığı için, bu DataKeys koleksiyonundan MesajId'yi çekeriz.
            if (GelenMesajGridView.DataKeys != null && GelenMesajGridView.DataKeys[e.RowIndex] != null)
            {
                int mesajId = Convert.ToInt32(GelenMesajGridView.DataKeys[e.RowIndex].Value);

                try
                {
                    // Servis katmanını kullanarak silme işlemini gerçekleştir
                    IGelenMesajServices mesajService = new GelenMesajManager(new GelenMesajRepository());

                    // Veritabanı üzerinden ilgili MesajId'ye sahip kaydı siler.
                    mesajService.Delete(mesajId);

                    // Silme sonrası listeyi yeniden yükle
                    LoadGelenMesajData();
                }
                catch (Exception ex)
                {
                    // Silme sırasında hata oluşursa.
                    // Response.Write("Silme işleminde hata oluştu: " + ex.Message);
                    System.Diagnostics.Debug.WriteLine("HATA: Silme işlemi başarısız: " + ex.Message);
                }
            }
        }
    }
}