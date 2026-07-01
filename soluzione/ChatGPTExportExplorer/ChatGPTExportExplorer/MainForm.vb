Option Strict On
Option Explicit On

Imports ChatGPTExportExplorer.Core.Core
Imports ChatGPTExportExplorer.Core.Core.Models
Imports ChatGPTExportExplorer.Core.Core.Services
Imports ChatGPTExportExplorer.Core.Core.Database
Imports ChatGPTExportExplorer.Core.Core.Utils

Imports System.IO

Public Class MainForm
    Implements IProgressReporter
    'Private _assetMap As Dictionary(Of String, JsonImporter.AssetMapEntry)
    Private _assetMap As Dictionary(Of String, AssetMapEntry)
    Private _conversations As List(Of Conversation)
    Private _dbManager As DatabaseManager   ' aggiunto da me OK
    Private ReadOnly _importer As New JsonImporter()
    Private ReadOnly _scanner As New ExportScanner()
    Private ReadOnly _recover As New AssetRecover()
    Private PassFilter As Integer = 0

    Private Enum FileFilter
        All
        Images
        Documents
        Audio
        Video
        Archives
    End Enum

    Private Sub InitFilters()

        cmbFilter.Items.Add("All")
        cmbFilter.Items.Add("Images")
        cmbFilter.Items.Add("Documents")
        cmbFilter.Items.Add("Audio")
        cmbFilter.Items.Add("Video")
        cmbFilter.Items.Add("Archives")

        cmbFilter.SelectedIndex = 0

    End Sub


    Public Sub Report(percent As Integer, message As String) Implements IProgressReporter.Report

        If InvokeRequired Then
            Invoke(Sub() UpdateProgress(percent, message))
        Else
            UpdateProgress(percent, message)
        End If
    End Sub

    Private Sub UpdateProgress(percent As Integer, message As String)

        ProgressBar.Value = Math.Max(0, Math.Min(100, percent))
        lblStatus.Text = message

    End Sub


    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'txtFolder.Text = "C:\Users\Rino\Desktop\Test"
        lvResults.View = View.Details
        lvResults.FullRowSelect = True

        lvResults.Columns.Add("File", 250)
        lvResults.Columns.Add("Type", 100)
        lvResults.Columns.Add("Original", 250)
        lvResults.Columns.Add("Status", 100)
        lvResults.Columns.Add("Path", 300)

        ProgressBar.Value = 0
        lblStatus.Text = "Pronto"

        InitFilters()

        'Dim item As New ListViewItem(Asset.FileName)

        'item.Tag = Asset

    End Sub

    ' =========================
    ' BROWSE FOLDER
    ' =========================

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click

        Using fbd As New FolderBrowserDialog()

            If fbd.ShowDialog() = DialogResult.OK Then
                txtFolder.Text = fbd.SelectedPath
            End If

        End Using

    End Sub

    ' =========================
    ' ANALYZE
    ' =========================

    ' Private Sub btnAnalyze_Click(sender As Object, e As EventArgs) Handles btnAnalyze.Click
    '    If String.IsNullOrWhiteSpace(txtFolder.Text) Then
    '        MessageBox.Show("Seleziona una cartella export.")
    '        Return
    '    End If

    '    lvResults.Items.Clear()
    '    ProgressBar.Value = 0
    '    lblStatus.Text = "Analisi in corso..."

    '    Dim folder = txtFolder.Text

    '    ' STEP 1 - Asset map
    '    lblStatus.Text = "Caricamento mapping..."
    '    _assetMap = _importer.LoadAssetMap(folder)

    '    ' STEP 2 - Scan conversations
    '    lblStatus.Text = "Parsing conversazioni..."
    '    _conversations = _scanner.Scan(folder, _assetMap)

    '    ' STEP 3 - Recover files
    '    lblStatus.Text = "Recupero file..."
    '    Dim result = _recover.Recover(folder, _assetMap)

    '    ' STEP 4 - Fill UI
    '    FillListView()

    '    ProgressBar.Value = 100
    '    lblStatus.Text = $"Completato: {result.Recovered} file recuperati"

    'End Sub
    Private Async Sub btnAnalyze_Click(sender As Object, e As EventArgs) Handles btnAnalyze.Click

        If String.IsNullOrWhiteSpace(txtFolder.Text) Then
            MessageBox.Show("Seleziona una cartella export.")
            Return
        End If

        lvResults.Items.Clear()
        ProgressBar.Value = 0
        lblStatus.Text = "Avvio..."

        Dim folder = txtFolder.Text
        _dbManager = New DatabaseManager(folder)




        ' =========================
        ' STEP 1 - ASSET MAP
        ' =========================
        lblStatus.Text = "Caricamento mapping..."

        _assetMap = Await Task.Run(Function()
                                       Return _importer.LoadAssetMap(folder)
                                   End Function)

        ' =========================
        ' STEP 2 - SCAN CONVERSAZIONI
        ' =========================
        lblStatus.Text = "Parsing conversazioni..."

        _conversations = Await Task.Run(Function()
                                            Return _scanner.Scan(folder, _assetMap)
                                        End Function)

        ' =========================
        ' STEP 3 - RECOVER FILES (🔥 CON PROGRESS)
        ' =========================
        lblStatus.Text = "Recupero file..."

        Dim result = Await Task.Run(Function()

                                        Return _recover.Recover(folder, _assetMap, Me)

                                    End Function)

        ' =========================
        ' STEP 4 - UI UPDATE
        ' =========================
        FillListView()

        ProgressBar.Value = 100
        lblStatus.Text = $"Completato: {result.Recovered} file recuperati"

    End Sub
    ' =========================
    ' UI POPULATION
    ' =========================

    Private Sub FillListView()

        For Each conv In _conversations

            For Each msg In conv.Messages

                For Each asset In msg.Assets

                    Dim item As New ListViewItem(asset.FileName)

                    item.SubItems.Add(asset.Type.ToString())
                    item.SubItems.Add(asset.OriginalFileName)
                    item.SubItems.Add(If(asset.IsRecovered, "OK", "Pending"))
                    item.SubItems.Add(asset.FullPath)

                    lvResults.Items.Add(item)

                Next

            Next

        Next

    End Sub

    Private Sub ApplyFilter()

        Dim filter = cmbFilter.SelectedItem.ToString()

        lvResults.Items.Clear()

        For Each conv In _conversations

            For Each msg In conv.Messages

                For Each asset In msg.Assets

                    If Not MatchesFilter(asset, filter) Then Continue For

                    Dim item As New ListViewItem(asset.FileName)

                    item.SubItems.Add(asset.Type.ToString())
                    item.SubItems.Add(asset.OriginalFileName)
                    item.SubItems.Add(If(asset.IsRecovered, "OK", "Pending"))
                    item.SubItems.Add(asset.FullPath)

                    item.Tag = asset

                    lvResults.Items.Add(item)

                Next

            Next

        Next

    End Sub
    Private Function MatchesFilter(asset As Asset, filter As String) As Boolean

        Select Case filter

            Case "All"
                Return True

            Case "Images"
                Return asset.Type = AssetType.Image

            Case "Documents"
                Return asset.Type = AssetType.Document

            Case "Audio"
                Return asset.Type = AssetType.Audio

            Case "Video"
                Return asset.Type = AssetType.Video

            Case "Archives"
                Return asset.Type = AssetType.Archive

        End Select

        Return True

    End Function
    Private Sub lvResults_SelectedIndexChanged(sender As Object, e As EventArgs)

        If lvResults.SelectedItems.Count = 0 Then Return

        Dim asset = TryCast(lvResults.SelectedItems(0).Tag, Asset)

        If asset Is Nothing Then Return

        ShowPreview(asset)

    End Sub
    Private Sub ShowPreview(asset As Asset)

        Try

            If asset.Type = AssetType.Image AndAlso System.IO.File.Exists(asset.FullPath) Then

                picPreview.Image = Image.FromFile(asset.FullPath)
                picPreview.SizeMode = PictureBoxSizeMode.Zoom

            Else

                picPreview.Image = Nothing

            End If

        Catch
            picPreview.Image = Nothing
        End Try

    End Sub
    Private Sub lvResults_DoubleClick(sender As Object, e As EventArgs)

        If lvResults.SelectedItems.Count = 0 Then Return

        Dim asset = TryCast(lvResults.SelectedItems(0).Tag, Asset)

        If asset Is Nothing Then Return

        If IO.File.Exists(asset.FullPath) Then
            Process.Start(New ProcessStartInfo(asset.FullPath) With {.UseShellExecute = True})
        End If

    End Sub

    Private Sub cmbFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilter.SelectedIndexChanged
        PassFilter += 1
        If PassFilter > 1 Then
            ApplyFilter()
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click

        Dim engine As New SearchEngine(_dbManager)

        Dim results = engine.Search(txtSearch.Text)

        lvSearch.Items.Clear()

        For Each r In results

            Dim item As New ListViewItem(r.Snippet)

            item.SubItems.Add(r.ConversationId)

            lvSearch.Items.Add(item)

        Next

    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged

    End Sub

    Private Sub txtFolder_TextChanged(sender As Object, e As EventArgs) Handles txtFolder.TextChanged
        'If txtFolder.Text.Length > 0 Then
        '    Dim exportFolder = txtFolder.Text
        '    _dbManager = New DatabaseManager(exportFolder)
        'End If
    End Sub
End Class
