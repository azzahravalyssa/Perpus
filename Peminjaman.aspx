<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Peminjaman.aspx.vb" Inherits="Peminjaman" MaintainScrollPositionOnPostback="true" %>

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
                            <i class="bi bi-person-badge me-2"></i>Formulir Peminjaman Buku</h5>
                    </div>

                    <div class="card-body">
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="alert alert-danger"
                            HeaderText="Terdapat kesalahan pada formulir:" DisplayMode="BulletList" ShowSummary="true" />

                        <div class="row g-2">
                            <div class="col-md-2">
                                <span>No. Pinjam</span>
                                <div class="input-group input-group-joined">
                                    <asp:Label ID="lblno" runat="server" CssClass="form-control"></asp:Label>
                                </div>
                            </div>

                            <div class="form-group col-lg-2">
                                <span>Pilih Kode Anggota</span>
                                <div class="input-group input-group-joined">
                                    <asp:DropDownList ID="ddlAnggota" AutoPostBack="true" runat="server" CssClass="form-control">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="form-group col-lg-2">
                                <span>Nama Anggota</span>
                                <div class="input-group input-group-joined">
                                    <asp:Label ID="lblnama" runat="server" CssClass="form-control"></asp:Label>
                                </div>
                            </div>

                            <div class="form-group col-lg-2">
                                <span>No.Telepon</span>
                                <div class="input-group input-group-joined">
                                    <asp:Label ID="lblhp" runat="server" CssClass="form-control"></asp:Label>
                                </div>
                            </div>

                            <div class="form-group col-lg-2">
                                <span>Alamat</span>
                                <div class="input-group input-group-joined">
                                    <asp:Label ID="lblalamat" runat="server" CssClass="form-control"></asp:Label>
                                </div>
                            </div>

                            <div class="form-group col-lg-2">
                                <span>Tanggal</span>
                                <div class="input-group input-group-joined">
                                    <asp:Label ID="lbltgl" runat="server" CssClass="form-control"></asp:Label>
                                </div>
                            </div>

                            <div class="form-group col-lg-2">
                                <span>Jam</span>
                                <div class="input-group input-group-joined">
                                    <asp:Label ID="lbljam" runat="server" CssClass="form-control"></asp:Label>
                                </div>
                            </div>

                            <div class="form-group col-lg-2">
                                <span>Petugas</span>
                                <div class="input-group input-group-joined">
                                    <asp:Label ID="lblpetugas" runat="server" CssClass="form-control"></asp:Label>
                                </div>
                            </div>

                            <div class="form-group col-lg-2">
                                <span>Pilih Kode Buku</span>
                                <div class="input-group input-group-joined">
                                    <asp:DropDownList ID="DDLBuku" AutoPostBack="true" runat="server" CssClass="form-control">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="form-group col-lg-2">
                                <span>Judul Buku</span>
                                <div class="input-group input-group-joined">
                                    <asp:Label ID="lblJudul" runat="server" CssClass="form-control"></asp:Label>
                                </div>
                            </div>

                            <div class="form-group col-lg-2">
                                <span>Tahun Buku</span>
                                <div class="input-group input-group-joined">
                                    <asp:Label ID="lbltahun" runat="server" CssClass="form-control"></asp:Label>
                                </div>
                            </div>

                            <div class="form-group col-lg-2">
                                <span>Jumlah Buku</span>
                                <div class="input-group input-group-joined">
                                    <asp:TextBox ID="txtJumlahBuku" runat="server" CssClass="form-control" TextMode="Number" min="1"></asp:TextBox>
                                </div>
                            </div>

                            <div class="form-group col-lg-12">
                                <asp:Button ID="btnInput" runat="server" Text="Simpan" CssClass="btn btn-primary me-2" />
                                <asp:Button ID="btnBatal" runat="server" Text="Batal" CssClass="btn btn-warning me-2" />
                                <asp:Button ID="btnTutup" runat="server" Text="Tutup" CssClass="btn btn-danger" />
                            </div>

                            <div class="form-group col-lg-12">
                                <asp:Label ID="lblOutput" runat="server" CssClass="alert alert-info d-block mt-3" EnableViewState="false"></asp:Label>
                            </div>

                            <asp:Label ID="lblStatus" runat="server" ForeColor="Red" />

                            <!-- DAFTAR BUKU -->
                            <div class="col-lg-12 mt-4">
                                <div class="card mb-1">
                                    <div class="card-header bg-primary text-white">
                                        <h5 class="card-title m-0">Daftar Buku</h5>
                                    </div>
                                    <div class="card-body">
                                        <asp:ListView ID="lvBooks" runat="server">
                                            <LayoutTemplate>
                                                <table class="table table-sm table-responsive table-striped table-active table-bordered">
                                                    <thead class="bg-primary text-white">
                                                        <tr>
                                                            <th>No.</th>
                                                            <th class="text-center">KODE BUKU</th>
                                                            <th class="text-center">JUDUL BUKU</th>
                                                            <th class="text-center">PENGARANG</th>
                                                            <th class="text-center">PENERBIT</th>
                                                            <th class="text-center">TAHUN</th>
                                                            <th class="text-center">STOK</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        <asp:PlaceHolder runat="server" ID="itemPlaceholder"></asp:PlaceHolder>
                                                    </tbody>
                                                </table>
                                            </LayoutTemplate>
                                            <ItemTemplate>
                                                <tr>
                                                    <td class="text-center"><%# Container.DataItemIndex + 1 %></td>
                                                    <td class="text-center"><%# Eval("KodeBuku") %></td>
                                                    <td class="text-center"><%# Eval("JudulBuku") %></td>
                                                    <td class="text-center"><%# Eval("PengarangBuku") %></td>
                                                    <td class="text-center"><%# Eval("PenerbitBuku") %></td>
                                                    <td class="text-center"><%# Eval("TahunBuku") %></td>
                                                    <td class="text-center"><%# Eval("StokBuku") %></td>
                                                </tr>
                                            </ItemTemplate>
                                            <EmptyDataTemplate>
                                                <tr>
                                                    <td colspan="7" class="text-center">Tidak ada data buku tersedia.</td>
                                                </tr>
                                            </EmptyDataTemplate>
                                        </asp:ListView>
                                    </div>
                                </div>
                            </div>

                            <!-- DAFTAR PEMINJAMAN ANGGOTA -->
                            <div class="col-lg-12 mt-4">
                                <div class="card mb-1">
                                    <div class="card-header bg-info text-white">
                                        <h5 class="card-title m-0">Peminjaman Anggota</h5>
                                    </div>
                                    <div class="card-body">
                                        <asp:ListView ID="lvPeminjaman" runat="server">
                                            <LayoutTemplate>
                                                <table class="table table-sm table-responsive table-striped table-active table-bordered">
                                                    <thead class="bg-info text-white">
                                                        <tr>
                                                            <th>No.</th>
                                                            <th class="text-center">KODE BUKU</th>
                                                            <th class="text-center">JUDUL BUKU</th>
                                                            <th class="text-center">PENGARANG</th>
                                                            <th class="text-center">PENERBIT</th>
                                                            <th class="text-center">TAHUN</th>
                                                            <th class="text-center">JUMLAH</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        <asp:PlaceHolder runat="server" ID="itemPlaceholder"></asp:PlaceHolder>
                                                    </tbody>
                                                </table>
                                            </LayoutTemplate>
                                            <ItemTemplate>
                                                <tr>
                                                    <td class="text-center"><%# Container.DataItemIndex + 1 %></td>
                                                    <td class="text-center"><%# Eval("KodeBuku") %></td>
                                                    <td class="text-center"><%# Eval("JudulBuku") %></td>
                                                    <td class="text-center"><%# Eval("PengarangBuku") %></td>
                                                    <td class="text-center"><%# Eval("PenerbitBuku") %></td>
                                                    <td class="text-center"><%# Eval("TahunBuku") %></td>
                                                    <td class="text-center"><%# Eval("JumlahBuku") %></td>
                                                </tr>
                                            </ItemTemplate>
                                            <EmptyDataTemplate>
                                                <tr>
                                                    <td colspan="7" class="text-center">Tidak ada data peminjaman untuk anggota ini.</td>
                                                </tr>
                                            </EmptyDataTemplate>
                                        </asp:ListView>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-12 mt-3">
                                <div class="card">
                                    <div class="card-body">
                                        <h6 class="card-title">Ringkasan Peminjaman</h6>
                                        <div class="alert alert-info">
                                            <asp:Label ID="lblTelahPinjam" runat="server" Text="Total buku yang telah dipinjam: <strong>0</strong>"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
    </form>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="modal_script" runat="Server">
</asp:Content>
