<%@ Page Title="Yetenek Yönetimi" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="YetenekYönetimi.aspx.cs" Inherits="_241613042_sevgiünal_blogsitesi.Admin.YetenekYönetimi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <style>
        /* Genel Stil Ayarları */
        body { background-color: #f8f9fa; }
        .card { border: none; border-radius: 12px; overflow: hidden; box-shadow: 0 4px 20px rgba(0,0,0,0.05); }
        .card-header { background-color: #ffffff !important; border-bottom: 1px solid #edf2f7; padding: 1.25rem; }
        .card-title { color: #2d3748; font-weight: 700; font-size: 1.1rem; }

        /* Tablo Tasarımı */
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

        /* Yeni Ekle Butonu */
        .btn-add-modern {
            background: #6366f1;
            color: white;
            border: none;
            border-radius: 8px;
            padding: 10px 30px;
            font-weight: 600;
            transition: all 0.3s ease;
        }
        .btn-add-modern:hover { 
            background: #4f46e5; 
            transform: translateY(-1px); 
            color: white; 
            box-shadow: 0 4px 12px rgba(99, 102, 241, 0.3); 
        }

        /* İlerleme Çubuğu (Progress Bar) */
        .progress { height: 8px; border-radius: 10px; background-color: #e9ecef; }
        .progress-bar { background-color: #6366f1; border-radius: 10px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container py-5">
        
        <div class="d-flex justify-content-between align-items-center mb-4">
            <div>
                <h2 class="fw-bold mb-1" style="color: #1e293b;">Yetenek Yönetimi</h2>
                <p class="text-muted small mb-0">Teknik yetkinliklerinizi ve uzmanlık seviyelerinizi güncelleyin.</p>
            </div>
            <i class="bi bi-lightning-charge text-warning fs-2"></i>
        </div>

        <div class="card shadow-sm mb-5">
            <div class="card-header">
                <h5 class="card-title mb-0"><i class="bi bi-bar-chart-line me-2"></i>Mevcut Yetenekler</h5>
            </div>
            <div class="card-body p-0">
                <div class="table-responsive">
                    <asp:GridView ID="YetenekGridView" 
                        runat="server" 
                        DataKeyNames="YetenekId" 
                        AutoGenerateColumns="False"
                        CssClass="table table-hover card-table"
                        GridLines="None"
                        OnRowDeleting="YetenekGridView_RowDeleting"
                        OnRowEditing="YetenekGridView_RowEditing"
                        OnRowCancelingEdit="YetenekGridView_RowCancelingEdit"
                        OnRowUpdating="YetenekGridView_RowUpdating">
                        
                        <Columns>
                          
                            
                            <asp:TemplateField HeaderText="Yetenek Adı">
                                <ItemTemplate><strong class="text-dark"><%# Eval("YetenekAdi") %></strong></ItemTemplate>
                                <EditItemTemplate><asp:TextBox ID="txtGvYetenek" runat="server" Text='<%# Bind("YetenekAdi") %>' CssClass="form-control form-control-sm" /></EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Seviye (%)">
                                <ItemTemplate>
                                    <div class="d-flex align-items-center">
                                        <div class="progress w-100 me-2">
                                            <div class="progress-bar" role="progressbar" style='<%# "width: " + Eval("YetenekYüzdesi") + "%" %>'></div>
                                        </div>
                                        <span class="small fw-bold text-muted"><%# Eval("YetenekYüzdesi") %>%</span>
                                    </div>
                                </ItemTemplate>
                                <EditItemTemplate><asp:TextBox ID="txtGvYüzde" runat="server" Text='<%# Bind("YetenekYüzdesi") %>' CssClass="form-control form-control-sm" TextMode="Number" /></EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="İşlemler" ItemStyle-CssClass="text-center action-btns" ItemStyle-Width="200px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbEdit" runat="server" CommandName="Edit" CssClass="btn btn-edit me-1"><i class="bi bi-pencil me-1"></i> Düzenle</asp:LinkButton>
                                    <asp:LinkButton ID="lbDelete" runat="server" CommandName="Delete" CssClass="btn btn-delete" OnClientClick="return confirm('Bu yeteneği silmek istediğine emin misin?');"><i class="bi bi-trash"></i></asp:LinkButton>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:LinkButton ID="lbUpdate" runat="server" CommandName="Update" CssClass="btn btn-save me-1"><i class="bi bi-check-lg"></i> Kaydet</asp:LinkButton>
                                    <asp:LinkButton ID="lbCancel" runat="server" CommandName="Cancel" CssClass="btn btn-cancel"><i class="bi bi-x"></i></asp:LinkButton>
                                </EditItemTemplate>
                            </asp:TemplateField>
                        </Columns>

                        <EmptyDataTemplate>
                            <div class="p-5 text-center text-muted">Henüz bir yetenek eklenmemiş.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <div class="row justify-content-center">
            <div class="col-lg-8">
                <div class="card shadow-sm">
                    <div class="card-header">
                        <h5 class="card-title mb-0">Yeni Yetenek Ekle</h5>
                    </div>
                    <div class="card-body p-4">
                        <div class="row g-3">
                            <div class="col-md-8">
                                <label class="form-label fw-bold small text-secondary">Yetenek Adı</label>
                                <asp:TextBox ID="txtYeniYetenekAdi" runat="server" CssClass="form-control" Placeholder="Örn: C#, ASP.NET, SQL" />
                            </div>
                            <div class="col-md-4">
                                <label class="form-label fw-bold small text-secondary">Yüzde (%)</label>
                                <asp:TextBox ID="txtYeniYetenekYuzdesi" runat="server" CssClass="form-control" Placeholder="0-100" TextMode="Number" />
                            </div>
                            <div class="col-12 text-center mt-4">
                                <asp:Button ID="btnYetenekEkle" runat="server" Text="Yetenek Ekle" CssClass="btn btn-add-modern px-5" OnClick="btnYetenekEkle_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>