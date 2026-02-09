Imports System.Data
Imports System.Windows.Media.Animation
Imports CrystalDecisions.ReportSource
Imports KAN
Imports PERPUS

Partial Class Pengembalian
    Inherits System.Web.UI.Page
    Public Cpage As New ClsPage2

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim getcookie As HttpCookie = Context.Request.Cookies("PerpusCookie")
            If getcookie Is Nothing OrElse getcookie.Values("akun") = "" Then
                Response.Redirect("login2.aspx")
            Else
                Me.lblpetugas.Text = getcookie.Values("lvpetugas").ToString()
                Me.lbltgl.Text = DateTime.Now.ToString("yyyy-MM-dd")
                Me.lbljam.Text = DateTime.Now.ToString("HH:mm:ss")
                Call NoOtomatis()
                Call DataAnggota()
            End If
        End If
    End Sub

    Private Sub NoOtomatis()
        Dim urutankode As String
        Dim hitung As Integer = 1
        Dim tanggalHariIni As String = Format(Now, "yyMMdd")

        Dim DataKembali As New DataSet
        DataKembali = AmbilDataset("TbKembali", "SELECT TOP(1) NoKembali FROM TbKembali WHERE NoKembali LIKE 'K" & tanggalHariIni & "%' ORDER BY NoKembali DESC", FConstr)
        Dim kodeKembali As String
        If DataKembali.Tables("TbKembali").Rows.Count > 0 Then
            Dim noLama As String = DataKembali.Tables("TbKembali").Rows(0)("NoKembali").ToString()
            Dim nomorBaru As Integer = CInt(Right(noLama, 3)) + 1
            kodeKembali = Left(noLama, noLama.Length - 3) & nomorBaru.ToString("D3")
        Else
            kodeKembali = "K" + tanggalHariIni & "001"
        End If

        Me.lblno.Text = kodeKembali
    End Sub

    Private Sub DataAnggota()
        Dim DataAnggota As New DataSet
        DataAnggota = AmbilDataset("TbAnggota", "SELECT KodeAnggota FROM TabelAnggota", FConstr)
        Me.ddlAnggota.Items.Clear()
        For Each LoopPinjam As DataRow In DataAnggota.Tables("TbAnggota").Rows
            Me.ddlAnggota.Items.Add(LoopPinjam("KodeAnggota"))
        Next
    End Sub

    Private Sub DetailAnggota()
        Dim DataAnggota As New DataSet
        DataAnggota = AmbilDataset("TbAnggota", "SELECT * FROM TabelAnggota WHERE KodeAnggota = '" & Me.ddlAnggota.Text & "'", FConstr)

        For Each LoopPinjam As DataRow In DataAnggota.Tables("TbAnggota").Rows
            Me.lblnama.Text = LoopPinjam("NamaAnggota")
            Me.lblalamat.Text = LoopPinjam("AlamatAnggota")
            Me.lblhp.Text = LoopPinjam("NoHp")
        Next

        LoadBukuPinjaman(Me.ddlAnggota.Text)
        LoadRiwayatPengembalian(Me.ddlAnggota.Text)
    End Sub

    Private Sub ddlAnggota_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlAnggota.SelectedIndexChanged
        Call DetailAnggota()
    End Sub

    Private Sub LoadBukuPinjaman(kodeAnggota As String)
        Me.DDLBuku.Items.Clear()
        Me.DDLBuku.Items.Add(New ListItem("-- Pilih Buku --", ""))
        Dim query As String = "SELECT TbDetailPinjam.NoPinjam, TbDetailPinjam.KodeBuku, TbBuku.JudulBuku " &
                            "FROM TbDetailPinjam " &
                            "JOIN TbPinjam ON TbDetailPinjam.NoPinjam = TbPinjam.NoPinjam " &
                            "JOIN TbBuku ON TbDetailPinjam.KodeBuku = TbBuku.KodeBuku " &
                            "WHERE TbPinjam.KodeAnggota = '" & kodeAnggota & "' " &
                            "AND NOT EXISTS ( " &
                            "  SELECT 1 FROM TbKembali " &
                            "  JOIN TbKembaliDetail ON TbKembali.NoKembali = TbKembaliDetail.NoKembali " &
                            "  WHERE TbKembali.KodeAnggota = TbPinjam.KodeAnggota " &
                            "  AND TbKembaliDetail.KodeBuku = TbDetailPinjam.KodeBuku " &
                            "  AND TbKembaliDetail.JumlahBuku = TbDetailPinjam.JumlahBuku " & ")"

        Dim ds As DataSet = AmbilDataset("BukuPinjaman", query, FConstr)

        For Each row As DataRow In ds.Tables("BukuPinjaman").Rows
            Dim displayText As String = row("KodeBuku").ToString() & " - " & row("JudulBuku").ToString() & " (" & row("NoPinjam").ToString() & ")"
            Dim valueText As String = row("KodeBuku").ToString() & "|" & row("NoPinjam").ToString()

            Me.DDLBuku.Items.Add(New ListItem(displayText, valueText))
        Next
        TampilkanDaftarPinjaman(kodeAnggota)
    End Sub

    Private Sub TampilkanDaftarPinjaman(kodeAnggota As String)
        Dim report As String = ""
        Dim totalJumlah As Integer = 0
        Dim no As Integer = 0

        report &= "<thead Class='bg-primary text-white'>"
        report &= "<tr>"
        report &= "<th>No.</th>"
        report &= "<th class='text-center'>NO PINJAM</th>"
        report &= "<th class='text-center'>TGL PINJAM</th>"
        report &= "<th class='text-center'>KODE BUKU</th>"
        report &= "<th class='text-center'>JUDUL BUKU</th>"
        report &= "<th class='text-center'>JUMLAH</th>"
        report &= "<th class='text-center'>LAMA PINJAM</th>"
        report &= "<th class='text-center'>ESTIMASI DENDA</th>"
        report &= "</tr>"
        report &= "</thead><tbody>"

        Dim query As String = "SELECT TbPinjam.NoPinjam, TbPinjam.TglPinjam, TbDetailPinjam.KodeBuku, TbBuku.JudulBuku, TbDetailPinjam.JumlahBuku " &
                            "FROM TbDetailPinjam " &
                            "JOIN TbPinjam ON TbDetailPinjam.NoPinjam = TbPinjam.NoPinjam " &
                            "JOIN TbBuku ON TbDetailPinjam.KodeBuku = TbBuku.KodeBuku " &
                            "WHERE TbPinjam.KodeAnggota = '" & kodeAnggota & "' " &
                            "AND NOT EXISTS ( " &
                            "  SELECT 1 FROM TbKembali " &
                            "  JOIN TbKembaliDetail ON TbKembali.NoKembali = TbKembaliDetail.NoKembali " &
                            "  WHERE TbKembali.KodeAnggota = TbPinjam.KodeAnggota " &
                            "  AND TbKembaliDetail.KodeBuku = TbDetailPinjam.KodeBuku " &
                            "  AND TbKembaliDetail.JumlahBuku = TbDetailPinjam.JumlahBuku " & ")"

        Dim ds As DataSet = AmbilDataset("PeminjamanAnggota", query, FConstr)

        If ds.Tables("PeminjamanAnggota").Rows.Count > 0 Then
            For Each row As DataRow In ds.Tables("PeminjamanAnggota").Rows
                no += 1

                Dim tglPinjam As DateTime = Convert.ToDateTime(row("TglPinjam"))
                Dim tglSekarang As DateTime = DateTime.Now
                Dim lamaPinjam As Integer = DateDiff(DateInterval.Day, tglPinjam, tglSekarang)
                Dim estimasiDenda As Decimal = 0

                If lamaPinjam > 5 Then
                    estimasiDenda = (lamaPinjam - 5) * 10000 * Convert.ToInt32(row("JumlahBuku"))
                End If

                report &= "<tr>"
                report &= "<td class='text-center'>" & no & "</td>"
                report &= "<td class='text-center'>" & row("NoPinjam") & "</td>"
                report &= "<td class='text-center'>" & Convert.ToDateTime(row("TglPinjam")).ToString("yyyy-MM-dd") & "</td>"
                report &= "<td class='text-center'>" & row("KodeBuku") & "</td>"
                report &= "<td class='text-center'>" & row("JudulBuku") & "</td>"
                report &= "<td class='text-center'>" & row("JumlahBuku") & "</td>"
                report &= "<td class='text-center'>" & lamaPinjam & " hari</td>"
                report &= "<td class='text-center'>" & String.Format("Rp {0:N0}", estimasiDenda) & "</td>"
                report &= "</tr>"

                totalJumlah += Convert.ToInt32(row("JumlahBuku"))
            Next
        Else
            report &= "<tr><td class='text-center'>Tidak ada data peminjaman yang aktif.</td></tr>"
        End If

        report &= "</tbody>"

        Literal1.Text = report
        lblInfoPinjaman.Text = "Total buku yang masih dipinjam: <strong>" & totalJumlah & "</strong>"
    End Sub

    Private Sub LoadRiwayatPengembalian(kodeAnggota As String)
        Dim report As String = ""
        Dim totalJumlah As Integer = 0
        Dim totalDenda As Decimal = 0
        Dim no As Integer = 0

        report &= "<thead class='bg-success text-white'>"
        report &= "<tr>"
        report &= "<th>No.</th>"
        report &= "<th class='text-center'>NO KEMBALI</th>"
        report &= "<th class='text-center'>TGL KEMBALI</th>"
        report &= "<th class='text-center'>KODE BUKU</th>"
        report &= "<th class='text-center'>JUDUL BUKU</th>"
        report &= "<th class='text-center'>JUMLAH</th>"
        report &= "<th class='text-center'>DENDA</th>"
        report &= "</tr>"
        report &= "</thead><tbody>"

        Dim query As String =
            "SELECT TbKembali.NoKembali, TbKembali.TglKembali, TbKembaliDetail.KodeBuku, TbBuku.JudulBuku, " &
            "TbKembaliDetail.JumlahBuku, TbKembali.Denda " &
            "FROM TbKembaliDetail " &
            "JOIN TbKembali ON TbKembaliDetail.NoKembali = TbKembali.NoKembali " &
            "JOIN TbBuku ON TbKembaliDetail.KodeBuku = TbBuku.KodeBuku " &
            "WHERE TbKembali.KodeAnggota = '" & kodeAnggota & "' " &
            "ORDER BY TbKembali.TglKembali DESC"

        Dim ds As DataSet = AmbilDataset("PengembalianAnggota", query, FConstr)

        If ds.Tables("PengembalianAnggota").Rows.Count > 0 Then
            For Each row As DataRow In ds.Tables("PengembalianAnggota").Rows
                no += 1

                report &= "<tr>"
                report &= "<td class='text-center'>" & no & "</td>"
                report &= "<td class='text-center'>" & row("NoKembali") & "</td>"
                report &= "<td class='text-center'>" & Convert.ToDateTime(row("TglKembali")).ToString("yyyy-MM-dd") & "</td>"
                report &= "<td class='text-center'>" & row("KodeBuku") & "</td>"
                report &= "<td class='text-center'>" & row("JudulBuku") & "</td>"
                report &= "<td class='text-center'>" & row("JumlahBuku") & "</td>"
                report &= "<td class='text-center'>" & String.Format("Rp {0:N0}", row("Denda")) & "</td>"
                report &= "</tr>"

                totalJumlah += Convert.ToInt32(row("JumlahBuku"))
                totalDenda += Convert.ToDecimal(row("Denda"))
            Next
        Else
            report &= "<tr><td class='text-center'>Tidak ada riwayat pengembalian.</td></tr>"
        End If

        report &= "</tbody>"

        LiteralPengembalian.Text = report
        lblTelahKembali.Text = "Total buku yang telah dikembalikan: <strong>" & totalJumlah & "</strong> dengan total denda <strong>" & String.Format("Rp {0:N0}", totalDenda) & "</strong>"
    End Sub

    Private Sub DDLBuku_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLBuku.SelectedIndexChanged
        DetailBuku()
    End Sub

    Private Sub DetailBuku()
        If String.IsNullOrEmpty(DDLBuku.SelectedValue) Then
            lblJudul.Text = ""
            lbltglpinjam.Text = ""
            txtJumlahBuku.Text = ""
            lbldenda.Text = ""
            Return
        End If

        Dim values() As String = DDLBuku.SelectedValue.Split("|"c)
        If values.Length < 2 Then Return

        Dim kodeBuku As String = values(0)
        Dim noPinjam As String = values(1)

        Dim query As String = "SELECT TbBuku.JudulBuku, TbPinjam.TglPinjam, TbDetailPinjam.JumlahBuku " &
                            "FROM TbDetailPinjam " &
                            "JOIN TbBuku ON TbDetailPinjam.KodeBuku = TbBuku.KodeBuku " &
                            "JOIN TbPinjam ON TbDetailPinjam.NoPinjam = TbPinjam.NoPinjam " &
                            "WHERE TbDetailPinjam.NoPinjam = '" & noPinjam & "' " &
                            "AND TbDetailPinjam.KodeBuku = '" & kodeBuku & "'"

        Dim ds As DataSet = AmbilDataset("DetailBukuPinjam", query, FConstr)

        If ds.Tables("DetailBukuPinjam").Rows.Count > 0 Then
            Dim row As DataRow = ds.Tables("DetailBukuPinjam").Rows(0)
            lblJudul.Text = row("JudulBuku").ToString()
            lbltglpinjam.Text = Convert.ToDateTime(row("TglPinjam")).ToString("yyyy-MM-dd")
            txtJumlahBuku.Text = row("JumlahBuku").ToString()

            HitungDenda()
        End If
    End Sub

    Private Sub HitungDenda()
        If String.IsNullOrEmpty(lbltglpinjam.Text) Or String.IsNullOrEmpty(txtJumlahBuku.Text) Then
            lbldenda.Text = "0"
            Return
        End If

        Dim tglPinjam As DateTime = Convert.ToDateTime(lbltglpinjam.Text)
        Dim tglSekarang As DateTime = DateTime.Now
        Dim lamaPinjam As Integer = DateDiff(DateInterval.Day, tglPinjam, tglSekarang)
        Dim jumlahBuku As Integer = 0

        If Integer.TryParse(txtJumlahBuku.Text, jumlahBuku) = False Then
            lblOutput.Text = "<div class='alert alert-danger'>Jumlah buku tidak valid.</div>"
            Return
        End If

        Dim denda As Decimal = 0

        If lamaPinjam > 5 Then
            denda = (lamaPinjam - 5) * 10000 * jumlahBuku
        End If

        lbldenda.Text = String.Format("Rp {0:N0}", denda)
    End Sub

    Protected Sub btnHitungDenda_Click(sender As Object, e As EventArgs) Handles btnHitungDenda.Click
        HitungDenda()
    End Sub

    Protected Sub btnInput_Click(sender As Object, e As EventArgs) Handles btnInput.Click
        Dim kodeAnggota As String = ddlAnggota.SelectedValue

        Try
            If String.IsNullOrEmpty(ddlAnggota.Text) Then
                lblOutput.Text = "<div class='alert alert-warning'>Pilih Anggota terlebih dahulu!</div>"
                Return
            End If

            If String.IsNullOrEmpty(DDLBuku.SelectedValue) Then
                lblOutput.Text = "<div class='alert alert-warning'>Pilih Buku terlebih dahulu!</div>"
                Return
            End If

            If String.IsNullOrEmpty(txtJumlahBuku.Text) Then
                lblOutput.Text = "<div class='alert alert-warning'>Masukkan jumlah buku!</div>"
                Return
            End If

            If String.IsNullOrEmpty(txtDibayar.Text) Then
                lblOutput.Text = "<div class='alert alert-warning'>Masukkan jumlah yang dibayar!</div>"
                Return
            End If

            If String.IsNullOrEmpty(txtKembali.Text) Then
                txtKembali.Text = "0"
            End If

            Dim values() As String = DDLBuku.SelectedValue.Split("|"c)
            If values.Length < 2 Then
                lblOutput.Text = "<div class='alert alert-warning'>Data buku tidak valid!</div>"
                Return
            End If

            Dim kodeBuku As String = values(0)
            Dim noPinjam As String = values(1)

            Dim jumlahBuku As Integer = 0
            If Integer.TryParse(txtJumlahBuku.Text, jumlahBuku) = False Then
                lblOutput.Text = "<div class='alert alert-danger'>Jumlah buku tidak valid.</div>"
                Return
            End If
            If Not ValidasiPeminjaman(noPinjam, kodeBuku, jumlahBuku) Then
                Return
            End If

            HitungDenda()
            Dim denda As Decimal = 0
            If Not String.IsNullOrEmpty(lbldenda.Text) AndAlso lbldenda.Text <> "0" Then
                Dim dendaString As String = lbldenda.Text.Replace("Rp ", "").Replace(".", "").Replace(",", "").Trim()
                denda = Convert.ToDecimal(dendaString)
            End If

            Dim noKembali As String = lblno.Text
            If Session("lvpetugas") Is Nothing Then
                lblOutput.Text = "<div class='alert alert-danger'>Session telah habis. Silakan login kembali.</div>"
                Return
            End If
            Dim kodePetugas As String = Session("akun").ToString()

            Dim dibayar As Decimal = CDec(txtDibayar.Text)
            Dim kembali As Decimal = dibayar - denda
            txtKembali.Text = kembali.ToString("N0")

            Dim tglKembali As String = DateTime.Now.ToString("yyyy-MM-dd")
            Dim totalKembali As Decimal = kembali

            Dim queryInsertKembali As String =
                "INSERT INTO TbKembali (NoKembali, TglKembali, TotalKembali, Denda, Dibayar, Kembali, KodeAnggota,KodePetugas) " &
                "VALUES ('" & noKembali & "', '" & tglKembali & "', '" & totalKembali & "', " & denda & ", " & dibayar & ", " & kembali & ",  '" &
                kodeAnggota & "', '" & kodePetugas & "')"

            Mycommand(FConstr, queryInsertKembali)

            Dim queryInsertDetail As String =
                "INSERT INTO TbKembaliDetail (NoKembali, KodeBuku, JumlahBuku) " &
                "VALUES ('" & noKembali & "', '" & kodeBuku & "', " & jumlahBuku & ")"

            Mycommand(FConstr, queryInsertDetail)

            TambahStok(kodeBuku, jumlahBuku)

            lblOutput.Text = "<div class='alert alert-success'>" &
                  "<strong>Pengembalian Berhasil:</strong><br/>" &
                  "No. Pengembalian: " & noKembali & "<br/>" &
                  "Kode Anggota: " & kodeAnggota & "<br/>" &
                  "Kode Buku: " & kodeBuku & "<br/>" &
                  "Jumlah Buku: " & jumlahBuku & "<br/>" &
                  "Denda: " & String.Format("Rp {0:N0}", denda) & "</div>"

            Dim queryDeleteDetail As String = "DELETE FROM TbDetailPinjam WHERE NoPinjam = '" & noPinjam & "' AND KodeBuku = '" & kodeBuku & "'"
            Mycommand(FConstr, queryDeleteDetail)

            Dim cekDetailQuery As String = "SELECT COUNT(*) FROM TbDetailPinjam WHERE NoPinjam = '" & noPinjam & "'"
            Dim dsCekDetail As DataSet = AmbilDataset("CekDetail", cekDetailQuery, FConstr)
            Dim jumlahSisaDetail As Integer = Convert.ToInt32(dsCekDetail.Tables("CekDetail").Rows(0)(0))

            If jumlahSisaDetail = 0 Then
                Dim queryDeletePinjam As String = "DELETE FROM TbPinjam WHERE NoPinjam = '" & noPinjam & "'"
                Mycommand(FConstr, queryDeletePinjam)
            End If


            Call NoOtomatis()
            DetailAnggota()
            ClearBukuSelection()

        Catch ex As Exception
            lblOutput.Text = "<div class='alert alert-danger'>Error: " & ex.Message & "</div>"
        End Try
    End Sub

    Private Function ValidasiPeminjaman(noPinjam As String, kodeBuku As String, jumlahBuku As Integer) As Boolean
        Dim query As String = "SELECT JumlahBuku FROM TbDetailPinjam " &
                            "WHERE NoPinjam = '" & noPinjam & "' AND KodeBuku = '" & kodeBuku & "' " &
                            "AND NOT EXISTS ( " &
                            "  SELECT 1 FROM TbKembaliDetail " &
                            "  JOIN TbKembali ON TbKembaliDetail.NoKembali = TbKembali.NoKembali " &
                            "  WHERE TbKembali.KodeAnggota = (SELECT KodeAnggota FROM TbPinjam WHERE NoPinjam = '" & noPinjam & "') " &
                            "  AND TbKembaliDetail.KodeBuku = TbDetailPinjam.KodeBuku " &
                            "  AND TbKembaliDetail.JumlahBuku = TbDetailPinjam.JumlahBuku " & ")"

        Dim ds As DataSet = AmbilDataset("ValidasiPinjam", query, FConstr)

        If ds.Tables("ValidasiPinjam").Rows.Count = 0 Then
            lblOutput.Text = "<div class='alert alert-danger'>Buku ini tidak dalam status dipinjam atau sudah pernah dikembalikan.</div>"
            Return False
        End If

        Dim jumlahPinjam As Integer = Convert.ToInt32(ds.Tables("ValidasiPinjam").Rows(0)("JumlahBuku"))
        If jumlahBuku > jumlahPinjam Then
            lblOutput.Text = "<div class='alert alert-danger'>Jumlah buku yang dikembalikan (" & jumlahBuku & ") lebih banyak dari yang dipinjam (" & jumlahPinjam & ").</div>"
            Return False
        End If

        Return True
    End Function

    Private Sub TambahStok(kodeBuku As String, jumlahBuku As Integer)
        Mycommand(FConstr, "UPDATE TbBuku SET StokBuku = StokBuku + " & jumlahBuku & " WHERE KodeBuku = '" & kodeBuku & "'")
    End Sub

    Protected Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        ClearForm()
    End Sub

    Protected Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Response.Redirect("login2.aspx")
    End Sub

    Private Sub ClearForm()
        Me.lblnama.Text = ""
        Me.lblhp.Text = ""
        Me.lblalamat.Text = ""
        Me.lblJudul.Text = ""
        Me.lbltglpinjam.Text = ""
        Me.txtJumlahBuku.Text = ""
        Me.lbldenda.Text = ""
        Me.lblOutput.Text = ""
        Me.Literal1.Text = ""
        Me.LiteralPengembalian.Text = ""
        Me.lblInfoPinjaman.Text = "Total buku yang masih dipinjam: <strong>0</strong>"
        Me.lblTelahKembali.Text = "Total buku yang telah dikembalikan: <strong>0</strong>"
        Me.txtDibayar.Text = ""
        Me.txtKembali.Text = ""

        If ddlAnggota.Items.Count > 0 Then
            ddlAnggota.SelectedIndex = 0
        End If
        Me.DDLBuku.Items.Clear()
        Me.DDLBuku.Items.Add(New ListItem("-- Pilih Buku --", ""))
    End Sub

    Private Sub ClearBukuSelection()
        Me.lblJudul.Text = ""
        Me.lbltglpinjam.Text = ""
        Me.txtJumlahBuku.Text = ""
        Me.lbldenda.Text = ""
        Me.txtDibayar.Text = ""
        Me.txtKembali.Text = ""

        If DDLBuku.Items.Count > 0 Then
            DDLBuku.SelectedIndex = 0
        End If
    End Sub

    Protected Sub txtDibayar_TextChanged(sender As Object, e As EventArgs) Handles txtDibayar.TextChanged
        If String.IsNullOrEmpty(lbldenda.Text) Or String.IsNullOrEmpty(txtDibayar.Text) Then
            txtKembali.Text = "0"
            Return
        End If

        Try
            Dim denda As Decimal = 0
            If lbldenda.Text <> "0" Then
                Dim dendaString As String = lbldenda.Text.Replace("Rp ", "").Replace(".", "").Replace(",", "").Trim()
                denda = Convert.ToDecimal(dendaString)
            End If

            Dim dibayar As Decimal = Convert.ToDecimal(txtDibayar.Text)
            Dim kembali As Decimal = dibayar - denda
            txtKembali.Text = String.Format("{0:N0}", kembali)
        Catch ex As Exception
            lblOutput.Text = "<div class='alert alert-danger'>Error menghitung kembalian: " & ex.Message & "</div>"
        End Try
    End Sub
End Class