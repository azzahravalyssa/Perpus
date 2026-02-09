Imports System.Data
Imports KAN
Imports PERPUS

Partial Class Peminjaman
    Inherits System.Web.UI.Page
    Public Cpage As New ClsPage2
    Private Const COOKIE_NAME As String = "PerpusCookie"
    Private Const MAX_PINJAM As Integer = 5

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If Not ValidateUserLogin() Then
                Response.Redirect("login2.aspx")
                Return
            End If

            InitializePageData()
        End If
    End Sub

    Private Function ValidateUserLogin() As Boolean
        Dim perpusCookie As HttpCookie = Request.Cookies(COOKIE_NAME)
        If perpusCookie Is Nothing OrElse String.IsNullOrEmpty(perpusCookie.Values("akun")) Then
            Return False
        End If

        If Session("akun") Is Nothing Then
            Session("akun") = perpusCookie.Values("akun")
            Session("lvpetugas") = perpusCookie.Values("lvpetugas")
        End If

        Return True
    End Function

    Private Sub InitializePageData()
        lblpetugas.Text = Session("lvpetugas").ToString()
        lbltgl.Text = DateTime.Now.ToString("yyyy-MM-dd")
        lbljam.Text = DateTime.Now.ToString("HH:mm:ss")

        NoOtomatis()
        LoadBookList()
        LoadAnggotaList()
        ClearDetailFields()
    End Sub

    Private Sub LoadBookList()
        Dim bookQuery As String = "SELECT * FROM TbBuku ORDER BY KodeBuku"
        Dim dsBooks As DataSet = AmbilDataset("TbBuku", bookQuery, FConstr)

        lvBooks.DataSource = dsBooks.Tables("TbBuku")
        lvBooks.DataBind()

        DDLBuku.Items.Clear()
        DDLBuku.Items.Add(New ListItem("-- Pilih Buku --", ""))

        For Each bookRow As DataRow In dsBooks.Tables("TbBuku").Rows
            DDLBuku.Items.Add(New ListItem(bookRow("KodeBuku").ToString(), bookRow("KodeBuku").ToString()))
        Next
    End Sub

    Private Sub LoadAnggotaList()
        Dim anggotaQuery As String = "SELECT kodeanggota, namaanggota FROM TabelAnggota ORDER BY kodeanggota"
        Dim dsAnggota As DataSet = AmbilDataset("TbAnggota", anggotaQuery, FConstr)

        ddlAnggota.Items.Clear()
        ddlAnggota.Items.Add(New ListItem("-- Pilih Anggota --", ""))

        For Each anggotaRow As DataRow In dsAnggota.Tables("TbAnggota").Rows
            Dim displayText As String = anggotaRow("kodeanggota").ToString() & " - " & anggotaRow("namaanggota").ToString()
            ddlAnggota.Items.Add(New ListItem(displayText, anggotaRow("kodeanggota").ToString()))
        Next
    End Sub

    Private Sub ddlAnggota_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlAnggota.SelectedIndexChanged
        If String.IsNullOrEmpty(ddlAnggota.SelectedValue) Then
            ClearDetailFields()
            ClearPeminjamanList()
            Return
        End If

        LoadAnggotaDetails()
        TampilkanPeminjamanAnggota(ddlAnggota.SelectedValue)
    End Sub

    Private Sub LoadAnggotaDetails()
        Dim query As String = "SELECT * FROM TabelAnggota WHERE kodeanggota = '" & ddlAnggota.SelectedValue & "'"
        Dim dsAnggota As DataSet = AmbilDataset("TbAnggota", query, FConstr)

        If dsAnggota.Tables("TbAnggota").Rows.Count > 0 Then
            Dim row As DataRow = dsAnggota.Tables("TbAnggota").Rows(0)
            lblnama.Text = row("namaanggota").ToString()
            lblalamat.Text = row("alamatanggota").ToString()
            lblhp.Text = row("NoHp").ToString()
        Else
            ClearDetailFields()
        End If
    End Sub

    Private Sub NoOtomatis()
        Dim tanggalHariIni As String = Format(Now, "yyMMdd")

        Dim query As String = "SELECT TOP(1) NoPinjam FROM TbDetailPinjam WHERE NoPinjam LIKE 'P" & tanggalHariIni & "%' ORDER BY NoPinjam DESC"
        Dim dsPinjam As DataSet = AmbilDataset("TbPinjam", query, FConstr)

        Dim kodePinjam As String
        If dsPinjam.Tables("TbPinjam").Rows.Count > 0 Then
            Dim noLama As String = dsPinjam.Tables("TbPinjam").Rows(0)("NoPinjam").ToString()
            Dim nomorBaru As Integer = CInt(Right(noLama, 3)) + 1
            kodePinjam = "P" & tanggalHariIni & nomorBaru.ToString("D3")
        Else
            kodePinjam = "P" & tanggalHariIni & "001"
        End If

        lblno.Text = kodePinjam
    End Sub

    Private Sub DDLBuku_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLBuku.SelectedIndexChanged
        If String.IsNullOrEmpty(DDLBuku.SelectedValue) Then
            lblJudul.Text = ""
            lbltahun.Text = ""
            Return
        End If

        Dim query As String = "SELECT * FROM TbBuku WHERE kodebuku = '" & DDLBuku.SelectedValue & "'"
        Dim dsBuku As DataSet = AmbilDataset("TbBuku", query, FConstr)

        If dsBuku.Tables("TbBuku").Rows.Count > 0 Then
            Dim row As DataRow = dsBuku.Tables("TbBuku").Rows(0)
            lblJudul.Text = row("JudulBuku").ToString()
            lbltahun.Text = row("TahunBuku").ToString()
        Else
            lblJudul.Text = ""
            lbltahun.Text = ""
        End If
    End Sub

    Protected Sub btnInput_Click(sender As Object, e As EventArgs) Handles btnInput.Click
        If Session("akun") Is Nothing OrElse Session("lvpetugas") Is Nothing Then
            lblOutput.Text = "<div class='alert alert-danger'>Session telah habis. Silakan login kembali.</div>"
            Response.Redirect("login2.aspx")
            Return
        End If

        If Not ValidateInputData() Then
            Return
        End If

        Dim kodeAnggota As String = ddlAnggota.SelectedValue
        Dim kodeBuku As String = DDLBuku.SelectedValue
        Dim jumlahBuku As Integer = Convert.ToInt32(txtJumlahBuku.Text)
        Dim noPinjam As String = lblno.Text
        Dim kodePetugas As String = Session("akun").ToString()

        If Not ValidasiMaxPinjam(kodeAnggota) Then
            Return
        End If

        If Not ValidasiStokBuku(kodeBuku, jumlahBuku) Then
            Return
        End If

        Try
            Dim insertPinjam As String = "INSERT INTO TbPinjam (NoPinjam, TglPinjam, JamPinjam, KodeAnggota, ItemPinjam, TotalPinjam, KodePetugas) " &
                                         "VALUES ('" & noPinjam & "', '" & DateValue(lbltgl.Text) & "', '" & TimeValue(lbljam.Text) & "', '" &
                                         kodeAnggota & "', " & jumlahBuku & ", " & jumlahBuku & ", '" & kodePetugas & "')"
            Mycommand(FConstr, insertPinjam)

            Dim insertDetail As String = "INSERT INTO TbDetailPinjam (NoPinjam, KodeBuku, JumlahBuku) " &
                                        "VALUES ('" & noPinjam & "', '" & kodeBuku & "', " & jumlahBuku & ")"
            Mycommand(FConstr, insertDetail)
            KurangiStok(kodeBuku, jumlahBuku)
            lblOutput.Text = "<div class='alert alert-success'>" &
                             "<strong>Input Berhasil:</strong><br/>" &
                             "No. Pinjam: " & noPinjam & "<br/>" &
                             "Kode Anggota: " & kodeAnggota & "<br/>" &
                             "Judul Buku: " & lblJudul.Text & "<br/>" &
                             "Jumlah Buku: " & jumlahBuku & " Berhasil</div>"

            NoOtomatis()
            LoadBookList()
            TampilkanPeminjamanAnggota(kodeAnggota)

        Catch ex As Exception
            lblOutput.Text = "<div class='alert alert-danger'>Error: " & ex.Message & "</div>"
        End Try
    End Sub

    Private Function ValidateInputData() As Boolean
        If String.IsNullOrEmpty(ddlAnggota.SelectedValue) Then
            lblOutput.Text = "<div class='alert alert-warning'>Pilih Anggota terlebih dahulu!</div>"
            Return False
        End If

        If String.IsNullOrEmpty(DDLBuku.SelectedValue) Then
            lblOutput.Text = "<div class='alert alert-warning'>Pilih Buku terlebih dahulu!</div>"
            Return False
        End If

        Dim jumlahBuku As Integer
        If String.IsNullOrEmpty(txtJumlahBuku.Text) OrElse Not Integer.TryParse(txtJumlahBuku.Text, jumlahBuku) Then
            lblOutput.Text = "<div class='alert alert-warning'>Masukkan jumlah buku yang valid!</div>"
            Return False
        End If

        If jumlahBuku <= 0 Then
            lblOutput.Text = "<div class='alert alert-warning'>Jumlah buku harus lebih dari 0!</div>"
            Return False
        End If

        Return True
    End Function

    Private Sub TampilkanPeminjamanAnggota(kodeAnggota As String)
        If String.IsNullOrEmpty(kodeAnggota) Then
            ClearPeminjamanList()
            Return
        End If

        Dim query As String = "SELECT TbBuku.KodeBuku, TbBuku.JudulBuku, TbBuku.PengarangBuku, " &
                             "TbBuku.PenerbitBuku, TbBuku.TahunBuku, TbDetailPinjam.JumlahBuku " &
                             "FROM TbDetailPinjam " &
                             "JOIN TbPinjam ON TbDetailPinjam.NoPinjam = TbPinjam.NoPinjam " &
                             "JOIN TbBuku ON TbDetailPinjam.KodeBuku = TbBuku.KodeBuku " &
                             "WHERE TbPinjam.KodeAnggota = '" & kodeAnggota & "'"

        Dim dsPeminjaman As DataSet = AmbilDataset("PeminjamanAnggota", query, FConstr)

        lvPeminjaman.DataSource = dsPeminjaman.Tables("PeminjamanAnggota")
        lvPeminjaman.DataBind()

        Dim totalBuku As Integer = 0
        For Each row As DataRow In dsPeminjaman.Tables("PeminjamanAnggota").Rows
            totalBuku += Convert.ToInt32(row("JumlahBuku"))
        Next

        lblTelahPinjam.Text = "Total buku yang telah dipinjam: <strong>" & totalBuku & "</strong>"
    End Sub

    Protected Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        ClearForm()
    End Sub

    Protected Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Session.Clear()
        If Request.Cookies(COOKIE_NAME) IsNot Nothing Then
            Dim cookie As HttpCookie = Request.Cookies(COOKIE_NAME)
            cookie.Expires = DateTime.Now.AddDays(-1)
            Response.Cookies.Add(cookie)
        End If

        Response.Redirect("login2.aspx")
    End Sub

    Private Sub KurangiStok(kodeBuku As String, jumlahBuku As Integer)
        Dim updateStok As String = "UPDATE TbBuku SET StokBuku = StokBuku - " & jumlahBuku & " WHERE KodeBuku = '" & kodeBuku & "'"
        Mycommand(FConstr, updateStok)
    End Sub

    Private Sub ClearForm()
        ClearDetailFields()
        ClearPeminjamanList()

        If ddlAnggota.Items.Count > 0 Then
            ddlAnggota.SelectedIndex = 0
        End If

        If DDLBuku.Items.Count > 0 Then
            DDLBuku.SelectedIndex = 0
        End If

        txtJumlahBuku.Text = ""
        lblOutput.Text = ""
    End Sub

    Private Sub ClearDetailFields()
        lblnama.Text = ""
        lblhp.Text = ""
        lblalamat.Text = ""
        lblJudul.Text = ""
        lbltahun.Text = ""
        lblTelahPinjam.Text = "Total buku yang telah dipinjam: <strong>0</strong>"
    End Sub

    Private Sub ClearPeminjamanList()
        lvPeminjaman.DataSource = Nothing
        lvPeminjaman.DataBind()
    End Sub

    Private Function ValidasiMaxPinjam(kodeAnggota As String) As Boolean
        Dim query As String = "SELECT SUM(TbDetailPinjam.JumlahBuku) AS TotalBuku " &
                          "FROM TbDetailPinjam " &
                          "JOIN TbPinjam ON TbDetailPinjam.NoPinjam = TbPinjam.NoPinjam " &
                          "WHERE TbPinjam.KodeAnggota = '" & kodeAnggota & "'"

        Dim dsTotalPinjaman As DataSet = AmbilDataset("TotalPinjaman", query, FConstr)

        Dim totalPinjaman As Integer = 0
        If dsTotalPinjaman.Tables("TotalPinjaman").Rows.Count > 0 AndAlso Not IsDBNull(dsTotalPinjaman.Tables("TotalPinjaman").Rows(0)("TotalBuku")) Then
            totalPinjaman = Convert.ToInt32(dsTotalPinjaman.Tables("TotalPinjaman").Rows(0)("TotalBuku"))
        End If

        Dim jumlahYangAkanDipinjam As Integer = 0
        If Not Integer.TryParse(txtJumlahBuku.Text, jumlahYangAkanDipinjam) Then
            lblOutput.Text = "<div class='alert alert-danger'>Jumlah buku tidak valid.</div>"
            Return False
        End If

        If (totalPinjaman + jumlahYangAkanDipinjam) > MAX_PINJAM Then
            lblOutput.Text = "<div class='alert alert-danger'>Anggota dengan kode " & kodeAnggota & " sudah meminjam " & totalPinjaman &
                            " buku. Maksimal peminjaman adalah " & MAX_PINJAM & " buku.</div>"
            Return False
        End If

        Return True
    End Function

    Private Function ValidasiStokBuku(kodeBuku As String, jumlahPinjam As Integer) As Boolean
        Dim query As String = "SELECT StokBuku FROM TbBuku WHERE KodeBuku = '" & kodeBuku & "'"
        Dim dsStokBuku As DataSet = AmbilDataset("StokBuku", query, FConstr)

        Dim stokBuku As Integer = 0
        If dsStokBuku.Tables("StokBuku").Rows.Count > 0 Then
            stokBuku = Convert.ToInt32(dsStokBuku.Tables("StokBuku").Rows(0)("StokBuku"))
        End If

        If stokBuku < jumlahPinjam Then
            lblOutput.Text = "<div class='alert alert-danger'>Stok buku tidak mencukupi. Stok tersedia: " & stokBuku & "</div>"
            Return False
        End If

        Return True
    End Function
End Class