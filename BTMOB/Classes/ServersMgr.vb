Imports Microsoft.Win32

Module ServersMgr



    Private Sub SaveServerData(ipAddress As String, fieldName As String, value As String)
        Try
            Dim encryptedValue = MyCrypter.Encrypt(value, EncryptionPassword)
            Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(RegistryPath & "\" & ipAddress)
                key.SetValue(fieldName, encryptedValue, RegistryValueKind.String)
            End Using
        Catch ex As Exception
            MsgBox("SaveServerData: " & ex.Message)
        End Try
    End Sub

    Private Function GetServerData(ipAddress As String, fieldName As String) As String
        Try
            Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(RegistryPath & "\" & ipAddress)
                If key Is Nothing Then Return Nothing
                Dim encryptedValue As String = TryCast(key.GetValue(fieldName), String)
                If String.IsNullOrEmpty(encryptedValue) Then Return ""
                Return MyCrypter.Decrypt(encryptedValue, EncryptionPassword)
            End Using
        Catch ex As Exception
            MsgBox("GetServerData: " & ex.Message)
            Return ""
        End Try
    End Function


    Public Sub SaveServerPin(ipAddress As String, pinKey As String)
        SaveServerData(ipAddress, "Pin", pinKey)
    End Sub

    Public Function GetServerPin(ipAddress As String) As String
        Return GetServerData(ipAddress, "Pin")
    End Function

    Public Sub SaveServerNextKey(ipAddress As String, nextKey As String)
        SaveServerData(ipAddress, "NextKey", nextKey)
    End Sub

    Public Function GetServerNextKey(ipAddress As String) As String
        Return GetServerData(ipAddress, "NextKey")
    End Function

    Public Sub SaveServerIDF(ipAddress As String, idf As String)
        SaveServerData(ipAddress, "Midf", idf)
    End Sub

    Public Function GetServerIDF(ipAddress As String) As String
        Return GetServerData(ipAddress, "Midf")
    End Function

    Public Sub DeleteServer(ipAddress As String)
        Try
            Registry.CurrentUser.DeleteSubKeyTree(RegistryPath & "\" & ipAddress, False)
        Catch ex As Exception
            MsgBox("DeleteServer: " & ex.Message)
        End Try
    End Sub

    Public Function GetServerBlockedMap(serverIpAddress As String) As Dictionary(Of String, String)
        Dim raw = GetServerData(serverIpAddress, BLOCKED_FIELD)
        Return DeserializeBlocked(raw)
    End Function

    Public Sub SaveServerBlockedMap(serverIpAddress As String,
                                blocked As Dictionary(Of String, String))
        Dim raw = SerializeBlocked(blocked)
        SaveServerData(serverIpAddress, BLOCKED_FIELD, raw)
    End Sub
    ' Add or update a permanent block: clientIp -> mobid
    Public Sub AddServerBlockedClient(serverIpAddress As String,
                                  clientIp As String,
                                  mobid As String)
        If String.IsNullOrWhiteSpace(clientIp) OrElse String.IsNullOrWhiteSpace(mobid) Then Exit Sub

        Dim blocked = GetServerBlockedMap(serverIpAddress)
        blocked(clientIp) = mobid
        SaveServerBlockedMap(serverIpAddress, blocked)
    End Sub

    ' Remove a block by client IP
    Public Sub RemoveServerBlockedClient(serverIpAddress As String,
                                     clientIp As String)
        Dim blocked = GetServerBlockedMap(serverIpAddress)
        If blocked.Remove(clientIp) Then
            SaveServerBlockedMap(serverIpAddress, blocked)
        End If
    End Sub

    ' Return a copy of the list (ip -> mobid)
    Public Function GetServerBlockedClients(serverIpAddress As String) As Dictionary(Of String, String)
        Return GetServerBlockedMap(serverIpAddress)
    End Function


    '-----------------------------

    Private Const BLOCKED_FIELD As String = "Blocked"
    Private Const BLOCK_ENTRY_SEPARATOR As String = "[B]"
    Private Const BLOCK_PAIR_SEPARATOR As Char = ":"c

    Private Function DeserializeBlocked(raw As String) As Dictionary(Of String, String)
        ' key = client IP, value = mobid
        Dim dict As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

        If String.IsNullOrWhiteSpace(raw) Then Return dict

        Dim entries = raw.Split(New String() {BLOCK_ENTRY_SEPARATOR},
                            StringSplitOptions.RemoveEmptyEntries)

        For Each entry In entries
            Dim trimmed = entry.Trim()
            If trimmed = "" Then Continue For

            Dim idx = trimmed.IndexOf(BLOCK_PAIR_SEPARATOR)
            If idx <= 0 Then Continue For

            Dim ip = trimmed.Substring(0, idx).Trim()
            Dim mobid = trimmed.Substring(idx + 1).Trim()

            If ip <> "" AndAlso mobid <> "" Then
                ' If same IP appears multiple times, last one wins
                dict(ip) = mobid
            End If
        Next

        Return dict
    End Function

    Private Function SerializeBlocked(dict As Dictionary(Of String, String)) As String
        If dict Is Nothing OrElse dict.Count = 0 Then Return ""

        Dim parts As New List(Of String)
        For Each kvp In dict
            parts.Add(kvp.Key & BLOCK_PAIR_SEPARATOR & kvp.Value)
        Next

        Return String.Join(BLOCK_ENTRY_SEPARATOR, parts)
    End Function

    '--------------------------
    Public Function GetAllServers() As Dictionary(Of String, Dictionary(Of String, String))
        Dim result As New Dictionary(Of String, Dictionary(Of String, String))
        Try
            Using baseKey As RegistryKey = Registry.CurrentUser.OpenSubKey(RegistryPath)
                If baseKey Is Nothing Then Return result

                For Each ipAddress In baseKey.GetSubKeyNames()
                    Dim data As New Dictionary(Of String, String)
                    Using serverKey As RegistryKey = baseKey.OpenSubKey(ipAddress)
                        For Each fieldName In serverKey.GetValueNames()
                            Dim encryptedValue As String = TryCast(serverKey.GetValue(fieldName), String)
                            Try
                                data(fieldName) = MyCrypter.Decrypt(encryptedValue, EncryptionPassword)
                            Catch
                                data(fieldName) = "[Decryption Error]"
                            End Try
                        Next
                    End Using
                    result(ipAddress) = data
                Next
            End Using
        Catch ex As Exception
            MsgBox("GetAllServers: " & ex.Message)
        End Try
        Return result
    End Function

End Module
