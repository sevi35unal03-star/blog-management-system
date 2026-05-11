<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="GelenMesajYönetimi.aspx.cs" Inherits="_241613042_sevgiünal_blogsitesi.Admin.GelenMesajYönetimi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
 
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <%-- Sayfayı ortalamak ve boşluk vermek için Bootstrap container kullanıldı --%>
    <div class="container mt-4">

        <%-- Kart yapısı ile GridView daha şık hale getirildi --%>
        <div class="card shadow">

            <%-- Kart başlığı --%>
            <div class="card-header bg-primary text-white">
                <h5 class="mb-0">Gelen Mesajlar</h5>
            </div>

            <%-- Kart içeriği --%>
            <div class="card-body">

                <%-- Responsive tablo için table-responsive kullanıldı --%>
                <div class="table-responsive">

                    <%-- GridView Bootstrap tablo sınıfları ile güzelleştirildi --%>
                    <asp:GridView ID="GelenMesajGridView" 
                        runat="server" 
                        DataKeyNames="MesajId" 
                        AutoGenerateColumns="False"
                        OnRowDeleting="GelenMesajGridView_RowDeleting"
                        CssClass="table table-bordered table-hover table-striped align-middle">

                        <Columns>
                            <%-- Ad bilgisi --%>
                            <asp:BoundField DataField="Isim" HeaderText="Ad" />

                            <%-- Soyad bilgisi --%>
                            <asp:BoundField DataField="Soyisim" HeaderText="Soyad" />

                            <%-- E-posta bilgisi --%>
                            <asp:BoundField DataField="Eposta" HeaderText="E-posta" />

                            <%-- Telefon bilgisi --%>
                            <asp:BoundField DataField="Telefon" HeaderText="Telefon" />

                            <%-- Mesaj içeriği --%>
                            <asp:BoundField DataField="MesajIcerik" HeaderText="Mesaj İçeriği" />

                            <%-- Gönderim tarihi formatlı şekilde gösteriliyor --%>
                            <asp:BoundField DataField="GonderimTarihi" HeaderText="Tarih" DataFormatString="{0:dd.MM.yyyy HH:mm}" />

                            <%-- Silme butonu (Bootstrap ile daha düzgün görünür) --%>
                            <asp:CommandField 
                                ShowDeleteButton="True" 
                                HeaderText="Sil" 
                                ButtonType="Button" 
                                ShowCancelButton="False"
                                ControlStyle-CssClass="btn btn-danger btn-sm" />
                        </Columns>

                    </asp:GridView>

                </div>
            </div>
        </div>
    </div>

</asp:Content>
