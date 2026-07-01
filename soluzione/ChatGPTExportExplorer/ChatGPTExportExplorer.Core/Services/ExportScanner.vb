Option Strict On
Option Explicit On

Imports System.IO
Imports System.Text.Json
Imports ChatGPTExportExplorer.Core.Core.Models
Imports ChatGPTExportExplorer.Core.Core.Utils
Imports ChatGPTExportExplorer.Core.Core.Services

Namespace Core.Services

    Public Class ExportScanner

        Public Function Scan(exportFolder As String,
                             Optional assetMap As Dictionary(Of String, ChatGPTExportExplorer.Core.Core.Models.AssetMapEntry) = Nothing
                             ) As List(Of Conversation)

            Dim conversations As New List(Of Conversation)

            Dim files = Directory.GetFiles(exportFolder, "conversations-*.json")

            For Each file In files

                Dim parsed = ParseConversationFile(file, assetMap)
                conversations.AddRange(parsed)

            Next

            Return conversations

        End Function

        ' =========================
        ' PARSING FILE JSON
        ' =========================

        Private Function ParseConversationFile(path As String,
                                               assetMap As Dictionary(Of String, ChatGPTExportExplorer.Core.Core.Models.AssetMapEntry)
                                               ) As List(Of Conversation)

            Dim result As New List(Of Conversation)

            Using fs As FileStream = File.OpenRead(path)
                Using doc As JsonDocument = JsonDocument.Parse(fs)

                    If doc.RootElement.ValueKind = JsonValueKind.Array Then

                        For Each convElement In doc.RootElement.EnumerateArray()
                            Dim conv = ParseConversation(convElement, assetMap)
                            If conv IsNot Nothing Then result.Add(conv)
                        Next

                    End If

                End Using
            End Using

            Return result

        End Function

        ' =========================
        ' CONVERSATION PARSER
        ' =========================

        Private Function ParseConversation(el As JsonElement,
                                           assetMap As Dictionary(Of String, ChatGPTExportExplorer.Core.Core.Models.AssetMapEntry)
                                           ) As Conversation

            Dim conv As New Conversation()

            conv.Id = GetString(el, "id")
            conv.Title = GetString(el, "title")

            conv.CreatedAt = GetDate(el, "created_at")
            conv.UpdatedAt = GetDate(el, "updated_at")

            conv.Messages = New List(Of Message)()

            Dim mapping As JsonElement

            If el.TryGetProperty("mapping", mapping) Then

                For Each node In mapping.EnumerateObject()

                    Dim messageNode = node.Value

                    Dim message = ParseMessageNode(messageNode, conv.Id, assetMap)

                    If message IsNot Nothing Then
                        conv.Messages.Add(message)
                    End If

                Next

            End If

            Return conv

        End Function

        ' =========================
        ' MESSAGE PARSER
        ' =========================

        Private Function ParseMessageNode(node As JsonElement,
                                          conversationId As String,
                                          assetMap As Dictionary(Of String, ChatGPTExportExplorer.Core.Core.Models.AssetMapEntry)
                                          ) As Message

            Dim msgElement As JsonElement

            If Not node.TryGetProperty("message", msgElement) Then
                Return Nothing
            End If

            Dim msg As New Message()

            msg.Id = GetString(msgElement, "id")
            msg.Role = ParseRole(msgElement)
            msg.Content = GetContent(msgElement)
            msg.CreatedAt = GetDate(msgElement, "create_time")

            msg.Assets = ExtractAssets(msgElement, conversationId, msg.Id, assetMap)

            Return msg

        End Function

        ' =========================
        ' CONTENT EXTRACTION
        ' =========================

        Private Function GetContent(el As JsonElement) As String

            Dim content As JsonElement

            If el.TryGetProperty("content", content) Then

                Dim parts As New List(Of String)

                Dim partsEl As JsonElement

                If content.TryGetProperty("parts", partsEl) Then

                    For Each p In partsEl.EnumerateArray()
                        parts.Add(p.GetString())
                    Next

                End If

                Return String.Join(Environment.NewLine, parts)

            End If

            Return String.Empty

        End Function

        ' =========================
        ' ASSETS EXTRACTION
        ' =========================

        Private Function ExtractAssets(msg As JsonElement,
                                       conversationId As String,
                                       messageId As String,
                                       assetMap As Dictionary(Of String, ChatGPTExportExplorer.Core.Core.Models.AssetMapEntry)
                                       ) As List(Of Asset)

            Dim assets As New List(Of Asset)

            Dim content As JsonElement

            If Not msg.TryGetProperty("content", content) Then
                Return assets
            End If

            Dim parts As JsonElement

            If Not content.TryGetProperty("parts", parts) Then
                Return assets
            End If

            For Each p In parts.EnumerateArray()

                Dim text = p.GetString()

                If String.IsNullOrWhiteSpace(text) Then Continue For

                ' 🔥 Heuristica: identificazione file reference
                If text.Contains("file-") OrElse text.Contains(".dat") Then

                    Dim asset As New Asset()

                    asset.Id = text
                    asset.FileName = text
                    asset.ConversationId = conversationId
                    asset.MessageId = messageId
                    asset.IsRecovered = False

                    If assetMap IsNot Nothing AndAlso assetMap.ContainsKey(text) Then

                        Dim map = assetMap(text)

                        asset.OriginalFileName = map.OriginalName
                        asset.MimeType = map.MimeType

                    End If

                    assets.Add(asset)

                End If

            Next

            Return assets

        End Function

        ' =========================
        ' ROLE PARSER
        ' =========================

        Private Function ParseRole(el As JsonElement) As MessageRole

            Dim role As String = GetString(el, "role")

            Select Case role.ToLowerInvariant()
                Case "user" : Return MessageRole.User
                Case "assistant" : Return MessageRole.Assistant
                Case "system" : Return MessageRole.System
                Case Else : Return MessageRole.Unknown
            End Select

        End Function

        ' =========================
        ' HELPERS
        ' =========================

        Private Function GetString(el As JsonElement, prop As String) As String

            Dim v As JsonElement

            If el.TryGetProperty(prop, v) Then
                Return v.GetString()
            End If

            Return String.Empty

        End Function

        Private Function GetDate(el As JsonElement, prop As String) As DateTime?

            Dim v As JsonElement

            If el.TryGetProperty(prop, v) Then

                Dim d As Double

                If Double.TryParse(v.ToString(), d) Then
                    Return DateTimeOffset.FromUnixTimeSeconds(CLng(d)).DateTime
                End If

            End If

            Return Nothing

        End Function

    End Class

End Namespace
