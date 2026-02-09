Imports System.Data
Imports System.Data.SqlClient
Imports System.Net
Imports CrystalDecisions.Data.AdoDotNetInterop.InternalXmlSchemaDependencyTree
Imports PERPUS
Partial Class login2
    Inherits System.Web.UI.Page
    Public CPage As New KAN.ClsPage2

    Private Sub login2_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Dim getcookie As HttpCookie = Context.Request.Cookies("PerpusCookie")
            If getcookie IsNot Nothing Then
                If getcookie.Values("akun") <> "" Then
                    Response.Redirect("hello.aspx")
                End If
            End If

            lblError.Text = ""
            LblMessage.Text = ""
        End If
    End Sub

    '    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
    'Dim kode As String = txtKode.Text
    '   Session("akun") = kode
    'Dim Datapetugas As New DataSet
    '   Datapetugas = AmbilDataset("TbPetugas", "SELECT * FROM TbPetugas WHERE kodepetugas = '" & Me.txtKode.Text & "' AND  pwdpetugas = '" & Me.txtPassword.Text & "'", FConstr)
    'If Datapetugas.Tables("TbPetugas").Rows.Count > 0 Then
    '       Session("akun") = kode
    '      Response.Redirect("hello.aspx")
    'Else
    'Me.LblMessage.Text = "Email atau password salah."
    'End If
    'End Sub 

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        lblError.Text = ""
        LblMessage.Text = ""
        Dim mycookie As New HttpCookie("PerpusCookie")
        If String.IsNullOrEmpty(txtKode.Text.Trim()) Then
            lblError.Text = "Kode petugas tidak boleh kosong"
            Return
        End If
        If String.IsNullOrEmpty(txtPassword.Text) Then
            lblError.Text = "Password tidak boleh kosong"
            Return
        End If
        Try
            Dim kode As String = txtKode.Text
            Dim Datapetugas As New DataSet
            Datapetugas = AmbilDataset("TbPetugas", "SELECT * FROM TbPetugas WHERE kodepetugas = '" & txtKode.Text & "' AND pwdpetugas = '" & txtPassword.Text & "'", FConstr)
            If Datapetugas.Tables("TbPetugas").Rows.Count > 0 Then
                Dim row As DataRow = Datapetugas.Tables("TbPetugas").Rows(0)
                Session("akun") = row("kodepetugas").ToString()
                Session("pwdpetugas") = row("pwdpetugas").ToString()
                Session("lvpetugas") = row("lvpetugas").ToString()

                mycookie("akun") = row("kodepetugas").ToString()
                mycookie("pwdpetugas") = row("pwdpetugas").ToString()
                mycookie("lvpetugas") = row("lvpetugas").ToString()
                mycookie.Expires = DateTime.Now.AddHours(12)
                Response.Cookies.Add(mycookie)
                Response.Redirect("hello.aspx")
            Else
                mycookie("akun") = ""
                mycookie.Expires = DateTime.Now.AddHours(12)
                Response.Cookies.Add(mycookie)
                LblMessage.Text = "Kode atau password salah."
                lblError.Text = "Pastikan Anda memasukkan data dengan benar"
            End If
        Catch ex As Exception
            lblError.Text = "Terjadi kesalahan: " & ex.Message
        End Try
    End Sub

    Private Sub ClearInputs()
        txtPassword.Text = ""
    End Sub
End Class