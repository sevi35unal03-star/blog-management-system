     <%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="CalismaYönetimi.aspx.cs" Inherits="_241613042_sevgiünal_blogsitesi.Admin.CalismaYönetimi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h2>Çalışma Yönetimi</h2>

    <asp:GridView 
        ID="CalismaGridView" 
        runat="server" 
        AutoGenerateColumns="False" 
        DataKeyNames="CalismalarimId" 
        
        OnRowDeleting="CalismaGridView_RowDeleting"
        OnRowEditing="CalismaGridView_RowEditing"
        OnRowCancelingEdit="CalismaGridView_RowCancelingEdit"
        OnRowUpdating="CalismaGridView_RowUpdating">
        
        <Columns>
            
            <asp:TemplateField HeaderText="Başlık">
                <ItemTemplate>
                    <%# Eval("CalismaBaslik") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtGvBaslik" runat="server" Text='<%# Bind("CalismaBaslik") %>' />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Açıklama">
                <ItemTemplate>
                    <%# Eval("CalismaAciklama") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtGvAciklama" runat="server" Text='<%# Bind("CalismaAciklama") %>' TextMode="MultiLine" Rows="3" />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:CommandField 
                ShowEditButton="True" 
                ShowDeleteButton="True" 
                EditText="Düzenle" 
                UpdateText="Kaydet" 
                CancelText="İptal" 
                DeleteText="Sil" />

        </Columns>
    </asp:GridView>

    <hr />

    <h3>Yeni Çalışma Ekle</h3>
    <asp:TextBox ID="txtYeniCalismaAd" runat="server" Placeholder="Çalışma Başlığı" />
    <asp:TextBox ID="txtYeniCalismaAciklama" runat="server" Placeholder="Kısa Açıklama" TextMode="MultiLine" />

    <asp:Button ID="btnCalismaEkle" runat="server" Text="Çalışma Ekle" OnClick="btnCalismaEkle_Click" />

</asp:Content>