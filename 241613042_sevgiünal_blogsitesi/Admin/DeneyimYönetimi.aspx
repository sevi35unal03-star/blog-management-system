<%@ Page Title="Deneyim Yönetimi" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="DeneyimYönetimi.aspx.cs" Inherits="_241613042_sevgiünal_blogsitesi.Admin.DeneyimYönetimi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <style>
        /* Genel Stil Ayarları */
        body { background-color: #f8f9fa; }
        .card { border: none; border-radius: 12px; overflow: hidden; box-shadow: 0 4px 20px rgba(0,0,0,0.05); }
        .card-header { background-color: #ffffff !important; border-bottom: 1px solid #edf2f7; padding: 1.25rem; }
        .card-title { color: #2d3748; font-weight: 700; font-size: 1.1rem; }

        /* Tablo Modernizasyonu */
        .card-table .table { margin-bottom: 0; vertical-align: middle; }
        .table thead th { background-color: #f8fafc; text-transform: uppercase; font-size: 0.75rem; letter-spacing: 0.05em; color: #64748b; }

        /* Modern Küçük Butonlar */
        .action-btns .btn {
            padding: 5px 12px;
            font-weight: 600;
            font-size: 0.8rem;
            border: none;
            border-radius: 6px;
            transition: all 0.2s ease;
            display: inline-flex;
            align-items: center;
            text-decoration: none;
        }

        .btn-edit { background-color: #f5f3ff; color: #7c3aed; }
        .btn-edit:hover { background-color: #7c3aed; color: white; transform: translateY(-1px); }

        .btn-delete { background-color: #fef2f2; color: #ef4444; }
        .btn-delete:hover { background-color: #ef4444; color: white; transform: translateY(-1px); }

        .btn-save { background-color: #ecfdf5; color: #10b981; }
        .btn-save:hover { background-color: #059669; color: white; }

        .btn-cancel { background-color: #f3f4f6; color: #6b7280; }
        .btn-cancel:hover { background-color: #4b5563; color: white; }

        .btn-add-modern {
            background: #6366f1;
            color: white;
            border-radius: 8px;
            padding: 10px 30px;
            font-weight: 600;
            transition: all 0.3s ease;
        }
        .btn-add-modern:hover { background: #4f46e5; transform: translateY(-1px); color: white; box-shadow: 0 4px 12px rgba(99, 102, 241, 0.3); }

        .form-label { font-weight: 600; font-size: 0.85rem; color: #4b5563; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container py-5">
        
        <div class="d-flex justify-content-between align-items-center mb-4">
            <div>
                <h2 class="fw-bold mb-1" style="color: #1e293b;">Deneyim Yönetimi</h2>
                <p class="text-muted small mb-0">İş geçmişinizi ve kariyer yolculuğunuzu düzenleyin.</p>
            </div>
            <i class="bi bi-briefcase text-primary fs-2"></i>
        </div>

        <div class="card shadow-sm mb-5">
            <div class="card-header">
                <h5 class="card-title mb-0"><i class="bi bi-journal-text me-2"></i>Kayıtlı Deneyimler</h5>
            </div>
            <div class="card-body p-0">
                <div class="table-responsive">
                    <asp:GridView ID="IsDeneyimiGridView" 
                        runat="server" 
                        DataKeyNames="İsDeneyimId" 
                        AutoGenerateColumns="False"
                        CssClass="table table-hover card-table"
                        GridLines="None"
                        OnRowDeleting="IsDeneyimiGridView_RowDeleting"
                        OnRowEditing="IsDeneyimiGridView_RowEditing"
                        OnRowCancelingEdit="IsDeneyimiGridView_RowCancelingEdit"
                        OnRowUpdating="IsDeneyimiGridView_RowUpdating">
                        
                        <Columns>
                            <asp:TemplateField HeaderText="Pozisyon">
                                <ItemTemplate><strong class="text-dark"><%# Eval("Pozisyon") %></strong></ItemTemplate>
                                <EditItemTemplate><asp:TextBox ID="txtGvPozisyon" runat="server" Text='<%# Bind("Pozisyon") %>' CssClass="form-control form-control-sm" /></EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Şirket">
                                <ItemTemplate><span class="badge bg-light text-dark border"><%# Eval("SirketAdi") %></span></ItemTemplate>
                                <EditItemTemplate><asp:TextBox ID="txtGvSirket" runat="server" Text='<%# Bind("SirketAdi") %>' CssClass="form-control form-control-sm" /></EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Başlangıç">
                                <ItemTemplate><%# Eval("BaslangicTarihi", "{0:dd.MM.yyyy}") %></ItemTemplate>
                                <EditItemTemplate><asp:TextBox ID="txtGvTarih" runat="server" Text='<%# Bind("BaslangicTarihi", "{0:dd.MM.yyyy}") %>' CssClass="form-control form-control-sm" /></EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Açıklama">
                                <ItemTemplate><span class="text-muted small"><%# Eval("Aciklama") %></span></ItemTemplate>
                                <EditItemTemplate><asp:TextBox ID="txtGvAciklama" runat="server" Text='<%# Bind("Aciklama") %>' TextMode="MultiLine" Rows="2" CssClass="form-control form-control-sm" /></EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="İşlemler" ItemStyle-CssClass="text-center action-btns" ItemStyle-Width="200px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbEdit" runat="server" CommandName="Edit" CssClass="btn btn-edit me-1"><i class="bi bi-pencil me-1"></i></asp:LinkButton>
                                    <asp:LinkButton ID="lbDelete" runat="server" CommandName="Delete" CssClass="btn btn-delete" OnClientClick="return confirm('Silmek istediğine emin misin?');"><i class="bi bi-trash"></i></asp:LinkButton>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:LinkButton ID="lbUpdate" runat="server" CommandName="Update" CssClass="btn btn-save me-1"><i class="bi bi-check-lg"></i></asp:LinkButton>
                                    <asp:LinkButton ID="lbCancel" runat="server" CommandName="Cancel" CssClass="btn btn-cancel"><i class="bi bi-x"></i></asp:LinkButton>
                                </EditItemTemplate>
                            </asp:TemplateField>
                        </Columns>

                        <EmptyDataTemplate>
                            <div class="p-5 text-center text-muted">Henüz bir deneyim kaydı bulunamadı.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <div class="row justify-content-center">
            <div class="col-lg-10">
                <div class="card shadow-sm">
                    <div class="card-header">
                        <h5 class="card-title mb-0">Yeni Deneyim Ekle</h5>
                    </div>
                    <div class="card-body p-4">
                        <div class="row g-3">
                            <div class="col-md-4">
                                <label class="form-label">Pozisyon Adı</label>
                                <asp:TextBox ID="txtYeniPozisyon" runat="server" CssClass="form-control" Placeholder="Örn: Yazılım Geliştirici" />
                            </div>
                            <div class="col-md-4">
                                <label class="form-label">Şirket Adı</label>
                                <asp:TextBox ID="txtYeniSirketAdi" runat="server" CssClass="form-control" Placeholder="Örn: Teknoloji A.Ş." />
                            </div>
                            <div class="col-md-4">
                                <label class="form-label">Başlangıç Tarihi</label>
                                <asp:TextBox ID="txtYeniBaslangicTarihi" runat="server" CssClass="form-control" Placeholder="GG.AA.YYYY" />
                            </div>
                            <div class="col-12">
                                <label class="form-label">İş Açıklaması</label>
                                <asp:TextBox ID="txtYeniAciklama" runat="server" CssClass="form-control" Placeholder="Görevleriniz ve başarılarınız..." TextMode="MultiLine" Rows="3" />
                            </div>
                            <div class="col-12 text-end mt-4">
                                <asp:Button ID="btnDeneyimEkle" runat="server" Text="Deneyimi Sisteme Ekle" CssClass="btn btn-add-modern" OnClick="btnDeneyimEkle_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>