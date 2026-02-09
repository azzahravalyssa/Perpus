<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Pengembalian.aspx.vb" Inherits="Pengembalian" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="Server">


    <form id="form1" runat="server" class="container mt-5">
        <div class="row">
            <div class="col-lg-12">
                <div class="card shadow-sm mb-4">
                    <div class="card-header bg-primary text-white">
                        <h5 class="mb-0">
                            <i class="bi bi-person-badge me-2"></i>Formulir Pengembalian Buku</h5>
                    </div>

                    <div class="card-body">
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="alert alert-danger"
                            HeaderText="Terdapat kesalahan pada formulir:" DisplayMode="BulletList" ShowSummary="true" />

                        <div class="row g-2">
                            <div class="form-group col-lg-2">
                                <span>No. Kembali</span>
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
                                <span>Tanggal Pinjam</span>
                                <div class="input-group input-group-joined">
                                    <asp:Label ID="lbltglpinjam" runat="server" CssClass="form-control"></asp:Label>
                                </div>
                            </div>

                            <div class="form-group col-lg-2">
                                <span>Jumlah Buku</span>
                                <div class="input-group input-group-joined">
                                    <asp:TextBox ID="txtJumlahBuku" runat="server" CssClass="form-control" TextMode="SingleLine"></asp:TextBox>
                                </div>
                            </div>

                            <div class="form-group col-lg-4">
                                <span>Total Denda</span>
                                <div class="input-group input-group-joined">
                                    <asp:Label ID="lbldenda" runat="server" CssClass="form-control"></asp:Label>
                                </div>
                            </div>

                            <div class="form-group col-lg-4">
                                <span>Jumlah Dibayar</span>
                                <div class="input-group input-group-joined">
                                    <asp:TextBox ID="txtDibayar" runat="server" CssClass="form-control" TextMode="SingleLine"></asp:TextBox>
                                </div>
                            </div>

                            <div class="form-group col-lg-4">
                                <span>Jumlah Kembali</span>
                                <div class="input-group input-group-joined">
                                    <asp:TextBox ID="txtKembali" runat="server" CssClass="form-control" TextMode="SingleLine" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>

                            <div class="form-group col-lg-12">
                                <asp:Button ID="btnHitungDenda" runat="server" Text="Hitung Denda" CssClass="btn btn-info me-2" />
                                <asp:Button ID="btnInput" runat="server" Text="Simpan" CssClass="btn btn-primary me-2" />
                                <asp:Button ID="btnBatal" runat="server" Text="Batal" CssClass="btn btn-warning me-2" />
                                <asp:Button ID="btnTutup" runat="server" Text="Tutup" CssClass="btn btn-danger" />
                            </div>


                            <div class="form-group col-lg-12">
                                <asp:Label ID="lblOutput" runat="server" CssClass="alert alert-info d-block mt-3" EnableViewState="false"></asp:Label>
                            </div>

                            <asp:Label ID="lblStatus" runat="server" ForeColor="Red" />


                            <%--  TABEL PEMINJAMAN --%>
                            <div class="col-lg-12">
                                <div class="card mb-1">
                                    <div class="card-header bg-primary text-white">
                                        <h5 class="card-title mb-0">Daftar Buku Yang Dipinjam</h5>
                                    </div>
                                    <div class="card-body">
                                        <table id="report" class="table table-sm table-responsive table-striped table-active table-bordered">
                                            <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                                        </table>

                                    </div>
                                </div>
                            </div>
                            <%-- TABEL PEMINJAMAN --%>

                            <%--  TABEL RIWAYAT PENGEMBALIAN --%>
                            <div class="col-lg-12 mt-4">
                                <div class="card mb-1">
                                    <div class="card-header bg-success text-white">
                                        <h5 class="card-title mb-0">Riwayat Pengembalian</h5>
                                    </div>
                                    <div class="card-body">
                                        <table id="reportPengembalian" class="table table-sm table-responsive table-striped table-active table-bordered">
                                            <asp:Literal ID="LiteralPengembalian" runat="server"></asp:Literal>
                                        </table>

                                    </div>
                                </div>
                            </div>
                        </div>
                        <%-- TABEL RIWAYAT PENGEMBALIAN --%>


                        <div class="col-lg-12 mt-3">
                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <table class="table table-borderless">
                                        <tr>
                                            <td class="summary-value">
                                                <asp:Label ID="lblInfoPinjaman" runat="server" Text="Total buku yang dipinjam: 0"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </div>

                                <div class="col-md-6 mb-3">
                                    <table class="table table-borderless">
                                        <tr>
                                            <td class="summary-value">
                                                <asp:Label ID="lblTelahKembali" runat="server" Text="Total buku yang telah dikembalikan: 0"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                        </div>
    </form>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="modal_script" runat="Server">
</asp:Content>
