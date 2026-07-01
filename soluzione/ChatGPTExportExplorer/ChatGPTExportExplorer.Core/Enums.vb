Option Strict On
Option Explicit On

Namespace Core

    Public Enum AssetType
        Unknown = 0
        Image
        Document
        Audio
        Video
        Archive
        Code
        Database
        Text
        Other
    End Enum

    Public Enum MessageRole
        Unknown = 0
        User
        Assistant
        System
    End Enum

End Namespace
