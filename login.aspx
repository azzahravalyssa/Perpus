<%@ Page Language="VB" AutoEventWireup="false" CodeFile="login.aspx.vb" Inherits="login" MaintainScrollPositionOnPostback="true" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
    <meta name="description" content />
    <meta name="author" content />
    <title>KIMSBY HR HSE</title>
    <link href="css/styles.css" rel="stylesheet" />
    <link rel="icon" type="image/x-icon" href="img/logokim.ico" />
    <link rel="stylesheet" href="vendors/fontawesome-free/css/all.min.css" />

    <script src="vendors/feather-icons/feather.min.js"></script>

    <link rel="manifest" href="/manifest.json">
    <meta name="theme-color" content="#0078D7">
</head>
<body style="background-image: url('img/bgp.jpg'); opacity: 0.95; background-repeat: no-repeat; background-size: cover;">
    <%-- Loading Page --%>
    <style type="text/css">
        #overlay {
            position: fixed;
            width: 100%;
            height: 100%;
            background-color: rgba(255, 255, 255, 0.8); /* Ubah nilai alpha untuk transparansi overlay */
            top: 0;
            left: 0;
            z-index: 9999; /* Pastikan z-index lebih tinggi daripada konten lain */
            display: none; /* Mulai dengan menutup overlay */
        }

        #loadingDiv {
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
        }
    </style>
    <div id="overlay">
        <div id="loadingDiv">
            <img src="loading.gif" alt="Loading..." />
        </div>
    </div>
    <script type="text/javascript">
        var showLoading = true;

        function displayLoading() {
            if (showLoading) {
                document.getElementById('overlay').style.display = 'block';
            }
        }

        function hideLoading() {
            document.getElementById('overlay').style.display = 'none';
        }

        window.addEventListener("beforeunload", function () {
            displayLoading();
        });

        function disableLoading() {
            showLoading = false;
            hideLoading();
        }
    </script>
    <%-- End Loading Page --%>

    <form id="form1" runat="server">
        <div id="layoutAuthentication">
            <div id="layoutAuthentication_content">
                <div class="container" style="padding-top: 4em;">
                    <div class="row justify-content-center">
                        <div class="col-lg-4">
                            <!-- Basic login form-->
                            <div class="card shadow-lg border-0 rounded-l mt-5">
                                <div class="card-header justify-content-center bg-white">
                                    <h4 class="font-weight-bold my-2 text-center text-dark">
                                        <img class="text-center" src="img/logokim.png" height="50px" width="60px" />
                                    </h4>
                                    <h4 class="font-weight-bolder my-3 text-center">KIMSBY <span class="text-primary">HR</span> <span class="text-pink">HSE</span></h4>
                                </div>
                                <div>
                                    <p class="font-weight-400 text-gray-500 my-1 text-center font-italic text-sm">
                                        Please eter
                                    </p>
                                </div>
                                <div class="card-body">
                                    <!-- Login form-->
                                    <!-- Form Group (email address)-->
                                    <div class="form-group">
                                        <div class="input-group input-group-joined mb-3">
                                            <asp:LinkButton ID="BtnUserId" Enabled="False" class="btn btn-datatable border-right text-primary"><i class="fas fa-user"></i></asp:LinkButton>
                                            <asp:TextBox class="form-control" ID="txtUserId" runat="server" placeholder="Enter NIK - cth: 02202301001"></asp:TextBox>
                                        </div>
                                    </div>
                                    <!-- Form Group (password)-->
                                    <div class="form-group">
                                        <div class="input-group input-group-joined mb-3">
                                            <asp:LinkButton ID="BtnPassword" Enabled="False" class="btn btn-datatable border-right text-primary"><i class="fas fa-lock"></i></asp:LinkButton>
                                            <asp:TextBox class="form-control" ID="txtPassword" runat="server" TextMode="Password"
                                                placeholder="Enter Password"></asp:TextBox>
                                        </div>
                                    </div>
                                    <!-- Form Group (remember password checkbox)-->
                                    <!-- Form Group (login box)-->
                                    <div class="form-group d-flex align-items-center justify-content-between mt-4 mb-0">
                                        <asp:LinkButton class="btn btn-primary" runat="server" ID="btnSignin">&nbsp;&nbsp;<i data-feather="log-in"></i>&nbsp;Login&nbsp;&nbsp;</asp:LinkButton>
                                    </div>
                                </div>
                                <div class="card-footer text-center bg-gradient-primary-to-secondary">
                                    <asp:Label class="text-white text-sm" ID="LblDatabase" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div id="layoutAuthentication_footer">
                <footer class="footer mt-auto footer-dark">
                    <div class="container-fluid">
                        <div class="row">
                            <div class="col-md-6 small">Copyright &#xA9; IT-KIM 2023</div>
                            <div class="col-md-6 text-md-right small">
                                <%-- <a href="#!">Privacy Policy</a>
                                &#xB7;
                                <a href="#!">Terms &amp; Conditions</a>--%>
                            </div>
                        </div>
                    </div>
                </footer>
            </div>
        </div>

        <script src="vendors/jquery/jquery.min.js"></script>

        <script src="vendors/bootstrap/js/bootstrap.bundle.min.js"></script>

        <script src="js/scripts.js"></script>

    </form>

    <script>
        if ('serviceWorker' in navigator) {
            navigator.serviceWorker.register('/service-worker.js')
                .then(reg => console.log('Service Worker registered:', reg))
                .catch(err => console.error('Service Worker registration failed:', err));
        }
    </script>

</body>
</html>
