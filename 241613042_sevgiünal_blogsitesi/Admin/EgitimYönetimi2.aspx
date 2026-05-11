<%@ Page Title="Eğitim Yönetimi" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="EgitimYönetimi2.aspx.cs" Inherits="_241613042_sevgiünal_blogsitesi.Admin.EgitimYönetimi2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    <style>
        body { background-color: #f8f9fa; }
        .card { border: none; border-radius: 12px; overflow: hidden; box-shadow: 0 4px 20px rgba(0,0,0,0.05); }
        .card-header { background-color: #ffffff !important; border-bottom: 1px solid #edf2f7; padding: 1.25rem; }
        .card-title { color: #2d3748; font-weight: 700; font-size: 1.1rem; }
        .card-table .table { margin-bottom: 0; vertical-align: middle; }
        .table thead th { background-color: #f8fafc; text-transform: uppercase; font-size: 0.75rem; letter-spacing: 0.05em; color: #64748b; }
        .action-btns .btn { padding: 5px 12px; font-weight: 600; font-size: 0.8rem; border: none; border-radius: 6px; transition: all 0.2s ease; display: inline-flex; align-items: center; text-decoration: none; }
        .btn-edit { background-color: #f5f3ff; color: #7c3aed; }
        .btn-edit:hover { background-color: #7c3aed; color: white; }
        .btn-delete { background-color: #fef2f2; color: #ef4444; }
        .btn-delete:hover { background-color: #ef4444; color: white; }
        .btn-save { background-color: #ecfdf5; color: #10b981; }
        .btn-save:hover { background-color: #059669; color: white; }
        .btn-cancel { background-color: #f3f4f6; color: #6b7280; }
        .btn-cancel:hover { background-color: #4b5563; color: white; }
        .btn-add-modern { background: #6366f1; color: white; border-radius: 8px; padding: 10px 30px; font-weight: 600; transition: all 0.3s ease; border:none; }
        .btn-add-modern:hover { background: #4f46e5; transform: translateY(-1px); color: white; box-shadow: 0 4px 12px rgba(99, 102, 241, 0.3); }
        .form-label { font-weight: 600; font-size: 0.85rem; color: #4b5563; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container py-5">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <div>
                <h2 class="fw-bold mb-1" style="color: #1e293b;">Eğitim Yönetimi</h2>
                <p class="text-muted small mb-0">Akademik geçmişinizi yönetin.</p>
            </div>
            <i class="bi bi-mortarboard text-primary fs-2"></i>
        </div>

        <div class="card shadow-sm mb-5">
            <div class="card-header"><h5 class="card-title mb-0">Eğitim Bilgileri</h5></div>
            <div class="card-body p-0">
                <div class="table-responsive">
                    <asp:GridView ID="EgitimGridView" runat="server" DataKeyNames="EgitimId" AutoGenerateColumns="False"
                        CssClass="table table-hover card-table" GridLines="None"
                        OnRowDeleting="EgitimGridView_RowDeleting" OnRowEditing="EgitimGridView_RowEditing"
                        OnRowCancelingEdit="EgitimGridView_RowCancelingEdit" OnRowUpdating="EgitimGridView_RowUpdating">
                        <Columns>
                            <%-- ÖNEMLİ: EditItemTemplate içindeki TextBox'lar mutlaka ilk sırada (Controls[0]) olmalı --%>
                            
                            <asp:TemplateField HeaderText="Eğitim Adı">
                                <ItemTemplate><strong><%# Eval("EgitimAdi") %></strong></ItemTemplate>
                                <EditItemTemplate><asp:TextBox ID="txtGvEgitim" runat="server" Text='<%# Bind("EgitimAdi") %>' CssClass="form-control form-control-sm" /></EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Okul Adı">
                                <ItemTemplate><%# Eval("OkulAdi") %></ItemTemplate>
                                <EditItemTemplate><asp:TextBox ID="txtGvOkul" runat="server" Text='<%# Bind("OkulAdi") %>' CssClass="form-control form-control-sm" /></EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Başlangıç Yılı">
                                <ItemTemplate><%# Eval("BaslangicYili", "{0:dd.MM.yyyy}") %></ItemTemplate>
                                <EditItemTemplate><asp:TextBox ID="txtGvBaslangic" runat="server" Text='<%# Bind("BaslangicYili", "{0:dd.MM.yyyy}") %>' CssClass="form-control form-control-sm" /></EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Bitiş Yılı">
                                <ItemTemplate><%# Eval("BitisYili", "{0:dd.MM.yyyy}") %></ItemTemplate>
                                <EditItemTemplate><asp:TextBox ID="txtGvBitis" runat="server" Text='<%# Bind("BitisYili", "{0:dd.MM.yyyy}") %>' CssClass="form-control form-control-sm" /></EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Açıklama">
                                <ItemTemplate><%# Eval("Aciklama") %></ItemTemplate>
                                <EditItemTemplate><asp:TextBox ID="txtGvAciklama" runat="server" Text='<%# Bind("Aciklama") %>' CssClass="form-control form-control-sm" TextMode="MultiLine" /></EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="İşlemler" ItemStyle-CssClass="text-center action-btns">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbEdit" runat="server" CommandName="Edit" CssClass="btn btn-edit me-1"><i class="bi bi-pencil"></i></asp:LinkButton>
                                    <asp:LinkButton ID="lbDelete" runat="server" CommandName="Delete" CssClass="btn btn-delete"><i class="bi bi-trash"></i></asp:LinkButton>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:LinkButton ID="lbUpdate" runat="server" CommandName="Update" CssClass="btn btn-save me-1"><i class="bi bi-check-lg"></i></asp:LinkButton>
                                    <asp:LinkButton ID="lbCancel" runat="server" CommandName="Cancel" CssClass="btn btn-cancel"><i class="bi bi-x"></i></asp:LinkButton>
                                </EditItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <%-- Yeni Ekleme Formu --%>
        <div class="card shadow-sm p-4">
             <h5 class="mb-4">Yeni Eğitim Ekle</h5>
             <div class="row g-3">
                 <div class="col-md-6"><asp:TextBox ID="txtYeniEgitimAdi" runat="server" CssClass="form-control" Placeholder="Eğitim Adı" /></div>
                 <div class="col-md-6"><asp:TextBox ID="txtYeniOkulAdi" runat="server" CssClass="form-control" Placeholder="Okul Adı" /></div>
                 <div class="col-md-6"><asp:TextBox ID="txtYeniBaslangicYili" runat="server" CssClass="form-control" Placeholder="Başlangıç (GG.AA.YYYY)" /></div>
                 <div class="col-md-6"><asp:TextBox ID="txtYeniBitisYili" runat="server" CssClass="form-control" Placeholder="Bitiş (GG.AA.YYYY)" /></div>
                 <div class="col-12"><asp:TextBox ID="txtYeniAciklama" runat="server" CssClass="form-control" Placeholder="Açıklama" TextMode="MultiLine" Rows="3" /></div>
                 <div class="col-12"><asp:Button ID="btnEgitimEkle" runat="server" Text="Eğitim Ekle" CssClass="btn btn-add-modern w-100" OnClick="btnEgitimEkle_Click" /></div>
             </div>
        </div>
    </div>
</asp:Content>