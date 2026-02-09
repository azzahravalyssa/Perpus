<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="hello.aspx.vb" Inherits="hello" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="Server">
    <!-- FORM ASP.NET -->
    <form id="form1" runat="server">
        <div class="container py-4">
            <div class="row mb-4">
                <div class="col-12">
                    <div class="card shadow-sm">
                        <div class="card-body d-flex justify-content-between align-items-center px-3 py-2">
                            <asp:Label ID="lblWelcome" runat="server" CssClass="mb-0 fw-bold" />
                            <asp:Button ID="btnLogout" runat="server" Text="Logout" OnClick="btnLogout_Click"
                                CssClass="btn btn-danger btn-sm" />
                        </div>
                    </div>
                </div>
            </div>

            <!-- Main -->
            <div class="row">
                <div class="col-12">
                    <div class="card shadow">
                        <div class="card-header bg-light">
                            <h2 class="card-title h4 mb-0">Halaman Beranda</h2>
                        </div>
                        <div class="card-body">
                            <asp:Label ID="lblGreeting" runat="server" CssClass="text-success fs-5"></asp:Label>

                            <div class="row mt-4">
                                <div class="col-md-6 col-lg-4 mb-3">
                                    <div class="card h-100">
                                        <div class="card-body">
                                            <h5 class="card-title">Informasi</h5>
                                            <p class="card-text">abcdefg</p>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-md-6 col-lg-4 mb-3">
                                    <div class="card h-100">
                                        <div class="card-body">
                                            <h5 class="card-title">Pengumuman</h5>
                                            <p class="card-text">fssfefvs</p>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-md-6 col-lg-4 mb-3">
                                    <div class="card h-100">
                                        <div class="card-body">
                                            <h5 class="card-title">Status</h5>
                                            <p class="card-text">vsxgsg</p>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="modal_script" runat="Server">
</asp:Content>
