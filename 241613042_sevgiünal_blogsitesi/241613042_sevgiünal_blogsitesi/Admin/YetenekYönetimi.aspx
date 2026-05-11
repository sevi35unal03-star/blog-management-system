<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="YetenekYönetimi.aspx.cs" Inherits="_241613042_sevgiünal_blogsitesi.Admin.YetenekYönetimi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    </asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <%-- GridView (Listeleme ve CRUD İşlemleri için) --%>
    <asp:GridView ID="YetenekGridView" 
        runat="server" 
        DataKeyNames="YetenekId" 
        AutoGenerateColumns="False"
        OnRowDeleting="YetenekGridView_RowDeleting"
        OnRowEditing="YetenekGridView_RowEditing"
        OnRowCancelingEdit="YetenekGridView_RowCancelingEdit"
        OnRowUpdating="YetenekGridView_RowUpdating">
        <Columns>
            <asp:BoundField DataField="YetenekAdi" HeaderText="Yetenek Adı" />
            <asp:BoundField DataField="YetenekYüzdesi" HeaderText="Yüzde (%)" />
            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
        </Columns>
    </asp:GridView>

    <%-- Yeni Kayıt Ekleme Formu --%>
    <h3>Yeni Yetenek Ekle</h3>
    <asp:TextBox ID="txtYeniYetenekAdi" runat="server" Placeholder="Yetenek Adı" />
    <asp:TextBox ID="txtYeniYetenekYuzdesi" runat="server" Placeholder="Yüzdesi (%)" TextMode="Number" />
    <asp:Button ID="btnYetenekEkle" runat="server" Text="Yetenek Ekle" OnClick="btnYetenekEkle_Click" />

</asp:Content>