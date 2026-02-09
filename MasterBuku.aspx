<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="MasterBuku.aspx.vb" Inherits="MasterBuku" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <style>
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
                            <i class="bi bi-person-badge me-2"></i>Formulir Data Buku</h5>
                    </div>

                    <div class="card-body">
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="alert alert-danger"
                            HeaderText="Terdapat kesalahan pada formulir:" DisplayMode="BulletList" ShowSummary="true" />

                        <div class="row g-3">
                            <div class="col-md-4">
                                <span>Kode Buku</span>
                                <div class="input-group input-group-joined">
                                    <asp:TextBox ID="txtbuku" runat="server" CssClass="form-control" TextMode="SingleLine"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvKodeBuku" runat="server" ControlToValidate="txtBuku"
                                        ErrorMessage="Kode Buku harus diisi" Display="None">
                                    </asp:RequiredFieldValidator>
                                </div>
                            </div>

                            <div class="form-group col-lg-4">
                                <span>Judul Buku</span>
                                <div class="input-group input-group-joined">
                                    <asp:TextBox ID="txtjudul" runat="server" CssClass="form-control" TextMode="SingleLine"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvJudul" runat="server" ControlToValidate="txtjudul"
                                        ErrorMessage="Judul Buku harus diisi" Display="None">
                                    </asp:RequiredFieldValidator>
                                </div>
                            </div>

                            <div class="form-group col-lg-4">
                                <span>Pengarang Buku</span>
                                <div class="input-group input-group-joined">
                                    <asp:TextBox ID="txtpengarang" runat="server" CssClass="form-control" TextMode="SingleLine"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvPengarang" runat="server" ControlToValidate="txtpengarang"
                                        ErrorMessage="Nama Pengarang harus diisi" Display="None">
                                    </asp:RequiredFieldValidator>
                                </div>
                            </div>

                            <div class="form-group col-lg-4">
                                <span>Penerbit Buku</span>
                                <div class="input-group input-group-joined">
                                    <asp:TextBox ID="txtpenerbit" runat="server" CssClass="form-control" TextMode="SingleLine"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvPenerbit" runat="server" ControlToValidate="txtpenerbit"
                                        ErrorMessage="Nama Penerbit harus diisi" Display="None">
                                    </asp:RequiredFieldValidator>
                                </div>
                            </div>

                            <div class="form-group col-lg-4">
                                <span>Tahun Buku</span>
                                <div class="input-group input-group-joined">
                                    <asp:TextBox ID="txtahun" runat="server" CssClass="form-control" TextMode="SingleLine"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revTahun" runat="server" ControlToValidate="txtahun"
                                        ValidationExpression="^[0-9]*$" ErrorMessage="Tahun Buku hanya boleh berisi angka"
                                        Display="None">
                                    </asp:RegularExpressionValidator>
                                </div>
                            </div>

                            <div class="form-group col-lg-4">
                                <span>Stok Buku</span>
                                <div class="input-group input-group-joined">
                                    <asp:TextBox ID="txtstok" runat="server" CssClass="form-control" TextMode="SingleLine"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revStok" runat="server" ControlToValidate="txtstok"
                                        ValidationExpression="^[0-9]*$" ErrorMessage="Stok hanya boleh berisi angka"
                                        Display="None">
                                    </asp:RegularExpressionValidator>
                                </div>
                            </div>

                            <div class="form-group col-lg-12">
                                <asp:Button
                                    ID="btnInput"
                                    runat="server"
                                    Text="Input"
                                    CssClass="btn btn-primary me-2"
                                    ToolTip="Simpan data buku baru" />

                                <asp:Button
                                    ID="btnEdit"
                                    runat="server"
                                    Text="Edit"
                                    CssClass="btn btn-warning me-2"
                                    ToolTip="Edit data buku yang sudah ada" />

                                <asp:Button
                                    ID="btnHapus"
                                    runat="server"
                                    Text="Hapus"
                                    CssClass="btn btn-danger"
                                    ToolTip="Hapus data buku"
                                    OnClientClick="return confirm('Apakah Anda yakin ingin menghapus data ini?');"
                                    CausesValidation="false" />

                                <asp:Button
                                    ID="btnClear"
                                    runat="server"
                                    Text="Clear"
                                    CssClass="btn btn-warning"
                                    ToolTip="Bersihkan formulir"
                                    CausesValidation="false" />
                            </div>

                            <div class="mt-3">
                                <asp:Label ID="lblOutput" runat="server" EnableViewState="false"></asp:Label>
                            </div>

                            <%--  TABEL --%>
                            <div class="col-lg-12">
                                <div class="card shadow-sm">
                                    <div class="card-header bg-primary text-white d-flex justify-content-between align-items-center">
                                        <h5 class="mb-0">
                                            <i class="bi bi-table me-2"></i>Data Buku</h5>
                                        <span class="badge bg-light text-dark" id="totalData">
                                            <asp:Literal ID="litTotalData" runat="server"></asp:Literal>
                                        </span>
                                    </div>
                                    <div class="card-body table-responsive">
                                        <asp:ListView ID="LVReport" runat="server" GroupPlaceholderID="groupPlaceHolder1"
                                            ItemPlaceholderID="itemPlaceHolder1" OnItemCommand="LVReport_ItemCommand">
                                            <LayoutTemplate>
                                                <table id="tableBuku" class="table table-sm report table-striped table-bordered w-100">
                                                    <thead class="bg-primary text-white text-center">
                                                        <tr>
                                                            <th scope="col">NO.
                                                            </th>
                                                            <th scope="col">KODE BUKU
                                                            </th>
                                                            <th scope="col">JUDUL BUKU
                                                            </th>
                                                            <th scope="col">PENGARANG BUKU
                                                            </th>
                                                            <th scope="col">PENERBIT BUKU
                                                            </th>
                                                            <th scope="col">TAHUN BUKU
                                                            </th>
                                                            <th scope="col">STOK BUKU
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
                                                    <%# Eval("KodeBuku") %>
                                                     <asp:Label ID="lblKodeBuku" runat="server" Text='<%# Eval("KodeBuku") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td class="text-center">
                                                    <%# Eval("JudulBuku") %>
                                                    <asp:Label ID="lblJudulBuku" runat="server" Text='<%# Eval("JudulBuku") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <%# Eval("PengarangBuku") %>
                                                    <asp:Label ID="lblPengarang" runat="server" Text='<%# Eval("PengarangBuku") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td class="text-center">
                                                    <%# Eval("PenerbitBuku") %>
                                                    <asp:Label ID="lblpenerbit" runat="server" Text='<%# Eval("PenerbitBuku") %>'
                                                        Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <%# Eval("TahunBuku") %>
                                                    <asp:Label ID="lbltahun" runat="server" Text='<%# Eval("TahunBuku") %>'
                                                        Visible="false"></asp:Label>
                                                </td>
                                                <td class="text-center">
                                                    <%# Eval("StokBuku") %>
                                                    <asp:Label ID="lblstok" runat="server" Text='<%# Eval("StokBuku") %>' Visible="false"></asp:Label>
                                                </td>
                                                <td class="text-center">
                                                    <asp:LinkButton ID="btnSelect" runat="server" CssClass="btn btn-sm btn-info text-white me-1"
                                                        CommandName="PilihData" CommandArgument='<%# Container.DataItemIndex %>' ToolTip="Pilih data ini"
                                                        CausesValidation="false">
                                                        <i class="bi bi-check-square me-1"></i>Pilih
                                                    </asp:LinkButton>
                                                    <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-sm btn-danger"
                                                        CommandName="HapusData" CommandArgument='<%# Eval("KodeBuku") %>'
                                                        OnClientClick="return confirm('Apakah Anda yakin ingin menghapus data ini?');"
                                                        ToolTip="Hapus data ini" CausesValidation="false">
                                                        <i class="bi bi-trash me-1"></i>Hapus
                                                    </asp:LinkButton>
                                                </td>
                                            </ItemTemplate>
                                            <EmptyDataTemplate>
                                                <div class="alert alert-info text-center">
                                                    <i class="bi bi-info-circle me-2"></i>Tidak ada data buku yang tersedia.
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
        var tableInitialized = false;

        function initializeTable() {
            if (!$.fn.DataTable.isDataTable('#tableBuku')) {
                $('#tableBuku').DataTable({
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
            initializeTable();

            $('#tableBuku tbody').on('click', 'tr', function () {
                if (!$(this).hasClass('selected')) {
                    $('#tableBuku tbody tr.selected').removeClass('selected');
                    $(this).addClass('selected');
                }
            });
        });

        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                initializeTable();

                $('#tableBuku tbody').on('click', 'tr', function () {
                    if (!$(this).hasClass('selected')) {
                        $('#tableBuku tbody tr.selected').removeClass('selected');
                        $(this).addClass('selected');
                    }
                });
            });
        }
    </script>
</asp:Content>
