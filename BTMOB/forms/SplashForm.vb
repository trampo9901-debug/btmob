Imports System.Runtime.InteropServices
Imports System.Threading
Imports BTMOB.Form1
Imports Microsoft.VisualBasic.Logging
Imports Microsoft.Web.WebView2.Core

Public Class SplashForm

    Private loadcomplete As Boolean = False

    <ComVisible(True)>
    Public Class viewpeidge
        Public splashinstance As SplashForm
        Sub New(minme As SplashForm)
            splashinstance = minme
        End Sub

        <DispId(1)>
        Public Function joinTelegram()

            Dim tmpthread As New Thread(Sub()
                                            splashinstance.Invoke(Sub()
                                                                      Try
                                                                          splashinstance.ExecuteAction()
                                                                      Catch ex As Exception
                                                                          ' Handle any exceptions silently
                                                                      End Try
                                                                  End Sub)
                                        End Sub)
            tmpthread.IsBackground = True
            tmpthread.Start()
            Return "null"
        End Function

        'enterclick

        <DispId(2)>
        Public Function enterclick()

            Dim tmpthread As New Thread(Sub()
                                            splashinstance.Invoke(Sub()
                                                                      Try
                                                                          splashinstance.Close()
                                                                          splashinstance.mainform.FadeInTimer.Start()
                                                                          splashinstance.mainform.BringToFront()
                                                                      Catch ex As Exception
                                                                          ' Handle any exceptions silently
                                                                      End Try
                                                                  End Sub)
                                        End Sub)
            tmpthread.IsBackground = True
            tmpthread.Start()
            Return "null"
        End Function
        <DispId(3)>
        Public Function setlanguage(lng As String)

            Dim tmpthread As New Thread(Sub()
                                            splashinstance.Invoke(Sub()
                                                                      BTRegistry.AddOrUpdateValue(Regz.Language, lng.ToUpper)
                                                                      UpdateLanguage(lng.ToUpper)
                                                                  End Sub)
                                        End Sub)
            tmpthread.IsBackground = True
            tmpthread.Start()
            Return "null"
        End Function
    End Class

    Private mainform As Form1
    Sub New(parent As Form1)

        ' This call is required by the designer.
        InitializeComponent()
        mainform = parent
        ' Add any initialization after the InitializeComponent() call.

    End Sub
    Public Sub UpdateStatus(message As String)
        ' lblStatus.Text = message
        ' lblStatus.Refresh()
        If Not weready Then
            Return
        End If
        splashview.CoreWebView2.ExecuteScriptAsync($"setSplashStatus('{message}');")

    End Sub
    Public Sub ShowContinueButton()
        'btnContinue.Visible = True
        'telebtn.Visible = True
        'lblStatus.Visible = False
        loadcomplete = True
        splashview.CoreWebView2.ExecuteScriptAsync($"weready();")
        splashview.CoreWebView2.ExecuteScriptAsync($"enableEnter();")
    End Sub
    Private Async Sub SplashForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Me.FormBorderStyle = FormBorderStyle.None
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.ShowInTaskbar = False
        Me.TopMost = True
        'Me.TransparencyKey = Color.Lime
        'Me.BackColor = Color.Lime

        Await splashview.EnsureCoreWebView2Async()
        Dim thebridge As New viewpeidge(Me)

        splashview.NavigateToString(My.Resources.splasher)
        splashview.CoreWebView2.AddHostObjectToScript("splashhost", thebridge)
        splashview.CoreWebView2.Settings.AreDefaultContextMenusEnabled = False
        splashview.CoreWebView2.Settings.AreDevToolsEnabled = False
        'homeview.ExecuteScriptAsync($"ServerState('{id}', '{1}');")

        AddHandler splashview.CoreWebView2.NavigationCompleted, AddressOf navcomplete

        'logopic.Image = My.Resources.logo


    End Sub
    Public weready As Boolean = False
    Private Sub navcomplete(sender As Object, e As CoreWebView2NavigationCompletedEventArgs)
        If e.IsSuccess Then


            Dim currentlang As String = locallanguage()

            Dim js2 = $"setavatar('{BitmapToBase64(My.Resources.mylogo)}');
                        setSplashMeta('v{CurrentVersion}','{ReleaseDate}');
                        setCurrentLanguage('{currentlang}');"

            splashview.CoreWebView2.ExecuteScriptAsync(js2)

            UpdateLanguage(currentlang)
            weready = True
            'update this in html not here
            'titletext.Text = myname
            'vertext.Text = $"{verstr}: {CurrentVersion}"
            'tagtext.Text = mysloginstr

        End If
    End Sub



    Private Sub ExecuteAction()
        Dim url As String = GetTeleUrl()
        CallDynamicProcess(url)
    End Sub

    Private Sub CallDynamicProcess(input As String)
        Dim action As Action(Of String) = Sub(link) Process.Start(link)
        action.Invoke(input)
    End Sub



    Private Sub vertext_MouseDown(sender As Object, e As MouseEventArgs)
        Try
            If e.Button = Windows.Forms.MouseButtons.Left Then
                'Me.Size = New Size(start_W, start_H)
                'Me.Tag = False

                ReleaseCapture()
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub SplashForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If Not loadcomplete Then
            e.Cancel = True
            Return
        End If
        mainform.FadeInTimer.Start()
        mainform.BringToFront()
    End Sub
End Class