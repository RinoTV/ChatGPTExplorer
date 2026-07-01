Option Strict On
Option Explicit On

Imports System.IO
Imports System.Text.Json
Imports ChatGPTExportExplorer.Core.Core.Models

Namespace Core.Services

    Public Class JsonImporter

        ''Public Class AssetMapEntry

        'Public Property FileId As String
        '    Public Property OriginalName As String
        '    Public Property MimeType As String
        'End Class

        Public Function LoadAssetMap(exportFolder As String) As Dictionary(Of String, AssetMapEntry)
            Dim result As New Dictionary(Of String, AssetMapEntry)()

            Dim path1 = Path.Combine(exportFolder, "conversation_asset_file_names.json")
            Dim path2 = Path.Combine(exportFolder, "library_files.json")

            If File.Exists(path1) Then
                ParseConversationAssets(path1, result)
            End If

            If File.Exists(path2) Then
                ParseLibraryFiles(path2, result)
            End If

            Return result

        End Function

        ' =========================
        ' CONVERSATION ASSETS
        ' =========================

        Private Sub ParseConversationAssets(path As String,
                                           map As Dictionary(Of String, AssetMapEntry))

            Dim json = File.ReadAllText(path)

            Using doc = JsonDocument.Parse(json)

                For Each el In doc.RootElement.EnumerateObject()

                    Dim fileId = el.Name
                    Dim value = el.Value

                    Dim entry As New AssetMapEntry With {
                        .FileId = fileId,
                        .OriginalName = GetString(value, "name"),
                        .MimeType = GetString(value, "mime_type")
                    }

                    If Not map.ContainsKey(fileId) Then
                        map.Add(fileId, entry)
                    End If

                Next

            End Using

        End Sub

        ' =========================
        ' LIBRARY FILES
        ' =========================

        Private Sub ParseLibraryFiles(path As String,
                                     map As Dictionary(Of String, AssetMapEntry))

            Dim json = File.ReadAllText(path)

            Using doc = JsonDocument.Parse(json)

                For Each el In doc.RootElement.EnumerateArray()

                    Dim fileId = GetString(el, "id")

                    Dim entry As New AssetMapEntry With {
                        .FileId = fileId,
                        .OriginalName = GetString(el, "name"),
                        .MimeType = GetString(el, "mime_type")
                    }

                    If Not map.ContainsKey(fileId) Then
                        map.Add(fileId, entry)
                    End If

                Next

            End Using

        End Sub

        ' =========================
        ' HELPERS
        ' =========================

        '''Private Function GetString(element As JsonElement, prop As String) As String

        '''    If element.ValueKind = JsonValueKind.Object AndAlso element.TryGetProperty(prop, Nothing) Then
        '''        'Dim aa = element.GetProperty(prop)
        '''        'Return ""
        '''        Return element.GetProperty(prop).GetString()
        '''    End If

        '''    Return String.Empty

        '''End Function
        'Private Function GetString(element As JsonElement, prop As String) As String

        '    Dim value As JsonElement
        '    Debug.WriteLine(element.ValueKind)
        '    If Not element.TryGetProperty(prop, value) Then
        '        Return String.Empty
        '    End If

        '    Select Case value.ValueKind

        '        Case JsonValueKind.String
        '            Return value.GetString()

        '        Case JsonValueKind.Number
        '            Return value.ToString()

        '        Case JsonValueKind.True
        '            Return "true"

        '        Case JsonValueKind.False
        '            Return "false"

        '        Case JsonValueKind.Null
        '            Return String.Empty

        '        Case Else
        '            ' Object o Array
        '            Return value.GetRawText()

        '    End Select

        'End Function

        Private Function GetString(element As JsonElement, prop As String) As String

            Debug.WriteLine($"ValueKind = {element.ValueKind}")

            If element.ValueKind <> JsonValueKind.Object Then
                Return String.Empty
            End If

            Dim value As JsonElement

            If Not element.TryGetProperty(prop, value) Then
                Return String.Empty
            End If

            If value.ValueKind = JsonValueKind.String Then
                Return value.GetString()
            End If

            Return value.ToString()

        End Function
    End Class

End Namespace
