<%@ Page Title="Login" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="login2.aspx.vb" Inherits="login2" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .login-container {
            max-width: 450px;
            margin: 2rem auto;
            padding: 2rem;
            border-radius: 10px;
            box-shadow: 0 0.5rem 1rem rgba(0, 0, 0, 0.15);
            background-color: #fff;
        }
        
        .form-header {
            text-align: center;
            margin-bottom: 1.5rem;
        }
        
        .btn-submit {
            width: 100%;
            padding: 0.6rem;
            font-weight: 500;
        }
        
        .error-message {
            margin-top: 0.5rem;
            margin-bottom: 1rem;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="Server">
    <div class="container">
        <div class="row justify-content-center">
            <div class="col-md-10 col-lg-8">
                <div class="login-container">
                    <div class="form-header">
                        <h2>Login Petugas</h2>
                        <p class="text-muted">Masukkan data anda dengan benar</p>
                    </div>
                    
                    <!-- FORM ASP.NET -->
                    <form id="form1" runat="server">
                        <div class="mb-4">
                            <label for="txtKode" class="form-label fw-bold">Kode Petugas</label>
                            <div class="input-group">
                                <span class="input-group-text"><i class="bi bi-person-fill"></i></span>
                                <asp:TextBox ID="txtKode" runat="server" CssClass="form-control" TextMode="SingleLine" placeholder="Masukkan kode petugas"></asp:TextBox>
                            </div>
                            <div id="KodeHelp" class="form-text">Masukkan kode petugas yang sesuai</div>
                        </div>
                        
                        <div class="mb-4">
                            <label for="txtPassword" class="form-label fw-bold">Password</label>
                            <div class="input-group">
                                <span class="input-group-text"><i class="bi bi-lock-fill"></i></span>
                                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Masukkan password"></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="mb-4 form-check">
                            <asp:CheckBox ID="chkRemember" runat="server" CssClass="form-check-input" />
                            <label class="form-check-label" for="chkRemember">Remember Password</label>
                        </div>
                        
                        <div class="error-message">
                            <asp:Label ID="LblMessage" runat="server" ForeColor="Red" CssClass="d-block text-center fw-bold"></asp:Label>
                        </div>
                        
                        <div class="d-grid gap-2">
                            <asp:Button ID="btnSubmit" runat="server" Text="Login" CssClass="btn btn-primary btn-submit" OnClick="btnSubmit_Click" />
                        </div>
                        
                        <div class="text-center mt-3">
                            <asp:Label ID="lblError" runat="server" CssClass="text-muted"></asp:Label>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="modal_script" runat="Server">
   
</asp:Content>