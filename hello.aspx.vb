Imports System.Data
Imports System.Data.SqlClient
Imports System.Net
Imports PERPUS

Partial Class hello
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'On Error GoTo loginPage
        If Not IsPostBack Then
            Try
                Dim getCookie As HttpCookie = Request.Cookies("PerpusCookie")
                If getCookie Is Nothing OrElse String.IsNullOrEmpty(getCookie.Values("akun")) Then
                    Response.Redirect("login2.aspx", True)
                Else
                    Me.lblWelcome.Text = "Welcome to Aplikasi Perpustakaan, " & getCookie.Values("akun")


                    Call ReportLoad()
                End If
            Catch ex As Exception

            End Try
        End If
    End Sub



    '    Dim getcookie As HttpCookie = Context.Request.Cookies("PerpusCookie")
    '    If getcookie Is Nothing Then
    '        Context.Response.Redirect("login2.aspx")
    '    Else
    '        If getcookie.Values("akun") = "" Then
    '            Response.Redirect("login2.aspx")
    '        Else
    '            Me.lblWelcome.Text = "Welcome to Aplikasi Perpustakaan " & getcookie.Values("akun")
    '            Call ReportLoad()
    '        End If
    '    End If

    'End If

    'loginPage:
    '        Response.Redirect("login2.aspx")

    Protected Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        ' Hapus session
        'Session.Remove("akun")
        'Dim mycookie As New HttpCookie("PerpusCookie")
        'mycookie("akun") = ""
        'Response.Cookies.Add(mycookie)
        'Response.Cookies.Remove("PerpusCookie")
        '' Redirect ke halaman login
        'Response.Redirect("login2.aspx")

        '    If Request.Cookies("PerpusCookie") IsNot Nothing Then
        '        Dim mycookie As New HttpCookie("PerpusCookie")
        '        mycookie.Expires = DateTime.Now.AddDays(-1) ' Set expired
        '        Response.Cookies.Add(mycookie)
        '    End If
        '    Response.Redirect("login2.aspx")
        'End Sub

        Try
            If Request.Cookies("PerpusCookie") IsNot Nothing Then
                Dim cookieToExpire As New HttpCookie("PerpusCookie")
                cookieToExpire.Expires = DateTime.Now.AddDays(-1)
                Response.Cookies.Add(cookieToExpire)
            End If
            Response.Redirect("login2.aspx", True)
        Catch ex As Exception
            Response.Redirect("login2.aspx", True)
        End Try
    End Sub
    Private Sub ReportLoad()

        Dim ReportLoad As String
        Dim aaa As String = "test"

        'HEADER
        ReportLoad = "<thead class='bg-primary text-white'>"
        ReportLoad = ReportLoad & "<tr>"
        ReportLoad = ReportLoad & "<th>No.</th>"
        ReportLoad = ReportLoad & "<th class='text-center text-justify'>ACT</th>"
        ReportLoad = ReportLoad & "<th class='text-center text-justify'>FOTO</th>"
        ReportLoad = ReportLoad & "<th class='text-center text-justify'>NIK</th>"
        ReportLoad = ReportLoad & "<th class='text-center text-justify'>NAMA</th>"
        ReportLoad = ReportLoad & "<th class='text-center text-justify'>RFID</th>"
        ReportLoad = ReportLoad & "<th class='text-center text-justify'>STATUS</th>"
        ReportLoad = ReportLoad & "<th class='text-center text-justify'>DIVISI</th>"
        ReportLoad = ReportLoad & "<th class='text-center text-justify'>JABATAN</th>"
        ReportLoad = ReportLoad & "<th class='text-center text-justify'>SHIFT</th>"
        ReportLoad = ReportLoad & "<th class='text-center text-justify'>WAJIB ABSEN</th>"
        ReportLoad = ReportLoad & "<th class='text-center text-justify'>TANGGAL MASUK</th>"
        ReportLoad = ReportLoad & "<th class='text-center text-justify'>TANGGAL KELUAR</th>"
        ReportLoad = ReportLoad & "</tr>"
        ReportLoad = ReportLoad & "</thead>"

        ReportLoad = ReportLoad & "<tbody class='bg-white text-black'>"

        ReportLoad = ReportLoad & "<tr>"
        ReportLoad = ReportLoad & "<td class='text-center text-justify'></td>"
        ReportLoad = ReportLoad & "<td class='text-center text-justify'></td>"
        ReportLoad = ReportLoad & "<td class='text-center text-justify'></td>"
        ReportLoad = ReportLoad & "<td class='text-center text-justify'></td>"
        ReportLoad = ReportLoad & "<td class='text-center text-justify'></td>"
        ReportLoad = ReportLoad & "<td class='text-center text-justify'></td>"
        ReportLoad = ReportLoad & "<td class='text-center text-justify'></td>"
        ReportLoad = ReportLoad & "<td class='text-center text-justify'></td>"
        ReportLoad = ReportLoad & "<td class='text-center text-justify'></td>"
        ReportLoad = ReportLoad & "<td class='text-center text-justify'></td>"
        ReportLoad = ReportLoad & "<td class='text-center text-justify'></td>"
        ReportLoad = ReportLoad & "<td class='text-center text-justify'></td>"
        ReportLoad = ReportLoad & "<td class='text-center text-justify'></td>"
        ReportLoad = ReportLoad & "</tr>"


        ReportLoad = ReportLoad & "</tbody>"

        'Me.Literal1.Text = ReportLoad

    End Sub

End Class
