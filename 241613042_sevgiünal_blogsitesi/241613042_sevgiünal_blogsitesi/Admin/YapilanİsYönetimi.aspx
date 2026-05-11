<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="YapilanİsYönetimi.aspx.cs" Inherits="_241613042_sevgiünal_blogsitesi.Admin.YapilanİsYönetimi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <%-- GridView (Listeleme ve CRUD İşlemleri için) --%>
    <asp:GridView ID="YapilanİsGridView" 
        runat="server" 
        DataKeyNames="YapilanİsId" 
        AutoGenerateColumns="False"
        OnRowDeleting="YapilanİsGridView_RowDeleting"
        OnRowEditing="YapilanİsGridView_RowEditing"
        OnRowCancelingEdit="YapilanİsGridView_RowCancelingEdit"
        OnRowUpdating="YapilanİsGridView_RowUpdating">
        <Columns>
            <%-- Düzenleme sırasında bu alanların sırasını (indeksini) unutmayın! --%>
            <asp:BoundField DataField="Baslik" HeaderText="Başlık" />
            <asp:BoundField DataField="Aciklama" HeaderText="Açıklama" />
            
            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
        </Columns>
    </asp:GridView>

    <%-- Yeni Kayıt Ekleme Formu --%>
    <h3>Yeni Yapılan İş Ekle</h3>
    <asp:TextBox ID="txtYeniBaslik" runat="server" Placeholder="İşin Başlığı" />
    <asp:TextBox ID="txtYeniAciklama" runat="server" Placeholder="Detaylı Açıklama" TextMode="MultiLine" />


    <asp:Button ID="btnYapilanİsEkle" runat="server" Text="Yapılan İşi Ekle" OnClick="btnYapilanİsEkle_Click" />

</asp:Content>