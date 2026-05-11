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
    public partial class EgitimYönetimi2 : System.Web.UI.Page
    {
        private void LoadEgitimData()
        {
            // Sayfa ilk yüklendiğinde ve işlemden sonra veriyi çeker
            IEgitimService egitimService = new EgitimManager(new EgitimRepository());
            List<EgitimDTO> egitimler = egitimService.GetAll();

            EgitimGridView.DataSource = egitimler;
            EgitimGridView.DataBind();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEgitimData();
            }
        }
        protected void btnEgitimEkle_Click(object sender, EventArgs e)
        {
            // Tarihlerin doğru formatta girildiğini kontrol et
            if (!DateTime.TryParse(txtYeniBaslangicYili.Text, out DateTime baslangicYili) ||
                !DateTime.TryParse(txtYeniBitisYili.Text, out DateTime bitisYili))
            {
                // Tarih hatası mesajı gösterilebilir
                return;
            }

            EgitimDTO yeniEgitim = new EgitimDTO
            {
                EgitimAdi = txtYeniEgitimAdi.Text,
                OkulAdi = txtYeniOkulAdi.Text,
                BaslangicYili = baslangicYili,
                BitisYili = bitisYili,
                Aciklama = txtYeniAciklama.Text
            };

            IEgitimService egitimService = new EgitimManager(new EgitimRepository());
            egitimService.Add(yeniEgitim);

            LoadEgitimData(); // Listeyi yenile

            // Formu temizle
            txtYeniEgitimAdi.Text = "";
            txtYeniOkulAdi.Text = "";
            txtYeniBaslangicYili.Text = "";
            txtYeniBitisYili.Text = "";
            txtYeniAciklama.Text = "";
        }
        protected void EgitimGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int egitimId = Convert.ToInt32(EgitimGridView.DataKeys[e.RowIndex].Value);

            IEgitimService egitimService = new EgitimManager(new EgitimRepository());
            egitimService.Delete(egitimId);

            LoadEgitimData();
        }
        protected void EgitimGridView_RowEditing(object sender, GridViewEditEventArgs e)
        {
            EgitimGridView.EditIndex = e.NewEditIndex;
            LoadEgitimData();
        }

        protected void EgitimGridView_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            EgitimGridView.EditIndex = -1;
            LoadEgitimData();
        }

        protected void EgitimGridView_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int egitimId = Convert.ToInt32(EgitimGridView.DataKeys[e.RowIndex].Value);
            GridViewRow row = EgitimGridView.Rows[e.RowIndex];

            // Sütun indeksleri kontrol edilmeli (0=EgitimAdi, 1=OkulAdi, 2=BaslangicYili, 3=BitisYili, 4=Aciklama)
            string yeniEgitimAdi = ((System.Web.UI.WebControls.TextBox)row.Cells[0].Controls[0]).Text;
            string yeniOkulAdi = ((System.Web.UI.WebControls.TextBox)row.Cells[1].Controls[0]).Text;
            string yeniBaslangicStr = ((System.Web.UI.WebControls.TextBox)row.Cells[2].Controls[0]).Text;
            string yeniBitisStr = ((System.Web.UI.WebControls.TextBox)row.Cells[3].Controls[0]).Text;
            string yeniAciklama = ((System.Web.UI.WebControls.TextBox)row.Cells[4].Controls[0]).Text;

            // Tarih dönüşüm kontrolü
            if (!DateTime.TryParse(yeniBaslangicStr, out DateTime yeniBaslangicYili) ||
                !DateTime.TryParse(yeniBitisStr, out DateTime yeniBitisYili))
            {
                return;
            }

            EgitimDTO guncelEgitim = new EgitimDTO
            {
                EgitimId = egitimId,
                EgitimAdi = yeniEgitimAdi,
                OkulAdi = yeniOkulAdi,
                BaslangicYili = yeniBaslangicYili,
                BitisYili = yeniBitisYili,
                Aciklama = yeniAciklama
            };

            IEgitimService egitimService = new EgitimManager(new EgitimRepository());
            egitimService.Update(guncelEgitim);

            EgitimGridView.EditIndex = -1;
            LoadEgitimData();
        }
    }
}