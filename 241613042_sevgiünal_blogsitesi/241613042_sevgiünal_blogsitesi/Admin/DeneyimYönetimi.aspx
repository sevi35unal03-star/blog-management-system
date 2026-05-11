<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="DeneyimYönetimi.aspx.cs" Inherits="_241613042_sevgiünal_blogsitesi.Admin.DeneyimYönetimi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <%-- GridView (Listeleme ve CRUD İşlemleri için) --%>
    <asp:GridView ID="IsDeneyimiGridView" 
        runat="server" 
        DataKeyNames="İsDeneyimId" 
        AutoGenerateColumns="False"
        OnRowDeleting="IsDeneyimiGridView_RowDeleting"
        OnRowEditing="IsDeneyimiGridView_RowEditing"
        OnRowCancelingEdit="IsDeneyimiGridView_RowCancelingEdit"
        OnRowUpdating="IsDeneyimiGridView_RowUpdating">
        <Columns>
            <%-- Görünümde ID'yi göstermeyebiliriz, ama arka planda kullanmalıyız. --%>
            <%-- Düzenleme sırasında bu alanların sırasını (indeksi) unutmayın! --%>
            <asp:BoundField DataField="Pozisyon" HeaderText="Pozisyon" />
            <asp:BoundField DataField="SirketAdi" HeaderText="Şirket Adı" />
            <asp:BoundField DataField="BaslangicTarihi" HeaderText="Başlangıç Tarihi" DataFormatString="{0:d}" />
            <asp:BoundField DataField="Aciklama" HeaderText="Açıklama" />
            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
        </Columns>
    </asp:GridView>

    <%-- Yeni Kayıt Ekleme Formu --%>
    <h3>Yeni İş Deneyimi Ekle</h3>
    <asp:TextBox ID="txtYeniPozisyon" runat="server" Placeholder="Pozisyon Adı" />
    <asp:TextBox ID="txtYeniSirketAdi" runat="server" Placeholder="Şirket Adı" />
    <asp:TextBox ID="txtYeniBaslangicTarihi" runat="server" Placeholder="Başlangıç Tarihi (GG.AA.YYYY)" />
    <asp:TextBox ID="txtYeniAciklama" runat="server" Placeholder="Açıklama" TextMode="MultiLine" />

    <asp:Button ID="btnDeneyimEkle" runat="server" Text="Deneyim Ekle" OnClick="btnDeneyimEkle_Click" />

</asp:Content>