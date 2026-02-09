<%@ Page Title="Master Data Anggota" Language="VB" MasterPageFile="~/MasterPage.master"
    AutoEventWireup="false" CodeFile="MasterAnggota.aspx.vb" Inherits="MasterAnggota"
    MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">
        //// Fungsi scroll ke form
        //function scrollToForm() {
        //    $('html, body').animate({
        //        scrollTop: $("#formInputArea").offset().top - 100
        //    }, 500);
        //}

        //// Fungsi konfirmasi hapus
        //function confirmDelete() {
        //    return confirm('Apakah Anda yakin akan menghapus data ini?');
        //}

        //// Fungsi inisialisasi DataTable
        //function initializeTable() {
        //    $(document).ready(function () {
        //        $('#tableAnggota').DataTable({
        //            "language": {
        //                "url": "//cdn.datatables.net/plug-ins/1.10.25/i18n/Indonesian.json"
        //            },
        //            "responsive": true,
        //            "paging": true,
        //            "searching": true,
        //            "ordering": true,
        //            "info": true,
        //            "lengthMenu": [[5, 10, 25, 50, -1], [5, 10, 25, 50, "Semua"]]
        //        });
        //    });
        //}

        //// Panggil inisialisasi table setelah halaman dimuat
        //$(document).ready(function () {
        //    initializeTable();
        });
    </script>

    <style type="text/css">
        /*
        .password-toggle {
            cursor: pointer;
            position: absolute;
            right: 10px;
            top: 10px;
        }*/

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
                            <i class="bi bi-person-badge me-2"></i>Formulir Data Anggota</h5>
                    </div>
                    <div class="card-body">
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="alert alert-danger"
                            HeaderText="Terdapat kesalahan pada formulir:" DisplayMode="BulletList" ShowSummary="true" />
                        <div class="row g-3">
                            <div class="col-md-4">
                                <label for="txtAnggota" class="form-label fw-bold">
                                    Kode Anggota <span class="text-danger">*</span></label>
                                <div class="input-group">
                                    <span class="input-group-text"><i class="bi bi-person"></i></span>
                                    <asp:TextBox ID="txtAnggota" runat="server" CssClass="form-control" placeholder="Masukkan kode anggota"
                                        MaxLength="20"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvKodeAnggota" runat="server" ControlToValidate="txtAnggota"
                                        ErrorMessage="Kode Anggota harus diisi" Display="None">
                                    </asp:RequiredFieldValidator>
                                </div>
                                <small class="text-muted">Maksimal 20 karakter</small>
                            </div>
                            <div class="col-md-4">
                                <label for="txtnama" class="form-label fw-bold">
                                    Nama Anggota <span class="text-danger">*</span></label>
                                <div class="input-group">
                                    <span class="input-group-text"><i class="bi bi-person-badge"></i></span>
                                    <asp:TextBox ID="txtnama" runat="server" CssClass="form-control" placeholder="Masukkan nama anggota"
                                        MaxLength="50"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvNama" runat="server" ControlToValidate="txtnama"
                                        ErrorMessage="Nama Anggota harus diisi" Display="None">
                                    </asp:RequiredFieldValidator>
                                </div>
                                <small class="text-muted">Maksimal 50 karakter</small>
                            </div>
                            <div class="col-md-4">
                                <label for="ddlOptions" class="form-label fw-bold">
                                    Jenis Kelamin <span class="text-danger">*</span></label>
                                <div class="input-group">
                                    <span class="input-group-text"><i class="bi bi-gender-ambiguous"></i></span>
                                    <asp:DropDownList ID="ddlOptions" runat="server" CssClass="form-select">
                                        <asp:ListItem Text="-- Pilih Jenis Kelamin --" Value="" />
                                        <asp:ListItem Text="Pria" Value="1" />
                                        <asp:ListItem Text="Wanita" Value="2" />
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvJenisKelamin" runat="server" ControlToValidate="ddlOptions"
                                        ErrorMessage="Jenis Kelamin harus dipilih" InitialValue="" Display="None">
                                    </asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <label for="txtalamat" class="form-label fw-bold">
                                    Alamat Anggota <span class="text-danger">*</span></label>
                                <div class="input-group">
                                    <span class="input-group-text"><i class="bi bi-house"></i></span>
                                    <asp:TextBox ID="txtalamat" runat="server" CssClass="form-control" placeholder="Masukkan alamat anggota"
                                        TextMode="MultiLine" Rows="2"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvAlamat" runat="server" ControlToValidate="txtalamat"
                                        ErrorMessage="Alamat harus diisi" Display="None">
                                    </asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <label for="txthp" class="form-label fw-bold">
                                    No. Telepon</label>
                                <div class="input-group">
                                    <span class="input-group-text"><i class="bi bi-telephone"></i></span>
                                    <asp:TextBox ID="txthp" runat="server" CssClass="form-control" placeholder="Masukkan nomor telepon"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revTelepon" runat="server" ControlToValidate="txthp"
                                        ValidationExpression="^[0-9]*$" ErrorMessage="Nomor Telepon hanya boleh berisi angka"
                                        Display="None">
                                    </asp:RegularExpressionValidator>
                                </div>
                                <small class="text-muted">Hanya masukkan angka</small>
                            </div>
                        </div>
                        <div class="mt-4 d-flex flex-wrap gap-2">
                            <asp:Button ID="btnInput" runat="server" Text="Simpan" CssClass="btn btn-primary"
                                ToolTip="Simpan data anggota baru" />
                            <asp:Button ID="btnEdit" runat="server" Text="Edit" CssClass="btn btn-warning text-white"
                                ToolTip="Edit data anggota yang sudah ada" />
                            <asp:Button ID="btnHapus" runat="server" Text="Hapus" CssClass="btn btn-danger" ToolTip="Hapus data anggota"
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
            <!-- Data Table Card -->
            <div class="col-lg-12">
                <div class="card shadow-sm">
                    <div class="card-header bg-primary text-white d-flex justify-content-between align-items-center">
                        <h5 class="mb-0">
                            <i class="bi bi-table me-2"></i>Data Anggota</h5>
                        <span class="badge bg-light text-dark" id="totalData">
                            <asp:Literal ID="litTotalData" runat="server"></asp:Literal>
                        </span>
                    </div>
                    <div class="card-body table-responsive">
                        <asp:ListView ID="LVReport" runat="server" GroupPlaceholderID="groupPlaceHolder1"
                            ItemPlaceholderID="itemPlaceHolder1" OnItemCommand="LVReport_ItemCommand">
                            <LayoutTemplate>
                                <table id="tableAnggota" class="table table-sm report table-striped table-bordered w-100">
                                    <thead class="bg-primary text-white text-center">
                                        <tr>
                                            <th scope="col">NO.
                                            </th>
                                            <th scope="col">ID
                                            </th>
                                            <th scope="col">KODE
                                            </th>
                                            <th scope="col">NAMA
                                            </th>
                                            <th scope="col">JENIS KELAMIN
                                            </th>
                                            <th scope="col">ALAMAT
                                            </th>
                                            <th scope="col">TELEPON
                                            </th>
                                            <th scope="col">AKSI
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
                                    <%# Eval("no") %>
                                </td>
                                <td class="text-center">
                                    <%# Eval("Id") %>
                                </td>
                                <td class="text-center">
                                    <%# Eval("KodeAnggota") %>
                                    <asp:Label ID="lblKodeAnggota" runat="server" Text='<%# Eval("KodeAnggota") %>' Visible="false"></asp:Label>
                                </td>
                                <td>
                                    <%# Eval("NamaAnggota") %>
                                    <asp:Label ID="lblNamaAnggota" runat="server" Text='<%# Eval("NamaAnggota") %>' Visible="false"></asp:Label>
                                </td>
                                <td class="text-center">
                                    <%# Eval("JenisKelamin") %>
                                    <asp:Label ID="lblJenisKelamin" runat="server" Text='<%# Eval("JenisKelamin") %>'
                                        Visible="false"></asp:Label>
                                </td>
                                <td>
                                    <%# Eval("AlamatAnggota") %>
                                    <asp:Label ID="lblAlamatAnggota" runat="server" Text='<%# Eval("AlamatAnggota") %>'
                                        Visible="false"></asp:Label>
                                </td>
                                <td class="text-center">
                                    <%# Eval("NoHp") %>
                                    <asp:Label ID="lblNoHp" runat="server" Text='<%# Eval("NoHp") %>' Visible="false"></asp:Label>
                                </td>
                                <td class="text-center">
                                    <asp:LinkButton ID="btnSelect" runat="server" CssClass="btn btn-sm btn-info text-white me-1"
                                        CommandName="PilihData" CommandArgument='<%# Container.DataItemIndex %>' ToolTip="Pilih data ini"
                                        CausesValidation="false">
            <i class="bi bi-check-square me-1"></i>Pilih
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-sm btn-danger"
                                        CommandName="HapusData" CommandArgument='<%# Eval("KodeAnggota") %>'
                                        OnClientClick="return confirm('Apakah Anda yakin ingin menghapus data ini?');"
                                        ToolTip="Hapus data ini" CausesValidation="false">
            <i class="bi bi-trash me-1"></i>Hapus
                                    </asp:LinkButton>
                                </td>
                            </ItemTemplate>
                            <EmptyDataTemplate>
                                <div class="alert alert-info text-center">
                                    <i class="bi bi-info-circle me-2"></i>Tidak ada data anggota yang tersedia.
                                </div>
                            </EmptyDataTemplate>
                        </asp:ListView>
                        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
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
            if (!$.fn.DataTable.isDataTable('#tableAnggota')) {
                $('#tableAnggota').DataTable({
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

            // Highlight row 
            $('#tableAnggota tbody').on('click', 'tr', function () {
                if (!$(this).hasClass('selected')) {
                    $('#tableAnggota tbody tr.selected').removeClass('selected');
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

                // Highlight row postback
                $('#tableAnggota tbody').on('click', 'tr', function () {
                    if (!$(this).hasClass('selected')) {
                        $('#tableAnggota tbody tr.selected').removeClass('selected');
                        $(this).addClass('selected');
                    }
                });
            });
        }
    </script>

</asp:Content>
