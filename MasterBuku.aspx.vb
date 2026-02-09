Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports KAN
Imports PERPUS

Partial Class MasterBuku
    Inherits System.Web.UI.Page
    Public Cpage As New ClsPage2
    Dim getcookie As HttpCookie

    Private Sub MasterBuku_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                Dim getCookie As HttpCookie = Context.Request.Cookies("PerpusCookie")
                If getCookie Is Nothing OrElse String.IsNullOrEmpty(getCookie.Values("akun")) Then
                    Response.Redirect("login2.aspx", True)
                Else
                    'Cpage.SetPage(Me.Page, True)
                    Call ReportLoad()
                    ClearForm()
                End If
            End If
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "confirmDelete",
              "function confirmDelete() { return confirm('Apakah Anda yakin akan menghapus data ini?'); }", True)

        Catch ex As Exception
            lblOutput.Text = "<div class='alert alert-danger'>Error: " & ex.Message & "</div>"
            Response.Redirect("login2.aspx", True)
        End Try
    End Sub
    Private Sub ClearForm()
        txtbuku.Text = String.Empty
        txtjudul.Text = String.Empty
        txtpengarang.Text = String.Empty
        txtpenerbit.Text = String.Empty
        txtahun.Text = String.Empty
        txtstok.Text = String.Empty
        lblOutput.Text = String.Empty
    End Sub
    Private Sub ReportLoad()
        Try
            Dim no As Integer = 0
            Dim DataBuku As New DataSet
            DataBuku = AmbilDataset("TbBuku", "SELECT *, 0 AS no FROM TbBuku ORDER BY KodeBuku", FConstr)

            If DataBuku.Tables("TbBuku").Rows.Count > 0 Then
                For Each LoopBuku As DataRow In DataBuku.Tables("TbBuku").Rows
                    no = no + 1
                    LoopBuku("no") = no
                Next
                litTotalData.Text = "Total: " & DataBuku.Tables("TbBuku").Rows.Count & " data"
            Else
                litTotalData.Text = "Tidak ada data"
            End If

            Me.LVReport.DataSource = DataBuku.Tables("TbBuku")
            Me.LVReport.DataBind()

            ' Registrasi script inisialisasi data binding
            Dim script As String = "if (typeof initializeTable === 'function') { initializeTable(); }"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "InitTableScript", script, True)

        Catch ex As Exception
            lblOutput.Text = "<div class='alert alert-danger'>Error loading data: " & ex.Message & "</div>"
            ' PERBAIKAN: Tambahkan logging untuk debug
            System.Diagnostics.Debug.WriteLine("ReportLoad Error: " & ex.Message)
            System.Diagnostics.Debug.WriteLine("Stack Trace: " & ex.StackTrace)
        End Try
    End Sub

    Private Function ValidateInput() As Boolean
        Dim kodeBuku As String = Trim(txtbuku.Text)
        Dim judul As String = Trim(txtjudul.Text)
        Dim pengarang As String = Trim(txtpengarang.Text)
        Dim penerbit As String = Trim(txtpenerbit.Text)
        Dim tahun As String = Trim(txtahun.Text)
        Dim stok As String = Trim(txtstok.Text)
        Dim errorMessage As String = String.Empty

        If String.IsNullOrEmpty(kodeBuku) Then
            errorMessage += "Kode Buku tidak boleh kosong.<br/>"
        End If

        If String.IsNullOrEmpty(judul) Then
            errorMessage += "Judul Buku tidak boleh kosong.<br/>"
        End If

        If String.IsNullOrEmpty(pengarang) Then
            errorMessage += "Pengarang Buku tidak boleh kosong<br/>"
        End If

        If String.IsNullOrEmpty(penerbit) Then
            errorMessage += "Penerbit Buku tidak boleh kosong.<br/>"
        End If

        If Not String.IsNullOrEmpty(tahun) AndAlso Not System.Text.RegularExpressions.Regex.IsMatch(tahun, "^[0-9]+$") Then
            errorMessage += "Tahun Buku hanya boleh berisi angka.<br/>"
        End If

        If Not String.IsNullOrEmpty(stok) AndAlso Not System.Text.RegularExpressions.Regex.IsMatch(stok, "^[0-9]+$") Then
            errorMessage += "Stok Buku hanya boleh berisi angka.<br/>"
        End If

        If Not String.IsNullOrEmpty(errorMessage) Then
            lblOutput.Text = "<div class='alert alert-warning'><strong>Validasi Error:</strong><br/>" & errorMessage & "</div>"
            Return False
        End If

        Return True
    End Function

    Private Function GetSanitizedInput() As Dictionary(Of String, String)
        Dim inputData As New Dictionary(Of String, String)
        inputData.Add("kodeBuku", Trim(txtbuku.Text).Replace("'", "''"))
        inputData.Add("judul", Trim(txtjudul.Text).Replace("'", "''"))
        inputData.Add("pengarang", Trim(txtpengarang.Text).Replace("'", "''"))
        inputData.Add("penerbit", Trim(txtpenerbit.Text).Replace("'", "''"))
        inputData.Add("tahun", Trim(txtahun.Text).Replace("'", "''"))
        inputData.Add("stok", Trim(txtstok.Text).Replace("'", "''"))
        Return inputData
    End Function


    Protected Sub btnInput_Click(sender As Object, e As EventArgs) Handles btnInput.Click
        If Not ValidateInput() Then
            Return
        End If

        'Dim kodeBuku As String = Trim(txtbuku.Text).Replace("'", "")
        'Dim judul As String = txtjudul.Text.Trim().Replace("'", "")
        'Dim pengarang As String = txtpengarang.Text.Trim().Replace("'", "")
        'Dim penerbit As String = Trim(txtpenerbit.Text).Replace("'", "")
        'Dim tahun As String = Trim(txtahun.Text).Replace("'", "")
        'Dim stok As String = Trim(txtstok.Text).Replace("'", "")
        'Dim KodeAda As Boolean = False

        Dim inputData As Dictionary(Of String, String) = GetSanitizedInput()
        Dim kodeBuku As String = inputData("kodeBuku")
        Dim judul As String = inputData("judul")
        Dim pengarang As String = inputData("pengarang")
        Dim penerbit As String = inputData("penerbit")
        Dim tahun As String = inputData("tahun")
        Dim stok As String = inputData("stok")

        Try

            Dim cekKode As New DataSet
            Dim KodeAda As Boolean = False

            cekKode = AmbilDataset("Cek", "SELECT KodeBuku FROM TBBuku WHERE KodeBuku = '" & kodeBuku & "'", FConstr)

            If cekKode.Tables("Cek").Rows.Count > 0 Then
                KodeAda = True
            Else
                KodeAda = False
            End If

            If KodeAda = False Then
                'UPDATE, INSERT, DELETE
                Mycommand(FConstr, "INSERT INTO TBBuku (KodeBuku,JudulBuku,PengarangBuku,PenerbitBuku,TahunBuku,StokBuku) VALUES ('" & kodeBuku & "', '" & judul & "', '" & pengarang & "', '" & penerbit & "', '" & tahun & "', '" & stok & "')")

                lblOutput.Text = "<strong>Input:</strong><br/>" &
                      "Kode Buku: " & kodeBuku & "<br/>" &
                      "Judul Buku: " & judul & "<br/>" &
                      "Pengarang Buku: " & pengarang & "<br/>" &
                      "Penerbit Buku: " & penerbit & "<br/>" &
                      "Tahun Buku: " & tahun & "<br/>" &
                      "Stok Buku: " & stok & " Berhasil"

                ClearForm()
                ReportLoad()

            Else

                lblOutput.Text = "<strong>Input:</strong><br/>" &
                      "Kode Buku: " & kodeBuku & "<br/>" &
                      "Judul Buku: " & judul & "<br/>" &
                      "Pengarang Buku: " & pengarang & "<br/>" &
                      "Penerbit Buku: " & penerbit & "<br/>" &
                      "Tahun Buku: " & tahun & "<br/>" &
                      "Stok Buku: " & stok & " Kode Sudah ada "
                Call ReportLoad()
            End If

        Catch ex As Exception
            lblOutput.Text = "<div class='alert alert-danger'><strong>Error:</strong><br/>" & ex.Message & "</div>"
        End Try
    End Sub

    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click

        If Not ValidateInput() Then
            Return
        End If

        Dim inputData As Dictionary(Of String, String) = GetSanitizedInput()
        Dim kodeBuku As String = inputData("kodeBuku")
        Dim judul As String = inputData("judul")
        Dim pengarang As String = inputData("pengarang")
        Dim penerbit As String = inputData("penerbit")
        Dim tahun As String = inputData("tahun")
        Dim stok As String = inputData("stok")

        'Dim kodeBuku As String = Trim(txtbuku.Text).Replace("'", "")
        'Dim judul As String = txtjudul.Text.Trim().Replace("'", "")
        'Dim pengarang As String = txtpengarang.Text.Trim().Replace("'", "")
        'Dim penerbit As String = Trim(txtpenerbit.Text).Replace("'", "")
        'Dim tahun As String = Trim(txtahun.Text).Replace("'", "")
        'Dim stok As String = Trim(txtstok.Text).Replace("'", "")
        Try

            Dim cekKode As New DataSet
            Dim KodeAda As Boolean = False
            cekKode = AmbilDataset("Cek", "SELECT KodeBuku FROM TBBuku WHERE kodebuku = '" & kodeBuku & "'", FConstr)

            If cekKode.Tables("Cek").Rows.Count > 0 Then
                KodeAda = True
            Else
                KodeAda = False
            End If

            If KodeAda = True Then
                ' Edit (Update) data
                Mycommand(FConstr, "UPDATE TBBuku SET JudulBuku = '" & judul & "' , PengarangBuku = '" & pengarang & "' , PenerbitBuku = '" & penerbit & "' , TahunBuku = '" & tahun & "' , StokBuku = '" & stok & "' where KodeBuku = '" & kodeBuku & "'")
                lblOutput.Text = "<strong>Input:</strong><br/>" &
                     "Kode Buku: " & kodeBuku & "<br/>" &
                     "Judul Buku: " & judul & "<br/>" &
                     "Pengarang Buku: " & pengarang & "<br/>" &
                     "Penerbit Buku: " & penerbit & "<br/>" &
                     "Tahun Buku: " & tahun & "<br/>" &
                     "Stok Buku: " & stok & " Edit Berhasil"
                ClearForm()
                ReportLoad()

            Else
                lblOutput.Text = "<div class='alert alert-warning'><strong>Edit Gagal:</strong><br/>" &
                                 "Kode Buku: " & kodeBuku & " tidak ditemukan!</div>"
            End If
        Catch ex As Exception
            lblOutput.Text = "<div class='alert alert-danger'><strong>Error:</strong><br/>" & ex.Message & "</div>"
        End Try

    End Sub

    Protected Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click

        Dim kodeBuku As String = Trim(txtbuku.Text).Replace("'", "")

        If String.IsNullOrEmpty(kodeBuku) Then
            lblOutput.Text = "<div class='alert alert-warning'>Kode Buku tidak boleh kosong untuk operasi hapus.</div>"
            Return
        End If

        'Dim kodeBuku As String = Trim(txtbuku.Text).Replace("'", "")
        Dim judul As String = txtjudul.Text.Trim().Replace("'", "")
        Dim pengarang As String = txtpengarang.Text.Trim().Replace("'", "")
        Dim penerbit As String = Trim(txtpenerbit.Text).Replace("'", "")
        Dim tahun As String = Trim(txtahun.Text).Replace("'", "")
        Dim stok As String = Trim(txtstok.Text).Replace("'", "")

        Try

            Dim cekKode As New DataSet
            Dim KodeAda As Boolean = False
            cekKode = AmbilDataset("Cek", "SELECT KodeBuku FROM TBBuku WHERE kodeBuku = '" & kodeBuku & "'", FConstr)

            If cekKode.Tables("Cek").Rows.Count > 0 Then
                KodeAda = True
            Else
                KodeAda = False
            End If

            If KodeAda = True Then
                Mycommand(FConstr, "DELETE FROM TBBuku WHERE KodeBuku = '" & kodeBuku & "'")

                lblOutput.Text = "<strong>Input:</strong><br/>" &
                     "Kode Buku: " & kodeBuku & "<br/>" &
                     "Judul Buku: " & judul & "<br/>" &
                     "Pengarang Buku: " & pengarang & "<br/>" &
                     "Penerbit Buku: " & penerbit & "<br/>" &
                     "Tahun Buku: " & tahun & "<br/>" &
                     "Stok Buku: " & stok & "<br/>Data Berhasil dihapus."

                ClearForm()
                ReportLoad()

            Else

                lblOutput.Text = "<strong>Input</strong><br/>" &
                      "Kode Buku " & kodeBuku & "<br/>" &
                      "Judul Buku " & judul & "<br/>" &
                      "Pengarang Buku " & pengarang & "<br/>" &
                      "Penerbit Buku " & penerbit & "<br/>" &
                      "Tahun Buku " & tahun & "<br/>" &
                      "Stok Buku " & stok & " Kode Sudah ada "
            End If

        Catch ex As Exception
            lblOutput.Text = "<div class='alert alert-danger'><strong>Error:</strong><br/>" & ex.Message & "</div>"
        End Try

    End Sub


    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
        txtbuku.Enabled = True
    End Sub

    Protected Sub LVReport_ItemCommand(ByVal sender As Object, ByVal e As ListViewCommandEventArgs)
        If e.CommandName = "PilihData" Then
            ' Mendapatkan indeks item yang dipilih
            Dim index As Integer = Convert.ToInt32(e.CommandArgument)

            ' Mendapatkan reference ke kontrol di item yang dipilih
            Dim lblKodeBuku As Label = DirectCast(e.Item.FindControl("lblKodeBuku"), Label)
            Dim lblJudul As Label = DirectCast(e.Item.FindControl("lbljudulbuku"), Label)
            Dim LblPengarang As Label = DirectCast(e.Item.FindControl("lblpengarang"), Label)
            Dim lblpenerbit As Label = DirectCast(e.Item.FindControl("lblpenerbit"), Label)
            Dim lbltahun As Label = DirectCast(e.Item.FindControl("lbltahun"), Label)
            Dim lblstok As Label = DirectCast(e.Item.FindControl("lblstok"), Label)

            ' Mengisi form dengan data yang dipilih
            txtbuku.Text = lblKodeBuku.Text
            txtjudul.Text = lblJudul.Text
            txtpengarang.Text = LblPengarang.Text
            txtpenerbit.Text = lblpenerbit.Text
            txtahun.Text = lbltahun.Text
            txtstok.Text = lblstok.Text

            txtbuku.Enabled = False

            ' Tampilkan pesan bahwa data berhasil dipilih
            lblOutput.Text = "<div Class='alert alert-info'>Data Buku berhasil dipilih untuk diedit</div>"

        ElseIf e.CommandName = "HapusData" Then
            Dim kodeBuku As String = e.CommandArgument.ToString()

            Try
                ' Gunakan fungsi Mycommand yang sudah ada untuk konsistensi
                Mycommand(FConstr, "DELETE FROM TbBuku WHERE KodeBuku = '" & kodeBuku.Replace("'", "''") & "'")

                ' Tampilkan pesan sukses
                lblOutput.Text = "<div class='alert alert-success'>Data Buku dengan kode " & kodeBuku & " berhasil dihapus</div>"

                ' Refresh data setelah penghapusan
                ReportLoad()

            Catch ex As Exception
                ' Tampilkan pesan error
                lblOutput.Text = "<div class='alert alert-danger'>Error saat menghapus data: " & ex.Message & "</div>"
            End Try
        End If
    End Sub

    Private Sub BindData()
        Try
            ' Buat koneksi database
            Dim conn As New SqlConnection(ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString)

            ' Membuat query untuk mengambil data buku
            Dim strSQL As String = "SELECT ROW_NUMBER() OVER(ORDER BY KodeBuku) AS no, " &
                              "KodeBuku, JudulBuku, PengarangBuku, PenerbitBuku,TahunBuku, StokBuku FROM TblBuku ORDER BY KodeBuku"

            ' Buat adapter dan data table
            Dim adapter As New SqlDataAdapter(strSQL, conn)
            Dim dt As New DataTable()

            ' Isi datatable dengan data dari database
            adapter.Fill(dt)

            ' Bind data ke ListView
            LVReport.DataSource = dt
            LVReport.DataBind()

            ' Update total data yang ditampilkan
            litTotalData.Text = dt.Rows.Count & " Data"

            ' Bersihkan resource
            adapter.Dispose()
            dt.Dispose()

        Catch ex As Exception
            ' Tampilkan pesan error jika terjadi kesalahan
            lblOutput.Text = "<div class='alert alert-danger'>Error saat memuat data: " & ex.Message & "</div>"
        End Try
    End Sub

End Class
