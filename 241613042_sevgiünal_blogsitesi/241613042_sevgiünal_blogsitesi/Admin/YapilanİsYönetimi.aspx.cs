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

    public partial class YapilanİsYönetimi : System.Web.UI.Page
    {
        private void LoadYapilanİsData()
        {
            // (Varsayım: IYapilanİsService, YapilanİsManager, YapilanİsRepository)
            IYapilanİsService isService = new YapilanİsManager(new YapilanİsRepository());

            // Verileri Sıra Numarasına göre sıralayarak çekmek iyi bir uygulama olabilir
            List<YapilanİsDTO> isler = isService.GetAll().OrderBy(i => i.SiraNo).ToList();

            YapilanİsGridView.DataSource = isler;
            YapilanİsGridView.DataBind();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadYapilanİsData();
            }
        }
        protected void btnYapilanİsEkle_Click(object sender, EventArgs e)
        {
            // Sıra No'nun sayısal olduğunu kontrol et
           

            YapilanİsDTO yeniİs = new YapilanİsDTO
            {
                Baslik = txtYeniBaslik.Text,
                Aciklama = txtYeniAciklama.Text
              
            };

            IYapilanİsService isService = new YapilanİsManager(new YapilanİsRepository());
            isService.Add(yeniİs);

            LoadYapilanİsData(); // Listeyi yenile

            // Formu temizle
            txtYeniBaslik.Text = "";
            txtYeniAciklama.Text = "";
        }
        protected void YapilanİsGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int isId = Convert.ToInt32(YapilanİsGridView.DataKeys[e.RowIndex].Value);

            IYapilanİsService isService = new YapilanİsManager(new YapilanİsRepository());
            isService.Delete(isId);

            LoadYapilanİsData();
        }
        protected void YapilanİsGridView_RowEditing(object sender, GridViewEditEventArgs e)
        {
            YapilanİsGridView.EditIndex = e.NewEditIndex;
            LoadYapilanİsData();
        }

        protected void YapilanİsGridView_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            YapilanİsGridView.EditIndex = -1;
            LoadYapilanİsData();
        }

        protected void YapilanİsGridView_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int isId = Convert.ToInt32(YapilanİsGridView.DataKeys[e.RowIndex].Value);
            GridViewRow row = YapilanİsGridView.Rows[e.RowIndex];

            // Sütun indeksleri kontrol edilmeli (0=Baslik, 1=Aciklama, 2=SiraNo)
            string yeniBaslik = ((System.Web.UI.WebControls.TextBox)row.Cells[0].Controls[0]).Text;
            string yeniAciklama = ((System.Web.UI.WebControls.TextBox)row.Cells[1].Controls[0]).Text;
         

           

            YapilanİsDTO guncelİs = new YapilanİsDTO
            {
                YapilanİsId = isId,
                Baslik = yeniBaslik,
                Aciklama = yeniAciklama
              
            };

            IYapilanİsService isService = new YapilanİsManager(new YapilanİsRepository());
            isService.Update(guncelİs);

            YapilanİsGridView.EditIndex = -1;
            LoadYapilanİsData();
        }
    }
}