Option Strict On
Option Explicit On

Imports System.IO
Imports ChatGPTExportExplorer.Core.Core.Models

Namespace Core.Utils

    Public Class SignatureDetector

        Public Class DetectionResult
            Public Property AssetType As AssetType
            Public Property Extension As String
            Public Property MimeType As String
        End Class

        Public Shared Function Detect(filePath As String) As DetectionResult

            Dim header(511) As Byte

            Using fs As New FileStream(filePath, FileMode.Open, FileAccess.Read)
                Dim read = fs.Read(header, 0, header.Length)
                If read = 0 Then
                    Return Unknown()
                End If
            End Using

            ' =========================
            ' IMMAGINI
            ' =========================

            ' PNG
            If Match(header, {&H89, &H50, &H4E, &H47}) Then
                Return New DetectionResult With {
                    .AssetType = AssetType.Image,
                    .Extension = ".png",
                    .MimeType = "image/png"
                }
            End If

            ' JPG / JPEG
            If header(0) = &HFF AndAlso header(1) = &HD8 Then
                Return New DetectionResult With {
                    .AssetType = AssetType.Image,
                    .Extension = ".jpg",
                    .MimeType = "image/jpeg"
                }
            End If

            ' GIF
            If Match(header, Text("GIF8")) Then
                Return Image(".gif", "image/gif")
            End If

            ' BMP
            If header(0) = &H42 AndAlso header(1) = &H4D Then
                Return Image(".bmp", "image/bmp")
            End If

            ' WEBP
            If Match(header, Text("RIFF")) AndAlso Match(header, Text("WEBP"), 8) Then
                Return Image(".webp", "image/webp")
            End If

            ' TIFF
            If Match(header, {&H49, &H49, &H2A, &H0}) OrElse Match(header, {&H4D, &H4D, &H0, &H2A}) Then
                Return Image(".tiff", "image/tiff")
            End If

            ' =========================
            ' PDF
            ' =========================

            If Match(header, Text("%PDF")) Then
                Return New DetectionResult With {
                    .AssetType = AssetType.Document,
                    .Extension = ".pdf",
                    .MimeType = "application/pdf"
                }
            End If

            ' =========================
            ' ARCHIVI
            ' =========================

            ' ZIP / DOCX / XLSX / PPTX
            If header(0) = &H50 AndAlso header(1) = &H4B Then
                Return New DetectionResult With {
                    .AssetType = AssetType.Archive,
                    .Extension = ".zip",
                    .MimeType = "application/zip"
                }
            End If

            ' RAR
            If Match(header, {&H52, &H61, &H72, &H21}) Then
                Return New DetectionResult With {
                    .AssetType = AssetType.Archive,
                    .Extension = ".rar",
                    .MimeType = "application/x-rar-compressed"
                }
            End If

            ' 7Z
            If Match(header, {&H37, &H7A, &HBC, &HAF, &H27, &H1C}) Then
                Return New DetectionResult With {
                    .AssetType = AssetType.Archive,
                    .Extension = ".7z",
                    .MimeType = "application/x-7z-compressed"
                }
            End If

            ' =========================
            ' AUDIO
            ' =========================

            If Match(header, Text("ID3")) Then
                Return Audio(".mp3", "audio/mpeg")
            End If

            If Match(header, {&H52, &H49, &H46, &H46}) AndAlso Match(header, Text("WAVE"), 8) Then
                Return Audio(".wav", "audio/wav")
            End If

            ' =========================
            ' VIDEO
            ' =========================

            ' MP4
            If Match(header, {&H66, &H74, &H79, &H70}, 4) Then
                Return New DetectionResult With {
                    .AssetType = AssetType.Video,
                    .Extension = ".mp4",
                    .MimeType = "video/mp4"
                }
            End If

            ' =========================
            ' DEFAULT
            ' =========================

            Return Unknown()

        End Function

        ' =========================
        ' HELPERS
        ' =========================

        Private Shared Function Match(buffer As Byte(), pattern As Byte(), Optional offset As Integer = 0) As Boolean

            If buffer.Length < pattern.Length + offset Then Return False

            For i = 0 To pattern.Length - 1
                If buffer(i + offset) <> pattern(i) Then Return False
            Next

            Return True

        End Function

        Private Shared Function Text(s As String) As Byte()
            Return System.Text.Encoding.ASCII.GetBytes(s)
        End Function

        Private Shared Function Image(ext As String, mime As String) As DetectionResult
            Return New DetectionResult With {
                .AssetType = AssetType.Image,
                .Extension = ext,
                .MimeType = mime
            }
        End Function

        Private Shared Function Audio(ext As String, mime As String) As DetectionResult
            Return New DetectionResult With {
                .AssetType = AssetType.Audio,
                .Extension = ext,
                .MimeType = mime
            }
        End Function

        Private Shared Function Unknown() As DetectionResult
            Return New DetectionResult With {
                .AssetType = AssetType.Unknown,
                .Extension = ".bin",
                .MimeType = "application/octet-stream"
            }
        End Function

    End Class

End Namespace