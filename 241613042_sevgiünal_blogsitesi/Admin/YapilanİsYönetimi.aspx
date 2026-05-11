<%@ Page Title="Yapılan İş Yönetimi" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="YapilanİsYönetimi.aspx.cs" Inherits="_241613042_sevgiünal_blogsitesi.Admin.YapilanİsYönetimi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <style>
        /* Genel Arka Plan ve Kart Ayarları */
        body { background-color: #f8f9fa; }
        .card { border: none; border-radius: 12px; overflow: hidden; box-shadow: 0 4px 20px rgba(0,0,0,0.05); }
        .card-header { background-color: #ffffff !important; border-bottom: 1px solid #edf2f7; padding: 1.25rem; }
        .card-title { color: #2d3748; font-weight: 700; font-size: 1.1rem; }

        /* Tablo Tasarımı */
        .card-table .table { margin-bottom: 0; vertical-align: middle; }
        .table thead th { background-color: #f8fafc; text-transform: uppercase; font-size: 0.75rem; letter-spacing: 0.05em; color: #64748b; border-top: none; }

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
            justify-content: center;
        }

        .btn-edit { background-color: #f5f3ff; color: #7c3aed; }
        .btn-edit:hover { background-color: #7c3aed; color: white; transform: translateY(-1px); }

        .btn-delete { background-color: #fef2f2; color: #ef4444; }
        .btn-delete:hover { background-color: #ef4444; color: white; transform: translateY(-1px); }

        .btn-save { background-color: #ecfdf5; color: #10b981; }
        .btn-save:hover { background-color: #059669; color: white; }

        .btn-cancel { background-color: #f3f4f6; color: #6b7280; }
        .btn-cancel:hover { background-color: #4b5563; color: white; }

        /* Yeni Ekle Butonu */
        .btn-add-modern {
            background: #6366f1;
            color: white;
            border: none;
            border-radius: 8px;
            padding: 10px 25px;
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

        .form-control:focus { border-color: #a5b4fc; box-shadow: 0 0 0 3px rgba(165, 180, 252, 0.2); }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container py-5">
        
        <div class="d-flex justify-content-between align-items-center mb-4">
            <div>
                <h2 class="fw-bold mb-1" style="color: #1e293b;">Yapılan İş Yönetimi</h2>
                <p class="text-muted small mb-0">Hizmetlerinizi veya tamamladığınız iş kategorilerini yönetin.</p>
            </div>
            <i class="bi bi-gear-wide-connected text-primary fs-2"></i>
        </div>

        <div class="card shadow-sm mb-5">
            <div class="card-header">
                <h5 class="card-title mb-0"><i class="bi bi-stack me-2"></i>Kayıtlı İşler</h5>
            </div>
            <div class="card-body p-0">
                <div class="table-responsive">
                    <asp:GridView ID="YapilanİsGridView" 
                        runat="server" 
                        DataKeyNames="YapilanİsId" 
                        AutoGenerateColumns="False"
                        CssClass="table table-hover card-table"
                        GridLines="None"
                        OnRowDeleting="YapilanİsGridView_RowDeleting"
                        OnRowEditing="YapilanİsGridView_RowEditing"
                        OnRowCancelingEdit="YapilanİsGridView_RowCancelingEdit"
                        OnRowUpdating="YapilanİsGridView_RowUpdating">

                        <Columns>
                            <%-- Arka plan kodunun (Controls[0]) çalışması için EditItemTemplate sade tutulmuştur
                                yoksa idye göre kodlsr tekrar düzenlenmelidir. --%>
                            <asp:TemplateField HeaderText="Başlık">
                                <ItemTemplate>
                                    <span class="fw-semibold text-dark"><%# Eval("Baslik") %></span>
                                </ItemTemplate>
                                <EditItemTemplate><asp:TextBox ID="txtGvBaslik" runat="server" Text='<%# Bind("Baslik") %>' CssClass="form-control form-control-sm" /></EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Açıklama">
                                <ItemTemplate>
                                    <span class="text-muted small"><%# Eval("Aciklama") %></span>
                                </ItemTemplate>
                                <EditItemTemplate><asp:TextBox ID="txtGvAciklama" runat="server" Text='<%# Bind("Aciklama") %>' TextMode="MultiLine" Rows="2" CssClass="form-control form-control-sm" /></EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="İşlemler" ItemStyle-CssClass="text-center action-btns" ItemStyle-Width="200px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="Edit" CssClass="btn btn-edit me-1">
                                        <i class="bi bi-pencil-square me-1"></i> Düzenle
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" CssClass="btn btn-delete"
                                        OnClientClick="return confirm('Bu kaydı silmek istediğinize emin misiniz?');">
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
                                <i class="bi bi-clipboard-x display-4"></i>
                                <p class="mt-2">Henüz bir iş eklenmemiş.</p>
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
                        <h5 class="card-title mb-0">Yeni İş Bilgisi Ekle</h5>
                    </div>
                    <div class="card-body p-4">
                        <div class="row g-3">
                            <div class="col-12">
                                <label class="form-label fw-bold small text-secondary">İş Başlığı</label>
                                <asp:TextBox ID="txtYeniBaslik" runat="server" CssClass="form-control" placeholder="Örn: Web Geliştirme" />
                            </div>

                            <div class="col-12">
                                <label class="form-label fw-bold small text-secondary">Açıklama</label>
                                <asp:TextBox ID="txtYeniAciklama" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" placeholder="Hizmet detaylarını buraya yazın..." />
                            </div>

                            <div class="col-12 text-center mt-4">
                                <asp:Button ID="btnYapilanİsEkle" runat="server" Text="Yapılan İşi Ekle" CssClass="btn btn-add-modern px-5" OnClick="btnYapilanİsEkle_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>