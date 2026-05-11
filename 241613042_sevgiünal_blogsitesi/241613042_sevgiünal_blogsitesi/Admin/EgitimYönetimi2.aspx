<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="EgitimYönetimi2.aspx.cs" Inherits="_241613042_sevgiünal_blogsitesi.Admin.EgitimYönetimi2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <%-- GridView (Listeleme ve CRUD İşlemleri için) --%>
    <asp:GridView ID="EgitimGridView" 
        runat="server" 
        DataKeyNames="EgitimId" 
        AutoGenerateColumns="False"
        OnRowDeleting="EgitimGridView_RowDeleting"
        OnRowEditing="EgitimGridView_RowEditing"
        OnRowCancelingEdit="EgitimGridView_RowCancelingEdit"
        OnRowUpdating="EgitimGridView_RowUpdating">
        <Columns>
            <%-- Düzenleme sırasında bu alanların sırasını (indeksini) unutmayın! --%>
            <asp:BoundField DataField="EgitimAdi" HeaderText="Eğitim Adı" />
            <asp:BoundField DataField="OkulAdi" HeaderText="Okul Adı" />
            <asp:BoundField DataField="BaslangicYili" HeaderText="Başlangıç Yılı" DataFormatString="{0:d}" />
            <asp:BoundField DataField="BitisYili" HeaderText="Bitiş Yılı" DataFormatString="{0:d}" />
            <asp:BoundField DataField="Aciklama" HeaderText="Açıklama" />
            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
        </Columns>
    </asp:GridView>

    <%-- Yeni Kayıt Ekleme Formu --%>
    <h3>Yeni Eğitim Bilgisi Ekle</h3>
    <asp:TextBox ID="txtYeniEgitimAdi" runat="server" Placeholder="Eğitim Adı" />
    <asp:TextBox ID="txtYeniOkulAdi" runat="server" Placeholder="Okul/Kurum Adı" />
    <asp:TextBox ID="txtYeniBaslangicYili" runat="server" Placeholder="Başlangıç Yılı (GG.AA.YYYY)" />
    <asp:TextBox ID="txtYeniBitisYili" runat="server" Placeholder="Bitiş Yılı (GG.AA.YYYY)" />
    <asp:TextBox ID="txtYeniAciklama" runat="server" Placeholder="Açıklama" TextMode="MultiLine" />

    <asp:Button ID="btnEgitimEkle" runat="server" Text="Eğitim Ekle" OnClick="btnEgitimEkle_Click" />

</asp:Content>