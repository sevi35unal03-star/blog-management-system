using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;
using System.Linq; // LINQ metodları (FirstOrDefault) için gerekli
using Provider.Business.Abstract;
using Provider.Business.Concrete;
using Provider.Data.Abstract;
using Provider.Data.Concrate;
using Entity.DTO.Concrete;
using Provider.Data.Repository;
using System.Security.Policy;
using System.Xml.Linq;
using System.Web.UI.WebControls;

namespace _241613042_sevgiünal_blogsitesi
{
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // GenelBilgiDto, if bloğu dışında tanımlanmalı ki, diğer bloklar da erişebilsin.
            GenelBilgiDto genelBilgi = null;

            if (!IsPostBack)
            {
                // GENEL BİLGİLERİN ÇEKİLMESİ
                // ----------------------------------------------------
                IGenelBilgiService genelBilgiService = new GelenBilgiManager(new GenelBilgiRepository());
                List<GenelBilgiDto> tumGenelBilgiler = genelBilgiService.GetAll();
                genelBilgi = tumGenelBilgiler.FirstOrDefault();

                if (genelBilgi != null)
                {
                    // 1. ANA BAŞLIK BİLGİLERİ
                    ltlAdSoyadUnvan.Text = $@"<h1>{genelBilgi.AdSoyad} <span>{genelBilgi.EkBilgi}<br /> {genelBilgi.Meslek}</span></h1>";

                    // 2. HIZLI İLETİŞİM KUTULARI (Literal1 ve Literal2)
                    // ASPX'teki <i class="icon-mobile-phone icon-large"></i> {Telefon} yapısını oluşturur.
                    Literal1.Text = $@"
                        <i class=""icon-mobile-phone icon-large""></i> {genelBilgi.Telefon}";

                    // ASPX'teki <i class="icon-globe icon-large"></i> <a href="#">{Eposta}</a> yapısını oluşturur.
                    Literal2.Text = $@"
                        <i class=""icon-globe icon-large""></i> <a href=""mailto:{genelBilgi.Eposta}"">{genelBilgi.Eposta}</a>";
                }

                // YAPILAN İŞLER BÖLÜMÜ
                // ----------------------------------------------------
                IYapilanİsService yapilanIsService = new YapilanİsManager(new YapilanİsRepository());
                List<YapilanİsDTO> isler = yapilanIsService.GetAll();
                StringBuilder htmlContent = new StringBuilder();

                foreach (var isItem in isler)
                {
                    htmlContent.Append($@"
                    <div class=""span4 service-wrap"">
                        <h3><span>{isItem.SiraNo}</span>{isItem.Baslik}</h3>
                        <p>{isItem.Aciklama}</p>
                    </div>
                    ");
                }
                litYapilanIsler.Text = htmlContent.ToString();


                // HAKKIMDA BÖLÜMÜ
                // ----------------------------------------------------
                IHakkimdaService hakkimdaService = new HakkimdaManager(new HakkimdaRepository());
                HakkimdaDTO hakkimdaBilgi = hakkimdaService.GetById(1);

                if (hakkimdaBilgi != null)
                {
                    litHakkimdaBaslik.Text = hakkimdaBilgi.HakkimdaYazi;
                    litHakkimdaAciklama.Text = hakkimdaBilgi.HakkimdaAciklama;
                }

                // YETENEKLER BÖLÜMÜ
                // ----------------------------------------------------
                IYetenekService yetenekService = new YetenekManager(new YetenekRepository());
                List<YetenekDTO> yetenekler = yetenekService.GetAll();

                StringBuilder yetenekHtml = new StringBuilder();
                yetenekHtml.Append("<ul id=\"services-graph\">");

                foreach (var yetenek in yetenekler)
                {
                    yetenekHtml.Append($@"
                        <li>
                            <span title=""{yetenek.YetenekYüzdesi}""></span>
                            <p>{yetenek.YetenekAdi} <strong>{yetenek.YetenekYüzdesi}%</strong></p>
                        </li>
                    ");
                }

                yetenekHtml.Append("</ul>");
                litYetenekler.Text = yetenekHtml.ToString();


                // İŞ DENEYİMLERİ BÖLÜMÜ
                // ----------------------------------------------------
                IİsDeneyimService isDeneyimiService = new İsDeneyimManager(new isDeneyimRepository());
                List<DeneyimDTO> isDeneyimleri = isDeneyimiService.GetAll();

                StringBuilder isHtml = new StringBuilder();

                foreach (var isDeneyimi in isDeneyimleri)
                {
                    isHtml.Append($@"
                    <div class=""employ-wrap"">
                        <div class=""employ-year"">
                            <h4>{isDeneyimi.BaslangicTarihi}</h4>
                        </div>
                        <div class=""employ-text"">
                            <h3>{isDeneyimi.Pozisyon} <small>{isDeneyimi.SirketAdi}</small> </h3>
                            {isDeneyimi.Aciklama}
                        </div>
                    </div>
                    ");
                }

                i.Text = isHtml.ToString();


                // EĞİTİM BİLGİLERİ BÖLÜMÜ
                // ----------------------------------------------------
                IEgitimService egitimService = new EgitimManager(new EgitimRepository());
                List<EgitimDTO> egitimBilgileri = egitimService.GetAll();

                StringBuilder egitimHtml = new StringBuilder();

                foreach (var egitim in egitimBilgileri)
                {
                    egitimHtml.Append($@"
                    <div class=""span6"">
                        <div class=""employ-wrap"">
                            <div class=""education-year"">
                                <h4>{egitim.BitisYili}</h4>
                            </div>
                            <div class=""employ-text"">
                                <h3>{egitim.OkulAdi} <small>{egitim.OkulAdi}</small></h3>
                                {egitim.Aciklama}
                            </div>
                        </div>
                    </div>
                    ");
                }

                litEgitimBilgileri.Text = egitimHtml.ToString();


                // PORTFOLYO BÖLÜMÜ (İstediğin Manuel Resim Değişikliği Burada)
                // ----------------------------------------------------
                ICalismalarimServices portfolyoService = new CalismalarimManager(new CalismalarimRepository());
                List<CalismaDTO> portfolyoItems = portfolyoService.GetAll();

                // Manuel resim listeniz
                string[] manuelResimler = {
                    "images/portfolio/pc2.jpeg",
                    "images/portfolio/calismayapayzeka1.png",
                    "images/portfolio/Kodders1.jpeg",
                    "images/portfolio/kodders3.jpeg"
                };

                StringBuilder portfolyoHtml = new StringBuilder();
                int resimSayac = 0;

                foreach (var item in portfolyoItems)
                {
                    // Resimlerin sırayla dönmesi için mod işlemi
                    string secilenResim = manuelResimler[resimSayac % manuelResimler.Length];

                    portfolyoHtml.Append($@"
                    <div class=""span3"">
                        <div class=""gallery-small"">
                            <div class=""gallery-outer"">
                                <div class=""he-wrap"">
                                    <a href=""#""><img src=""{secilenResim}"" class=""max-image"" style=""width: 100%; height: 250px; object-fit: cover;""></a>
                                    <div class=""he-view"">
                                        <div data-animate=""fadeIn"" class=""bg a0"">
                                            <div class=""center-bar"">
                                                <a data-animate=""elasticInDown"" rel=""prettyPhoto[portfolio]"" class=""a0"" href=""{secilenResim}""><i class=""icon-eye-open""></i></a>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class=""port-head"">
                            <h3>{item.CalismaBaslik}</h3>
                            <div>{item.CalismaAciklama}</div>
                        </div>
                    </div>
                    ");
                    resimSayac++;
                }

                litPortfolyo.Text = portfolyoHtml.ToString();

                // ALT KISIM İLETİŞİM BİLGİLERİ (litIletisimBilgileri)
                // ----------------------------------------------------
                if (genelBilgi != null)
                {
                    StringBuilder adresHtml = new StringBuilder();

                    // <address> etiketi içine gelecek içerik:
                    adresHtml.AppendFormat("<abbr title=\"Phone\">Telefon:</abbr> {0}<br>", genelBilgi.Telefon);
                    adresHtml.AppendFormat("<a href=\"mailto:{0}\">{0}</a>", genelBilgi.Eposta);

                    litIletisimBilgileri.Text = adresHtml.ToString();
                }
                // ----------------------------------------------------

            } // if (!IsPostBack) bitişi
        } // Page_Load bitişi

        protected void btnGonder_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Verileri ASPX kontrollerinden çekme
                GelenMesajDTO yeniMesaj = new GelenMesajDTO
                {
                    Isim = name.Value,
                    Soyisim = lastname.Value,
                    Eposta = email.Value,
                    Telefon = phone.Value,
                    MesajIcerik = comment.Value,
                    GonderimTarihi = DateTime.Now
                };

                // 2. Mesajı veritabanına kaydetme
                IGelenMesajServices mesajService = new GelenMesajManager(new GelenMesajRepository());
                mesajService.Add(yeniMesaj);

                // 3. Başarılı mesajı gösterme ve formu temizleme
                Response.Write("<script>alert('Mesajınız başarıyla gönderildi!');</script>");

                // Formu temizle
                name.Value = "";
                lastname.Value = "";
                email.Value = "";
                phone.Value = "";
                comment.Value = "";
            }
            catch (NotImplementedException ex)
            {
                Response.Write($"<script>alert('UYARI: Kaydetme metodu (Add) uygulanmamış. Teknik Hata: {ex.Message}');</script>");
            }
            catch (Exception ex)
            {
                Response.Write($"<script>alert('KAYIT ESNASINDA BEKLENMEDİK HATA OLUŞTU: {ex.Message}');</script>");
            }
        }
    }
}