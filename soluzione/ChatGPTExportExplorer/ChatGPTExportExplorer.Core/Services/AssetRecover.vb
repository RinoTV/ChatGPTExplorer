Option Strict On
Option Explicit On

Imports System.IO
Imports System.Security.Cryptography
Imports ChatGPTExportExplorer.Core.Core.Utils
Imports ChatGPTExportExplorer.Core.Core.Models
Imports ChatGPTExportExplorer.Core.Core.Services


Namespace Core.Services

    Public Class AssetRecover

        Public Class RecoverResult
            Public Property TotalFiles As Integer
            Public Property Recovered As Integer
            Public Property Failed As Integer
        End Class

        'Public Function Recover(exportFolder As String,
        '                        assetMap As Dictionary(Of String, JsonImporter.AssetMapEntry)
        '                        ) As RecoverResult
        Public Function Recover(exportFolder As String,
                        assetMap As Dictionary(Of String, ChatGPTExportExplorer.Core.Core.Models.AssetMapEntry),
                        Optional reporter As IProgressReporter = Nothing
                        ) As RecoverResult
            Dim result As New RecoverResult()

            Dim outputRoot = Path.Combine(exportFolder, "Recovered")

            'Dim files = Directory.GetFiles(exportFolder, "*.dat", SearchOption.AllDirectories)

            'For Each file In files

            '    Try

            '        result.TotalFiles += 1

            '        Dim detection = SignatureDetector.Detect(file)

            '        Dim targetFolder = GetFolder(outputRoot, detection.AssetType)

            '        Dim originalName = GetOriginalName(file, assetMap)

            '        Dim finalName = BuildFileName(originalName, file, detection)

            '        Dim finalPath = GetUniquePath(Path.Combine(targetFolder, finalName))

            '        file.Copy(file, finalPath, False)

            '        Dim sha = ComputeSha256(file)

            '        result.Recovered += 1

            '    Catch
            '        result.Failed += 1
            '    End Try

            'Next

            Dim files = Directory.GetFiles(exportFolder, "*.dat", SearchOption.AllDirectories)
            Dim total = files.Length

            For i = 0 To total - 1

                Dim file = files(i)

                Try

                    Dim detection = SignatureDetector.Detect(file)

                    Dim targetFolder = GetFolder(outputRoot, detection.AssetType)

                    Dim originalName = GetOriginalName(file, assetMap)

                    Dim finalName = BuildFileName(originalName, file, detection)

                    Dim finalPath = GetUniquePath(Path.Combine(targetFolder, finalName))

                    System.IO.File.Copy(file, finalPath, False)

                    Dim sha = ComputeSha256(file)

                    result.Recovered += 1

                Catch
                    result.Failed += 1
                End Try

                ' 🔥 PROGRESS LIVE
                If reporter IsNot Nothing Then
                    Dim percent = CInt(((i + 1) / total) * 100)
                    reporter.Report(percent, $"Elaborazione file {i + 1}/{total}")
                End If

            Next
            Return result

        End Function

        ' =========================
        ' CARTELLE
        ' =========================

        Private Function GetFolder(root As String, type As AssetType) As String

            Dim folder As String

            Select Case type

                Case AssetType.Image
                    folder = "Images"

                Case AssetType.Document
                    folder = "Documents"

                Case AssetType.Audio
                    folder = "Audio"

                Case AssetType.Video
                    folder = "Video"

                Case AssetType.Archive
                    folder = "Archives"

                Case Else
                    folder = "Other"

            End Select

            Dim full = Path.Combine(root, folder)

            If Not Directory.Exists(full) Then
                Directory.CreateDirectory(full)
            End If

            Return full

        End Function

        ' =========================
        ' NOME FILE
        ' =========================

        Private Function GetOriginalName(file As String,
                                         assetMap As Dictionary(Of String, ChatGPTExportExplorer.Core.Core.Models.AssetMapEntry)) As String

            Dim key = Path.GetFileName(file)

            If assetMap IsNot Nothing AndAlso assetMap.ContainsKey(key) Then
                Dim entry = assetMap(key)

                If Not String.IsNullOrWhiteSpace(entry.OriginalName) Then
                    Return entry.OriginalName
                End If
            End If

            Return key

        End Function

        Private Function BuildFileName(originalName As String,
                                       filePath As String,
                                       detection As SignatureDetector.DetectionResult) As String

            Dim name = Path.GetFileNameWithoutExtension(originalName)

            If String.IsNullOrWhiteSpace(name) Then
                name = Path.GetFileNameWithoutExtension(filePath)
            End If

            Return name & detection.Extension

        End Function

        ' =========================
        ' DUPLICATI
        ' =========================

        Private Function GetUniquePath(path As String) As String

            If Not File.Exists(path) Then Return path

            Dim dir = System.IO.Path.GetDirectoryName(path)
            Dim name = System.IO.Path.GetFileNameWithoutExtension(path)
            Dim ext = System.IO.Path.GetExtension(path)

            Dim i As Integer = 1

            While True

                Dim test = System.IO.Path.Combine(dir, $"{name} ({i}){ext}")

                If Not File.Exists(test) Then
                    Return test
                End If

                i += 1

            End While

        End Function

        ' =========================
        ' HASH
        ' =========================

        Private Function ComputeSha256(filePath As String) As String

            Using sha As SHA256 = SHA256.Create()
                Using fs As FileStream = File.OpenRead(filePath)
                    Dim hash = sha.ComputeHash(fs)
                    Return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant()
                End Using
            End Using

        End Function

    End Class

End Namespace
