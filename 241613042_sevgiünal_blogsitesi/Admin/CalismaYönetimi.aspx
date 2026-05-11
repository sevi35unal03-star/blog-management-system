<%@ Page Title="Çalışma Yönetimi" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="CalismaYönetimi.aspx.cs" Inherits="_241613042_sevgiünal_blogsitesi.Admin.CalismaYönetimi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <style>
        /* Genel Arka Plan ve Kart Ayarları */
        body { background-color: #f8f9fa; }
        .card { border: none; border-radius: 12px; overflow: hidden; }
        .card-header { background-color: #ffffff !important; border-bottom: 1px solid #edf2f7; padding: 1.25rem; }
        .card-title { color: #2d3748; font-weight: 700; font-size: 1.1rem; }

        /* Tablo Tasarımı */
        .card-table .table { margin-bottom: 0; vertical-align: middle; }
        .table thead th { background-color: #f8fafc; text-transform: uppercase; font-size: 0.75rem; letter-spacing: 0.05em; color: #64748b; border-top: none; }

        /* Modern Küçük Buton Temeli */
        .action-btns .btn {
            min-width: auto;
            padding: 5px 12px;
            font-weight: 600;
            font-size: 0.8rem;
            border: none;
            border-radius: 6px;
            transition: all 0.2s ease;
            display: inline-flex;
            align-items: center;
            justify-content: center;
        }

        /* Düzenle - Pastel Mor */
        .btn-edit { background-color: #f5f3ff; color: #7c3aed; }
        .btn-edit:hover { background-color: #7c3aed; color: white; transform: translateY(-1px); }

        /* Sil - Pastel Kırmızı */
        .btn-delete { background-color: #fef2f2; color: #ef4444; }
        .btn-delete:hover { background-color: #ef4444; color: white; transform: translateY(-1px); }

        /* Kaydet - Pastel Yeşil */
        .btn-save { background-color: #ecfdf5; color: #10b981; }
        .btn-save:hover { background-color: #059669; color: white; }

        /* İptal - Nötr Gri */
        .btn-cancel { background-color: #f3f4f6; color: #6b7280; }
        .btn-cancel:hover { background-color: #4b5563; color: white; }

        /* Yeni Ekle Butonu */
        .btn-add-modern {
            background: #6366f1;
            color: white;
            border: none;
            border-radius: 8px;
            padding: 8px 20px;
            font-weight: 600;
            font-size: 0.9rem;
            transition: all 0.3s ease;
        }
        .btn-add-modern:hover {
            background: #4f46e5;
            box-shadow: 0 4px 12px rgba(99, 102, 241, 0.3);
            transform: translateY(-1px);
            color: white;
        }

        /* Input Form Odaklanma */
        .form-control:focus {
            border-color: #a5b4fc;
            box-shadow: 0 0 0 3px rgba(165, 180, 252, 0.2);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container py-5">
        
        <div class="d-flex justify-content-between align-items-center mb-4">
            <div>
                <h2 class="fw-bold mb-1" style="color: #1e293b;">Çalışma Yönetimi</h2>
                <p class="text-muted small mb-0">Portfolyo projelerinizi buradan yönetebilirsiniz.</p>
            </div>
            <span class="badge rounded-pill bg-soft-primary px-3 py-2" style="background: #e0e7ff; color: #4338ca;">Yönetici Paneli</span>
        </div>

        <div class="card shadow-sm mb-5">
            <div class="card-header">
                <h5 class="card-title mb-0"><i class="bi bi-list-task me-2"></i>Mevcut Çalışmalar</h5>
            </div>
            <div class="card-body p-0">
                <div class="table-responsive">
                    <asp:GridView 
                        ID="CalismaGridView" 
                        runat="server" 
                        AutoGenerateColumns="False"
                        DataKeyNames="CalismalarimId"
                        CssClass="table table-hover card-table"
                        GridLines="None"
                        OnRowDeleting="CalismaGridView_RowDeleting"
                        OnRowEditing="CalismaGridView_RowEditing"
                        OnRowCancelingEdit="CalismaGridView_RowCancelingEdit"
                        OnRowUpdating="CalismaGridView_RowUpdating">

                        <Columns>
                            <asp:TemplateField HeaderText="Proje Başlığı" HeaderStyle-CssClass="ps-4">
                                <ItemTemplate>
                                    <div class="ps-3">
                                        <span class="fw-semibold text-dark"><%# Eval("CalismaBaslik") %></span>
                                    </div>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtGvBaslik" runat="server" 
                                        Text='<%# Bind("CalismaBaslik") %>' 
                                        CssClass="form-control form-control-sm" />
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Açıklama">
                                <ItemTemplate>
                                    <span class="text-muted small"><%# Eval("CalismaAciklama") %></span>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtGvAciklama" runat="server" 
                                        Text='<%# Bind("CalismaAciklama") %>' 
                                        TextMode="MultiLine" 
                                        Rows="2" 
                                        CssClass="form-control form-control-sm" />
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="İşlemler" ItemStyle-CssClass="text-center action-btns" ItemStyle-Width="220px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="Edit" CssClass="btn btn-edit me-1">
                                        <i class="bi bi-pencil-square me-1"></i> Düzenle
                                    </asp:LinkButton>
                                    
                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" CssClass="btn btn-delete"
                                        OnClientClick="return confirm('Bu çalışmayı silmek istediğinize emin misiniz?');">
                                        <i class="bi bi-trash me-1"></i> Sil
                                    </asp:LinkButton>
                                </ItemTemplate>
                                
                                <EditItemTemplate>
                                    <asp:LinkButton ID="btnUpdate" runat="server" CommandName="Update" CssClass="btn btn-save me-1">
                                        <i class="bi bi-check-lg me-1"></i> Kaydet
                                    </asp:LinkButton>
                                    
                                    <asp:LinkButton ID="btnCancel" runat="server" CommandName="Cancel" CssClass="btn btn-cancel">
                                        <i class="bi bi-x-lg me-1"></i> İptal
                                    </asp:LinkButton>
                                </EditItemTemplate>
                            </asp:TemplateField>
                        </Columns>

                        <EmptyDataTemplate>
                            <div class="py-5 text-center text-muted">
                                <i class="bi bi-folder-x display-4"></i>
                                <p class="mt-2">Henüz bir çalışma eklenmemiş.</p>
                            </div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <div class="row justify-content-center">
            <div class="col-lg-8">
                <div class="card shadow-sm">
                    <div class="card-header text-center">
                        <h5 class="card-title mb-0">Yeni Çalışma Ekle</h5>
                    </div>
                    <div class="card-body p-4">
                        <div class="row g-3">
                            <div class="col-12">
                                <label class="form-label fw-bold small text-secondary">Çalışma Başlığı</label>
                                <asp:TextBox ID="txtYeniCalismaAd" runat="server" 
                                    CssClass="form-control" 
                                    placeholder="Örn: E-Ticaret Arayüz Tasarımı" />
                            </div>

                            <div class="col-12">
                                <label class="form-label fw-bold small text-secondary">Proje Detayları</label>
                                <asp:TextBox ID="txtYeniCalismaAciklama" runat="server" 
                                    TextMode="MultiLine" 
                                    Rows="3" 
                                    CssClass="form-control" 
                                    placeholder="Kullanılan teknolojiler ve projenin amacı..." />
                            </div>

                            <div class="col-12 text-center mt-4">
                                <asp:Button ID="btnCalismaEkle" runat="server" 
                                    Text="Yeni Çalışmayı Kaydet" 
                                    CssClass="btn btn-add-modern px-5" 
                                    OnClick="btnCalismaEkle_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>