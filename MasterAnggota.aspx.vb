Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports KAN
Imports PERPUS
Imports System.Configuration

Partial Class MasterAnggota
    Inherits System.Web.UI.Page
    Public Cpage As New ClsPage2
    Dim getcookie As HttpCookie

    Private Sub MasterAnggota_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                Dim getcookie As HttpCookie = Context.Request.Cookies("PerpusCookie")
                If getcookie Is Nothing OrElse String.IsNullOrEmpty(getcookie.Values("akun")) Then
                    Response.Redirect("login2.aspx", True)
                    Return
                Else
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
        txtAnggota.Text = String.Empty
        txtnama.Text = String.Empty
        txtalamat.Text = String.Empty
        txthp.Text = String.Empty
        ddlOptions.SelectedIndex = 0
        lblOutput.Text = String.Empty
    End Sub

    Private Sub ReportLoad()
        Try
            Dim no As Integer = 0
            Dim DataAnggota As New DataSet
            DataAnggota = AmbilDataset("TabelAnggota", "SELECT *, 0 AS no FROM TabelAnggota ORDER BY Id", FConstr)

            If DataAnggota.Tables("TabelAnggota").Rows.Count > 0 Then
                For Each LoopAnggota As DataRow In DataAnggota.Tables("TabelAnggota").Rows
                    no = no + 1
                    LoopAnggota("no") = no
                Next
                litTotalData.Text = "Total: " & DataAnggota.Tables("TabelAnggota").Rows.Count & " data"
            Else
                litTotalData.Text = "Tidak ada data"
            End If

            Me.LVReport.DataSource = DataAnggota.Tables("TabelAnggota")
            Me.LVReport.DataBind()

            ' Registrasi script inisialisasi data binding
            Dim script As String = "if (typeof initializeTable === 'function') { initializeTable(); }"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "InitTableScript", script, True)

        Catch ex As Exception
            lblOutput.Text = "<div class='alert alert-danger'>Error loading data: " & ex.Message & "</div>"
        End Try
    End Sub

    Private Function ValidateInput() As Boolean
        Dim kodeAnggota As String = Trim(txtAnggota.Text)
        Dim nama As String = Trim(txtnama.Text)
        Dim jk As String = ddlOptions.SelectedItem.Text
        Dim alamat As String = Trim(txtalamat.Text)
        Dim hp As String = Trim(txthp.Text)
        Dim errorMessage As String = String.Empty

        If String.IsNullOrEmpty(kodeAnggota) Then
            errorMessage += "Kode Anggota tidak boleh kosong.<br/>"
        End If

        If String.IsNullOrEmpty(nama) Then
            errorMessage += "Nama Anggota tidak boleh kosong.<br/>"
        End If

        If ddlOptions.SelectedIndex = 0 Then
            errorMessage += "Jenis Kelamin harus dipilih.<br/>"
        End If

        If String.IsNullOrEmpty(alamat) Then
            errorMessage += "Alamat Anggota tidak boleh kosong.<br/>"
        End If

        If kodeAnggota.Length > 20 Then
            errorMessage += "Kode Anggota tidak boleh lebih dari 20 karakter.<br/>"
        End If

        If nama.Length > 50 Then
            errorMessage += "Nama Anggota tidak boleh lebih dari 50 karakter.<br/>"
        End If

        If Not String.IsNullOrEmpty(hp) AndAlso Not System.Text.RegularExpressions.Regex.IsMatch(hp, "^[0-9]+$") Then
            errorMessage += "Nomor Telepon hanya boleh berisi angka.<br/>"
        End If

        If Not String.IsNullOrEmpty(errorMessage) Then
            lblOutput.Text = "<div class='alert alert-warning'><strong>Validasi Error:</strong><br/>" & errorMessage & "</div>"
            Return False
        End If

        Return True
    End Function

    Private Function GetSanitizedInput() As Dictionary(Of String, String)
        Dim inputData As New Dictionary(Of String, String)
        inputData.Add("kodeAnggota", Trim(txtAnggota.Text).Replace("'", "''"))
        inputData.Add("nama", Trim(txtnama.Text).Replace("'", "''"))
        inputData.Add("jk", ddlOptions.SelectedItem.Text)
        inputData.Add("alamat", Trim(txtalamat.Text).Replace("'", "''"))
        inputData.Add("hp", Trim(txthp.Text).Replace("'", "''"))
        Return inputData
    End Function

    Protected Sub btnInput_Click(sender As Object, e As EventArgs) Handles btnInput.Click
        If Not ValidateInput() Then
            Return
        End If

        Dim inputData As Dictionary(Of String, String) = GetSanitizedInput()
        Dim kodeAnggota As String = inputData("kodeAnggota")
        Dim nama As String = inputData("nama")
        Dim jk As String = inputData("jk")
        Dim alamat As String = inputData("alamat")
        Dim hp As String = inputData("hp")

        Try
            Dim cekKode As New DataSet
            cekKode = AmbilDataset("Cek", "SELECT Id FROM TabelAnggota WHERE kodeanggota = '" & kodeAnggota & "'", FConstr)

            If cekKode.Tables("Cek").Rows.Count = 0 Then
                Mycommand(FConstr, "INSERT INTO TabelAnggota (KodeAnggota, NamaAnggota, JenisKelamin, AlamatAnggota, Nohp) VALUES ('" &
                          kodeAnggota & "', '" & nama & "', '" & UCase(jk) & "', '" & alamat & "', '" & hp & "')")

                lblOutput.Text = "<div class='alert alert-success'><strong>Input Berhasil:</strong><br/>" &
                                 "Kode Anggota: " & kodeAnggota & "<br/>" &
                                 "Nama Anggota: " & nama & "<br/>" &
                                 "Jenis Kelamin: " & jk & "<br/>" &
                                 "Alamat Anggota: " & alamat & "<br/>" &
                                 "No. Telepon: " & hp & "</div>"

                ClearForm()
                ReportLoad()
            Else
                lblOutput.Text = "<div class='alert alert-danger'><strong>Input Gagal:</strong><br/>" &
                              "Kode Anggota: " & kodeAnggota & " sudah ada dalam database!</div>"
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
        Dim kodeAnggota As String = inputData("kodeAnggota")
        Dim nama As String = inputData("nama")
        Dim jk As String = inputData("jk")
        Dim alamat As String = inputData("alamat")
        Dim hp As String = inputData("hp")

        Try
            Dim cekKode As New DataSet
            cekKode = AmbilDataset("Cek", "SELECT Id FROM TabelAnggota WHERE kodeanggota = '" & kodeAnggota & "'", FConstr)

            If cekKode.Tables("Cek").Rows.Count > 0 Then
                Mycommand(FConstr, "UPDATE TabelAnggota SET NamaAnggota = '" & nama &
                          "', JenisKelamin = '" & UCase(jk) & "', AlamatAnggota = '" & alamat &
                          "', NoHp = '" & hp & "' WHERE KodeAnggota = '" & kodeAnggota & "'")

                lblOutput.Text = "<div class='alert alert-success'><strong>Edit Berhasil:</strong><br/>" &
                                 "Kode Anggota: " & kodeAnggota & "<br/>" &
                                 "Nama Anggota: " & nama & "<br/>" &
                                 "Jenis Kelamin: " & jk & "<br/>" &
                                 "Alamat Anggota: " & alamat & "<br/>" &
                                 "No. Telepon: " & hp & "</div>"

                ClearForm()
                ReportLoad()
            Else
                lblOutput.Text = "<div class='alert alert-warning'><strong>Edit Gagal:</strong><br/>" &
                                 "Kode Anggota: " & kodeAnggota & " tidak ditemukan!</div>"
            End If
        Catch ex As Exception
            lblOutput.Text = "<div class='alert alert-danger'><strong>Error:</strong><br/>" & ex.Message & "</div>"
        End Try
    End Sub

    Protected Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        Dim kodeAnggota As String = Trim(txtAnggota.Text).Replace("'", "''")

        If String.IsNullOrEmpty(kodeAnggota) Then
            lblOutput.Text = "<div class='alert alert-warning'>Kode Anggota tidak boleh kosong untuk operasi hapus.</div>"
            Return
        End If

        Try
            Dim cekKode As New DataSet
            cekKode = AmbilDataset("Cek", "SELECT Id FROM TabelAnggota WHERE kodeanggota = '" & kodeAnggota & "'", FConstr)

            If cekKode.Tables("Cek").Rows.Count > 0 Then
                Mycommand(FConstr, "DELETE FROM TabelAnggota WHERE KodeAnggota = '" & kodeAnggota & "'")

                lblOutput.Text = "<div class='alert alert-success'><strong>Hapus Berhasil:</strong><br/>" &
                                 "Kode Anggota: " & kodeAnggota & " telah dihapus dari database.</div>"

                ClearForm()
                ReportLoad()
            Else
                lblOutput.Text = "<div class='alert alert-warning'><strong>Hapus Gagal:</strong><br/>" &
                                 "Kode Anggota: " & kodeAnggota & " tidak ditemukan!</div>"
            End If
        Catch ex As Exception
            lblOutput.Text = "<div class='alert alert-danger'><strong>Error:</strong><br/>" & ex.Message & "</div>"
        End Try
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    ' Handler untuk tombol Pilih dan Hapus pada ListView
    'Protected Sub LVReport_ItemCommand(ByVal sender As Object, ByVal e As ListViewCommandEventArgs)
    '    If e.CommandName = "PilihData" Then
    '        ' Mendapatkan indeks item yang dipilih
    '        Dim index As Integer = Convert.ToInt32(e.CommandArgument)

    '        ' Mendapatkan reference ke kontrol di item yang dipilih
    '        Dim lblKodeAnggota As Label = DirectCast(e.Item.FindControl("lblKodeAnggota"), Label)
    '        Dim lblNamaAnggota As Label = DirectCast(e.Item.FindControl("lblNamaAnggota"), Label)
    '        Dim lblJenisKelamin As Label = DirectCast(e.Item.FindControl("lblJenisKelamin"), Label)
    '        Dim lblAlamatAnggota As Label = DirectCast(e.Item.FindControl("lblAlamatAnggota"), Label)
    '        Dim lblNoHp As Label = DirectCast(e.Item.FindControl("lblNoHp"), Label)

    '        ' Mengisi form dengan data yang dipilih
    '        txtAnggota.Text = lblKodeAnggota.Text
    '        txtnama.Text = lblNamaAnggota.Text

    '        ' Set dropdown jenis kelamin berdasarkan nilai yang ada
    '        If lblJenisKelamin.Text = "Pria" Then
    '            ddlOptions.SelectedValue = "1"
    '        ElseIf lblJenisKelamin.Text = "Wanita" Then
    '            ddlOptions.SelectedValue = "2"
    '        End If

    '        txtalamat.Text = lblAlamatAnggota.Text
    '        txthp.Text = lblNoHp.Text

    '        ' Nonaktifkan field kode anggota karena sedang dalam mode edit
    '        txtAnggota.Enabled = False

    '        ' Tampilkan pesan bahwa data berhasil dipilih
    '        lblOutput.Text = "<div class='alert alert-info'>Data anggota berhasil dipilih untuk diedit</div>"

    '    ElseIf e.CommandName = "HapusData" Then
    '        ' Mendapatkan kode anggota yang akan dihapus
    '        Dim kodeAnggota As String = e.CommandArgument.ToString()

    '        Try
    '            ' Buat koneksi dan query untuk menghapus data
    '            Dim conn As New SqlConnection(ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString)
    '            Dim cmd As New SqlCommand("DELETE FROM TblAnggota WHERE KodeAnggota = @KodeAnggota", conn)

    '            ' Tambahkan parameter
    '            cmd.Parameters.AddWithValue("@KodeAnggota", kodeAnggota)

    '            ' Buka koneksi dan eksekusi query
    '            conn.Open()
    '            Dim result As Integer = cmd.ExecuteNonQuery()
    '            conn.Close()

    '            ' Refresh data setelah penghapusan
    '            BindData()

    '            ' Tampilkan pesan sukses
    '            lblOutput.Text = "<div class='alert alert-success'>Data anggota berhasil dihapus</div>"

    '        Catch ex As Exception
    '            ' Tampilkan pesan error
    '            lblOutput.Text = "<div class='alert alert-danger'>Error: " & ex.Message & "</div>"
    '        End Try
    '    End If
    'End Sub

    Protected Sub LVReport_ItemCommand(ByVal sender As Object, ByVal e As ListViewCommandEventArgs)
        If e.CommandName = "PilihData" Then
            ' Mendapatkan indeks item yang dipilih
            Dim index As Integer = Convert.ToInt32(e.CommandArgument)

            ' Mendapatkan reference ke kontrol di item yang dipilih
            Dim lblKodeAnggota As Label = DirectCast(e.Item.FindControl("lblKodeAnggota"), Label)
            Dim lblNamaAnggota As Label = DirectCast(e.Item.FindControl("lblNamaAnggota"), Label)
            Dim lblJenisKelamin As Label = DirectCast(e.Item.FindControl("lblJenisKelamin"), Label)
            Dim lblAlamatAnggota As Label = DirectCast(e.Item.FindControl("lblAlamatAnggota"), Label)
            Dim lblNoHp As Label = DirectCast(e.Item.FindControl("lblNoHp"), Label)

            ' Mengisi form dengan data yang dipilih
            txtAnggota.Text = lblKodeAnggota.Text
            txtnama.Text = lblNamaAnggota.Text

            ' Set dropdown jenis kelamin berdasarkan nilai yang ada
            If lblJenisKelamin.Text = "Pria" Then
                ddlOptions.SelectedValue = "1"
            ElseIf lblJenisKelamin.Text = "Wanita" Then
                ddlOptions.SelectedValue = "2"
            End If

            txtalamat.Text = lblAlamatAnggota.Text
            txthp.Text = lblNoHp.Text

            ' Nonaktifkan field kode anggota karena sedang dalam mode edit
            txtAnggota.Enabled = False

            ' Tampilkan pesan bahwa data berhasil dipilih
            lblOutput.Text = "<div class='alert alert-info'>Data anggota berhasil dipilih untuk diedit</div>"

        ElseIf e.CommandName = "HapusData" Then
            ' Mendapatkan kode anggota yang akan dihapus
            Dim kodeAnggota As String = e.CommandArgument.ToString()

            Try
                ' Gunakan fungsi Mycommand yang sudah ada untuk konsistensi
                Mycommand(FConstr, "DELETE FROM TabelAnggota WHERE KodeAnggota = '" & kodeAnggota.Replace("'", "''") & "'")

                ' Tampilkan pesan sukses
                lblOutput.Text = "<div class='alert alert-success'>Data anggota dengan kode " & kodeAnggota & " berhasil dihapus</div>"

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

            ' Membuat query untuk mengambil data anggota
            Dim strSQL As String = "SELECT ROW_NUMBER() OVER(ORDER BY KodeAnggota) AS no, Id, " &
                              "KodeAnggota, NamaAnggota, " &
                              "CASE WHEN JenisKelamin = '1' THEN 'Pria' ELSE 'Wanita' END AS JenisKelamin, " &
                              "AlamatAnggota, NoHp FROM TblAnggota ORDER BY KodeAnggota"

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