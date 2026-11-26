Imports System.Net
Imports System.Net.Http
Imports System.Threading
Imports Microsoft.SqlServer

Public Class ServersInfo
    Implements IEquatable(Of ServersInfo)

    Public Property Sname As String
    Public Property Sstate As String
    Public Property SCkey As String
    Public Property Sid As String
    Public Property Scolor As String
    Public Property Address As String
    Public Property IsOnline As Boolean
    Public Property PingMs As String
    Public Property TotalClients As Integer
    Public Property SflagBase As String

    Public Property BytesSent As Long
    Public Property BytesReceived As Long
    Public Property WSClient As WebSocketClient

    Public MainhttpClient As HttpClient
    Private cookieContainer As New CookieContainer()

    Public connectionThread As Thread
    Public Msghandler As MessagesHandler
    Public ReadOnly lockworker As New Object()

    Public Sub New(address As String, ServerId As String, Servername As String, serverkey As String, colorstr As String)
        Sname = Servername
        SCkey = serverkey
        Me.Address = address
        Me.Sid = If(ServerId = "", address, ServerId)
        Me.IsOnline = False
        Me.Sstate = "offline"
        Me.PingMs = "0"
        Me.Scolor = colorstr
        TotalClients = 0
        BytesSent = 0
        BytesReceived = 0

        Msghandler = New MessagesHandler

        SflagBase = BitmapToBase64(DirectCast(IPtoFlag.getflag(address).Clone, Bitmap))

        WSClient = New WebSocketClient(mainsokstr, address, Me)

        Dim handler As New HttpClientHandler()
        handler.CookieContainer = cookieContainer


        MainhttpClient = New HttpClient(handler)
        MainhttpClient.Timeout = TimeSpan.FromSeconds(25)


        Dim userAgent As String = $"{myagent}"
        MainhttpClient.DefaultRequestHeaders.UserAgent.ParseAdd(userAgent)


    End Sub

    Public Overloads Function Equals(other As ServersInfo) As Boolean Implements IEquatable(Of ServersInfo).Equals
        If other Is Nothing Then Return False
        Return String.Equals(Me.Address, other.Address, StringComparison.OrdinalIgnoreCase)
    End Function

    Public Overrides Function Equals(obj As Object) As Boolean
        Return Equals(TryCast(obj, ServersInfo))
    End Function

    Public Overrides Function GetHashCode() As Integer
        Return Me.Address.ToLowerInvariant().GetHashCode()
    End Function
    Public Async Sub StopServer()
        Me.WSClient.ShouldReconnect = False
        Me.WSClient.OutServer()
        Me.IsOnline = False
        Me.Sstate = "offline"
        Dim nxtkey As String = ServersMgr.GetServerNextKey(Me.Address)
        Dim minadf As String = ServersMgr.GetServerIDF(Me.Address)
        Thread.Sleep(10)
        Dim datajoin As String = Await JoinServer(New With {
                                            .case = "out",
                                            .ping = "1",
                                            .ismain = "0",
                                            .usridf = minadf,
                                            .chk = nxtkey
                                }, Me.MainhttpClient, Me.Address)

        Try

            Me.WSClient.Disconnect("End Main", Me.Address)
            If Me.connectionThread IsNot Nothing AndAlso Me.connectionThread.IsAlive Then
                Me.connectionThread.Abort()
            End If
        Catch ex As Exception
        End Try
        Me.MainhttpClient = Nothing
        Me.WSClient = Nothing
        Me.connectionThread = Nothing
    End Sub
End Class
