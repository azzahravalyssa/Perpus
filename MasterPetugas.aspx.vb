Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports KAN
Imports PERPUS

Partial Class MasterPetugas
    Inherits System.Web.UI.Page
    Public Cpage As New ClsPage2
    Dim getcookie As HttpCookie

    Private Sub MasterPetugas_Load(sender As Object, e As EventArgs) Handles Me.Load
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
        TxtPetugas.Text = String.Empty
        txtPassword.Text = String.Empty
        ddlOptions.SelectedIndex = 0
        lblOutput.Text = String.Empty
    End Sub

    Private Sub ReportLoad()
        Try
            Dim no As Integer = 0
            Dim Datapetugas As New DataSet
            Datapetugas = AmbilDataset("TbPetugas", "SELECT *, 0 AS no FROM TbPetugas ORDER BY Id", FConstr)

            If Datapetugas.Tables("TbPetugas").Rows.Count > 0 Then
                For Each LoopPetugas As DataRow In Datapetugas.Tables("TbPetugas").Rows
                    no = no + 1
                    LoopPetugas("no") = no
                Next

                litTotalData.Text = "Total: " & Datapetugas.Tables("TbPetugas").Rows.Count & " data"
            Else
                litTotalData.Text = "Tidak ada data"
            End If

            Me.LVReport.DataSource = Datapetugas.Tables("TbPetugas")
            Me.LVReport.DataBind()

            ' Registrasi script inisialisasi data binding
            Dim script As String = "if (typeof initializeTable === 'function') { initializeTable(); }"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "InitTableScript", script, True)

        Catch ex As Exception
            lblOutput.Text = "<div class='alert alert-danger'>Error loading data: " & ex.Message & "</div>"
        End Try
    End Sub
    Private Function ValidateInput() As Boolean
        Dim kodePetugas As String = Trim(TxtPetugas.Text)
        Dim password As String = Trim(txtPassword.Text)
        Dim level As String = ddlOptions.SelectedItem.Text
        Dim errorMessage As String = String.Empty

        If String.IsNullOrEmpty(kodePetugas) Then
            errorMessage += "Kode Petugas tidak boleh kosong.<br/>"
        End If

        If String.IsNullOrEmpty(password) Then
            errorMessage += "Password tidak boleh kosong.<br/>"
        End If

        If ddlOptions.SelectedIndex = 0 Then
            errorMessage += "Level Petugas harus dipilih.<br/>"
        End If

        If kodePetugas.Length > 20 Then
            errorMessage += "Kode Petugas tidak boleh lebih dari 20 karakter.<br/>"
        End If

        If Not String.IsNullOrEmpty(password) AndAlso password.Length < 6 Then
            errorMessage += "Password harus minimal 6 karakter.<br/>"
        End If

        If Not String.IsNullOrEmpty(errorMessage) Then
            lblOutput.Text = "<div class='alert alert-warning'><strong>Validasi Error:</strong><br/>" & errorMessage & "</div>"
            Return False
        End If

        Return True
    End Function

    Private Function GetSanitizedInput() As Dictionary(Of String, String)
        Dim inputData As New Dictionary(Of String, String)
        inputData.Add("kodePetugas", Trim(TxtPetugas.Text).Replace("'", "''"))
        inputData.Add("password", Trim(txtPassword.Text).Replace("'", "''"))
        inputData.Add("level", ddlOptions.SelectedItem.Text)
        Return inputData
    End Function

    Protected Sub btnInput_Click(sender As Object, e As EventArgs) Handles btnInput.Click
        If Not ValidateInput() Then
            Return
        End If

        Dim inputData As Dictionary(Of String, String) = GetSanitizedInput()
        Dim kodePetugas As String = inputData("kodePetugas")
        Dim password As String = inputData("password")
        Dim level As String = inputData("level")

        Try
            Dim cekKode As New DataSet
            cekKode = AmbilDataset("Cek", "SELECT Id FROM TbPetugas WHERE kodepetugas = '" & kodePetugas & "'", FConstr)

            If cekKode.Tables("Cek").Rows.Count = 0 Then
                Mycommand(FConstr, "INSERT TbPetugas (KodePetugas,PwdPetugas,LvPetugas) VALUES ('" &
                          kodePetugas & "', '" & password & "','" & UCase(level) & "')")

                lblOutput.Text = "<div class='alert alert-success'><strong>Input Berhasil:</strong><br/>" &
                                 "Kode Petugas: " & kodePetugas & "<br/>" &
                                 "Level: " & level & "</div>"

                ClearForm()
                ReportLoad()
            Else
                lblOutput.Text = "<div class='alert alert-danger'><strong>Input Gagal:</strong><br/>" &
                              "Kode Petugas: " & kodePetugas & " sudah ada dalam database!</div>"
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
        Dim kodePetugas As String = inputData("kodePetugas")
        Dim password As String = inputData("password")
        Dim level As String = inputData("level")

        Try
            Dim cekKode As New DataSet
            cekKode = AmbilDataset("Cek", "SELECT Id FROM TbPetugas WHERE kodepetugas = '" & kodePetugas & "'", FConstr)

            If cekKode.Tables("Cek").Rows.Count > 0 Then
                Mycommand(FConstr, "UPDATE TbPetugas SET PwdPetugas = '" & password &
                          "', LvPetugas = '" & UCase(level) & "' WHERE KodePetugas = '" & kodePetugas & "'")

                lblOutput.Text = "<div class='alert alert-success'><strong>Edit Berhasil:</strong><br/>" &
                                 "Kode Petugas: " & kodePetugas & "<br/>" &
                                 "Level: " & level & "</div>"

                ClearForm()
                ReportLoad()
            Else
                lblOutput.Text = "<div class='alert alert-warning'><strong>Edit Gagal:</strong><br/>" &
                                 "Kode Petugas: " & kodePetugas & " tidak ditemukan!</div>"
            End If
        Catch ex As Exception
            lblOutput.Text = "<div class='alert alert-danger'><strong>Error:</strong><br/>" & ex.Message & "</div>"
        End Try
    End Sub

    Protected Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        Dim kodePetugas As String = Trim(TxtPetugas.Text).Replace("'", "''")

        If String.IsNullOrEmpty(kodePetugas) Then
            lblOutput.Text = "<div class='alert alert-warning'>Kode Petugas tidak boleh kosong untuk operasi hapus.</div>"
            Return
        End If

        Try
            Dim cekKode As New DataSet
            cekKode = AmbilDataset("Cek", "SELECT Id FROM TbPetugas WHERE kodepetugas = '" & kodePetugas & "'", FConstr)

            If cekKode.Tables("Cek").Rows.Count > 0 Then
                Mycommand(FConstr, "DELETE FROM TbPetugas WHERE KodePetugas = '" & kodePetugas & "'")

                lblOutput.Text = "<div class='alert alert-success'><strong>Hapus Berhasil:</strong><br/>" &
                                 "Kode Petugas: " & kodePetugas & " telah dihapus dari database.</div>"

                ClearForm()
                ReportLoad()
            Else
                lblOutput.Text = "<div class='alert alert-warning'><strong>Hapus Gagal:</strong><br/>" &
                                 "Kode Petugas: " & kodePetugas & " tidak ditemukan!</div>"
            End If
        Catch ex As Exception
            lblOutput.Text = "<div class='alert alert-danger'><strong>Error:</strong><br/>" & ex.Message & "</div>"
        End Try
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    Protected Sub LVReport_ItemCommand(sender As Object, e As ListViewCommandEventArgs) Handles LVReport.ItemCommand
        If e.CommandName = "PilihData" Then
            Try
                Dim index As Integer = Convert.ToInt32(e.CommandArgument)
                Dim row As ListViewDataItem = LVReport.Items(index)

                TxtPetugas.Text = DirectCast(row.FindControl("lblKodePetugas"), Label).Text
                txtPassword.Text = DirectCast(row.FindControl("lblPassword"), Label).Text

                Dim lvPetugas As String = DirectCast(row.FindControl("lblLevel"), Label).Text
                For i As Integer = 0 To ddlOptions.Items.Count - 1
                    If ddlOptions.Items(i).Text.ToUpper() = lvPetugas.ToUpper() Then
                        ddlOptions.SelectedIndex = i
                        Exit For
                    End If
                Next

                btnEdit.Focus()

                lblOutput.Text = "<div class='alert alert-info'>Data telah dipilih untuk diedit. Gunakan tombol Edit untuk menyimpan perubahan.</div>"

                Dim script As String = "$(document).ready(function() { " &
                                      "$('#tablePetugas tbody tr:eq(" & index & ")').addClass('selected'); });"
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "SelectRowScript", script, True)
            Catch ex As Exception
                lblOutput.Text = "<div class='alert alert-danger'>Error saat memilih data: " & ex.Message & "</div>"
            End Try
        ElseIf e.CommandName = "HapusData" Then
            Try
                Dim kodePetugas As String = e.CommandArgument.ToString().Replace("'", "''")

                Dim cekKode As New DataSet
                cekKode = AmbilDataset("Cek", "SELECT Id FROM TbPetugas WHERE kodepetugas = '" & kodePetugas & "'", FConstr)

                If cekKode.Tables("Cek").Rows.Count > 0 Then
                    Mycommand(FConstr, "DELETE FROM TbPetugas WHERE KodePetugas = '" & kodePetugas & "'")

                    lblOutput.Text = "<div class='alert alert-success'><strong>Hapus Berhasil:</strong><br/>" &
                                    "Kode Petugas: " & kodePetugas & " telah dihapus dari database.</div>"

                    ClearForm()
                    ReportLoad()
                Else
                    lblOutput.Text = "<div class='alert alert-warning'><strong>Hapus Gagal:</strong><br/>" &
                                    "Kode Petugas: " & kodePetugas & " tidak ditemukan!</div>"
                End If
            Catch ex As Exception
                lblOutput.Text = "<div class='alert alert-danger'><strong>Error saat menghapus data: " & ex.Message & "</div>"
            End Try
        End If
    End Sub
End Class