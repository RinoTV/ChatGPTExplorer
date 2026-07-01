<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        txtFolder = New TextBox()
        btnBrowse = New Button()
        btnAnalyze = New Button()
        ProgressBar = New ProgressBar()
        lblStatus = New Label()
        cmbFilter = New ComboBox()
        SplitContainer1 = New SplitContainer()
        lvResults = New ListView()
        File = New ColumnHeader()
        Tipo = New ColumnHeader()
        Nome_originale = New ColumnHeader()
        Stato = New ColumnHeader()
        Percorso = New ColumnHeader()
        picPreview = New PictureBox()
        txtSearch = New TextBox()
        btnSearch = New Button()
        lvSearch = New ListView()
        CType(SplitContainer1, ComponentModel.ISupportInitialize).BeginInit()
        SplitContainer1.Panel1.SuspendLayout()
        SplitContainer1.Panel2.SuspendLayout()
        SplitContainer1.SuspendLayout()
        CType(picPreview, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtFolder
        ' 
        txtFolder.Location = New Point(97, 42)
        txtFolder.Name = "txtFolder"
        txtFolder.Size = New Size(354, 27)
        txtFolder.TabIndex = 0
        txtFolder.Text = "D:\ExportChatGPT"
        ' 
        ' btnBrowse
        ' 
        btnBrowse.Location = New Point(-3, 42)
        btnBrowse.Name = "btnBrowse"
        btnBrowse.Size = New Size(94, 29)
        btnBrowse.TabIndex = 1
        btnBrowse.Text = "btnBrowse"
        btnBrowse.UseVisualStyleBackColor = True
        ' 
        ' btnAnalyze
        ' 
        btnAnalyze.Location = New Point(457, 40)
        btnAnalyze.Name = "btnAnalyze"
        btnAnalyze.Size = New Size(94, 29)
        btnAnalyze.TabIndex = 2
        btnAnalyze.Text = "btnAnalyze"
        btnAnalyze.UseVisualStyleBackColor = True
        ' 
        ' ProgressBar
        ' 
        ProgressBar.Location = New Point(77, 91)
        ProgressBar.Name = "ProgressBar"
        ProgressBar.Size = New Size(971, 30)
        ProgressBar.TabIndex = 3
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(77, 135)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(66, 20)
        lblStatus.TabIndex = 4
        lblStatus.Text = "lblStatus"
        ' 
        ' cmbFilter
        ' 
        cmbFilter.FormattingEnabled = True
        cmbFilter.Location = New Point(254, 8)
        cmbFilter.Name = "cmbFilter"
        cmbFilter.Size = New Size(177, 28)
        cmbFilter.TabIndex = 7
        ' 
        ' SplitContainer1
        ' 
        SplitContainer1.Location = New Point(63, 159)
        SplitContainer1.Name = "SplitContainer1"
        ' 
        ' SplitContainer1.Panel1
        ' 
        SplitContainer1.Panel1.Controls.Add(lvResults)
        ' 
        ' SplitContainer1.Panel2
        ' 
        SplitContainer1.Panel2.Controls.Add(picPreview)
        SplitContainer1.Size = New Size(989, 348)
        SplitContainer1.SplitterDistance = 329
        SplitContainer1.TabIndex = 8
        ' 
        ' lvResults
        ' 
        lvResults.Columns.AddRange(New ColumnHeader() {File, Tipo, Nome_originale, Stato, Percorso})
        lvResults.Location = New Point(-9, 28)
        lvResults.Name = "lvResults"
        lvResults.Size = New Size(347, 293)
        lvResults.TabIndex = 6
        lvResults.UseCompatibleStateImageBehavior = False
        ' 
        ' picPreview
        ' 
        picPreview.Location = New Point(3, 3)
        picPreview.Name = "picPreview"
        picPreview.Size = New Size(535, 318)
        picPreview.TabIndex = 7
        picPreview.TabStop = False
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(678, 14)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(174, 27)
        txtSearch.TabIndex = 9
        txtSearch.Text = "txtSearch"
        ' 
        ' btnSearch
        ' 
        btnSearch.Location = New Point(890, 12)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(87, 32)
        btnSearch.TabIndex = 10
        btnSearch.Text = "btnSearch"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' lvSearch
        ' 
        lvSearch.Location = New Point(1069, 159)
        lvSearch.Name = "lvSearch"
        lvSearch.Size = New Size(248, 348)
        lvSearch.TabIndex = 11
        lvSearch.UseCompatibleStateImageBehavior = False
        ' 
        ' MainForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1343, 530)
        Controls.Add(lvSearch)
        Controls.Add(btnSearch)
        Controls.Add(txtSearch)
        Controls.Add(SplitContainer1)
        Controls.Add(cmbFilter)
        Controls.Add(lblStatus)
        Controls.Add(ProgressBar)
        Controls.Add(btnAnalyze)
        Controls.Add(btnBrowse)
        Controls.Add(txtFolder)
        Name = "MainForm"
        Text = "Form1"
        SplitContainer1.Panel1.ResumeLayout(False)
        SplitContainer1.Panel2.ResumeLayout(False)
        CType(SplitContainer1, ComponentModel.ISupportInitialize).EndInit()
        SplitContainer1.ResumeLayout(False)
        CType(picPreview, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtFolder As TextBox
    Friend WithEvents btnBrowse As Button
    Friend WithEvents btnAnalyze As Button
    Friend WithEvents ProgressBar As ProgressBar
    Friend WithEvents lblStatus As Label
    Friend WithEvents cmbFilter As ComboBox
    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents lvSearch As ListView
    Friend WithEvents lvResults As ListView
    Friend WithEvents File As ColumnHeader
    Friend WithEvents Tipo As ColumnHeader
    Friend WithEvents Nome_originale As ColumnHeader
    Friend WithEvents Stato As ColumnHeader
    Friend WithEvents Percorso As ColumnHeader
    Friend WithEvents picPreview As PictureBox

End Class
