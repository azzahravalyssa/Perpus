<%@ Page Title="Master Data Petugas" Language="VB" MasterPageFile="~/MasterPage.master"
    AutoEventWireup="false" CodeFile="MasterPetugas.aspx.vb" Inherits="MasterPetugas"
    MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .password-toggle
        {
            cursor: pointer;
            position: absolute;
            right: 10px;
            top: 10px;
        }
        
        /* style baris yang di klik */
        table.dataTable tbody tr.selected {
            background-color: #b0bed9 !important;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="Server">
    <form id="form1" runat="server" class="container mt-5">
    <div class="row">
        <div class="col-lg-12">
            <div class="card shadow-sm mb-4">
                <div class="card-header bg-primary text-white">
                    <h5 class="mb-0">
                        <i class="bi bi-person-badge me-2"></i>Formulir Data Petugas</h5>
                </div>
                <div class="card-body">
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="alert alert-danger"
                        HeaderText="Terdapat kesalahan pada formulir:" DisplayMode="BulletList" ShowSummary="true" />
                    <div class="row g-3">
                        <div class="col-md-4">
                            <label for="TxtPetugas" class="form-label fw-bold">
                                Kode Petugas <span class="text-danger">*</span></label>
                            <div class="input-group">
                                <span class="input-group-text"><i class="bi bi-person"></i></span>
                                <asp:TextBox ID="TxtPetugas" runat="server" CssClass="form-control" placeholder="Masukkan kode petugas"
                                    MaxLength="20"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvKodePetugas" runat="server" ControlToValidate="TxtPetugas"
                                    ErrorMessage="Kode Petugas harus diisi" Display="None">
                                </asp:RequiredFieldValidator>
                            </div>
                            <small class="text-muted">Maksimal 20 karakter</small>
                        </div>
                        <div class="col-md-4">
                            <label for="txtPassword" class="form-label fw-bold">
                                Password <span class="text-danger">*</span></label>
                            <div class="input-group position-relative">
                                <span class="input-group-text"><i class="bi bi-lock"></i></span>
                                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password"
                                    placeholder="Masukkan password" MinLength="6"></asp:TextBox>
                                <i class="bi bi-eye-slash password-toggle" id="togglePassword"></i>
                                <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                                    ErrorMessage="Password harus diisi" Display="None">
                                </asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revPassword" runat="server" ControlToValidate="txtPassword"
                                    ValidationExpression=".{6,}" ErrorMessage="Password minimal 6 karakter" Display="None">
                                </asp:RegularExpressionValidator>
                            </div>
                            <small class="text-muted">Minimal 6 karakter</small>
                        </div>
                        <div class="col-md-4">
                            <label for="ddlOptions" class="form-label fw-bold">
                                Pilih Level <span class="text-danger">*</span></label>
                            <div class="input-group">
                                <span class="input-group-text"><i class="bi bi-shield"></i></span>
                                <asp:DropDownList ID="ddlOptions" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="-- Pilih Level --" Value="" />
                                    <asp:ListItem Text="Admin" Value="1" />
                                    <asp:ListItem Text="User" Value="2" />
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvLevel" runat="server" ControlToValidate="ddlOptions"
                                    ErrorMessage="Level harus dipilih" InitialValue="" Display="None">
                                </asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="mt-4 d-flex flex-wrap gap-2">
                        <asp:Button ID="btnInput" runat="server" Text="Simpan" CssClass="btn btn-primary"
                            ToolTip="Simpan data petugas baru" />
                        <asp:Button ID="btnEdit" runat="server" Text="Edit" CssClass="btn btn-warning text-white"
                            ToolTip="Edit data petugas yang sudah ada" />
                        <asp:Button ID="btnHapus" runat="server" Text="Hapus" CssClass="btn btn-danger" ToolTip="Hapus data petugas"
                            OnClientClick="return confirm('Apakah Anda yakin ingin menghapus data ini?');"
                            CausesValidation="false" />
                        <asp:Button ID="btnClear" runat="server" Text="Bersihkan" CssClass="btn btn-secondary"
                            ToolTip="Bersihkan formulir" CausesValidation="false" />
                    </div>
                    <div class="mt-3">
                        <asp:Label ID="lblOutput" runat="server" EnableViewState="false"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-lg-12">
            <div class="card shadow-sm">
                <div class="card-header bg-primary text-white d-flex justify-content-between align-items-center">
                    <h5 class="mb-0">
                        <i class="bi bi-table me-2"></i>Data Petugas</h5>
                    <span class="badge bg-light text-dark" id="totalData">
                        <asp:Literal ID="litTotalData" runat="server"></asp:Literal>
                    </span>
                </div>
                <div class="card-body table-responsive">
                    <asp:ListView ID="LVReport" runat="server" GroupPlaceholderID="groupPlaceHolder1"
                        ItemPlaceholderID="itemPlaceHolder1" OnItemCommand="LVReport_ItemCommand">
                        <LayoutTemplate>
                            <table id="tablePetugas" class="table table-sm table-striped table-bordered w-100">
                                <thead class="bg-primary text-white text-center">
                                    <tr>
                                        <th scope="col">
                                            NO.
                                        </th>
                                        <th scope="col">
                                            ID
                                        </th>
                                        <th scope="col">
                                            KODE
                                        </th>
                                        <th scope="col">
                                            PASSWORD
                                        </th>
                                        <th scope="col">
                                            LEVEL
                                        </th>
                                        <th scope="col">
                                            AKSI
                                        </th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:PlaceHolder runat="server" ID="groupPlaceHolder1"></asp:PlaceHolder>
                                </tbody>
                            </table>
                        </LayoutTemplate>
                        <GroupTemplate>
                            <tr>
                                <asp:PlaceHolder runat="server" ID="itemPlaceHolder1"></asp:PlaceHolder>
                            </tr>
                        </GroupTemplate>
                        <ItemTemplate>
                            <td class="text-center">
                                <%# Container.DataItem("no") %>
                            </td>
                            <td class="text-center">
                                <%# Container.DataItem("Id") %>
                            </td>
                            <td class="text-center">
                                <%# Container.DataItem("kodepetugas") %>
                                <asp:Label ID="lblKodePetugas" runat="server" Text='<%# Eval("kodepetugas") %>' Visible="false"></asp:Label>
                            </td>
                            <td class="text-center">
                                <%# Container.DataItem("pwdpetugas") %>
                                <asp:Label ID="lblPassword" runat="server" Text='<%# Eval("pwdpetugas") %>' Visible="false"></asp:Label>
                            </td>
                            <td class="text-center">
                                <%# Container.DataItem("lvpetugas") %>
                                <asp:Label ID="lblLevel" runat="server" Text='<%# Eval("lvpetugas") %>' Visible="false"></asp:Label>
                            </td>
                            <td class="text-center">
                                <asp:LinkButton ID="btnSelect" runat="server" CssClass="btn btn-sm btn-info text-white me-1"
                                    CommandName="PilihData" CommandArgument='<%# Container.DisplayIndex %>' ToolTip="Pilih data ini"
                                    CausesValidation="false">
                                        <i class="bi bi-check-square me-1"></i>Pilih
                                </asp:LinkButton>
                                <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-sm btn-danger" CommandName="HapusData"
                                    CommandArgument='<%# Eval("kodepetugas") %>' OnClientClick="return confirm('Apakah Anda yakin ingin menghapus data ini?');"
                                    ToolTip="Hapus data ini" CausesValidation="false">
                                        <i class="bi bi-trash me-1"></i>Hapus
                                </asp:LinkButton>
                            </td>
                        </ItemTemplate>
                        <EmptyDataTemplate>
                            <div class="alert alert-info text-center">
                                <i class="bi bi-info-circle me-2"></i>Tidak ada data petugas yang tersedia.
                            </div>
                        </EmptyDataTemplate>
                    </asp:ListView>
                </div>
            </div>
        </div>
    </div>
    </form>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="modal_script" runat="Server">

    <script type="text/javascript">
        // var untuk lacak inisialisasi
        var tableInitialized = false;
        
        function initializeTable() {
            // cek inisialisasi
            if (!$.fn.DataTable.isDataTable('#tablePetugas')) {
                $('#tablePetugas').DataTable({
                    'lengthChange': true,
                    'lengthMenu': [[-1, 10, 25, 50], ['Semua', 10, 25, 50]],
                    fixedHeader: { headerOffset: 51 },
                    language: {
                        search: "Cari:",
                        lengthMenu: "Tampilkan _MENU_ data",
                        zeroRecords: "Tidak ada data yang ditemukan",
                        info: "Menampilkan _START_ sampai _END_ dari _TOTAL_ data",
                        infoEmpty: "Tidak ada data yang tersedia",
                        infoFiltered: "(difilter dari _MAX_ total data)",
                        paginate: {
                            first: "Pertama",
                            last: "Terakhir",
                            next: "Selanjutnya",
                            previous: "Sebelumnya"
                        }
                    }
                });
                tableInitialized = true;
            }
        }

        $(document).ready(function () {
            // inisialisasi jika belum
            initializeTable();

            // Toggle password
            $('#togglePassword').click(function () {
                const passwordField = $('#<%= txtPassword.ClientID %>');
                const passwordToggleIcon = $(this);

                if (passwordField.attr('type') === 'password') {
                    passwordField.attr('type', 'text');
                    passwordToggleIcon.removeClass('bi-eye-slash').addClass('bi-eye');
                } else {
                    passwordField.attr('type', 'password');
                    passwordToggleIcon.removeClass('bi-eye').addClass('bi-eye-slash');
                }
            });

            // Highlight row 
            $('#tablePetugas tbody').on('click', 'tr', function () {
                if (!$(this).hasClass('selected')) {
                    $('#tablePetugas tbody tr.selected').removeClass('selected');
                    $(this).addClass('selected');
                }
            });
        });

        // Hook AJAX events
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                // Reinisialisasi setelah postback
                initializeTable();
                
                // Toggle password postback
                $('#togglePassword').click(function () {
                    const passwordField = $('#<%= txtPassword.ClientID %>');
                    const passwordToggleIcon = $(this);

                    if (passwordField.attr('type') === 'password') {
                        passwordField.attr('type', 'text');
                        passwordToggleIcon.removeClass('bi-eye-slash').addClass('bi-eye');
                    } else {
                        passwordField.attr('type', 'password');
                        passwordToggleIcon.removeClass('bi-eye').addClass('bi-eye-slash');
                    }
                });

                // Highlight row postback
                $('#tablePetugas tbody').on('click', 'tr', function () {
                    if (!$(this).hasClass('selected')) {
                        $('#tablePetugas tbody tr.selected').removeClass('selected');
                        $(this).addClass('selected');
                    }
                });
            });
        }
    </script>

</asp:Content>