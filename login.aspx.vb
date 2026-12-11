Imports System.Data.SqlClient
Imports System.Data
Imports Microsoft.VisualBasic
Imports System.IO 'para la funcion que genera archivos de texto
Imports System.Net

Partial Class login

    Inherits System.Web.UI.Page
    Dim cadena_conexion As String = ConfigurationManager.ConnectionStrings("conexion").ConnectionString
    Dim con As New SqlConnection(cadena_conexion)
    Public ip As String
    'Public Shared usuario As String
    Protected Sub Login1_Authenticate(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.AuthenticateEventArgs) Handles Login1.Authenticate

        Dim userpass As String = Encripta(Me.Login1.Password.ToString)
        Dim sql As String
        Dim login As Boolean
        Dim cm As SqlCommand
        Dim dr As SqlDataReader

        con.Open()


        sql = "select count(*) as login from usuario where nombre_usuario='" & Me.Login1.UserName.ToString & "' and password='" & userpass & "'  and empresaid='" & CInt(Me.Lbl_IdEmpresa.Text) & "'  "

        cm = New SqlCommand(sql, con)
        dr = cm.ExecuteReader
        dr.Read()
        login = dr("login")
        dr.Close()
        ip = Request.UserHostName.ToString 'esto obtiene la direccion ip del equipo remoto !!!
        If login = True Then
            sql = "select id, nombre_usuario from usuario where nombre_usuario='" & Me.Login1.UserName & "'  "
            cm = New SqlCommand(sql, con)
            dr = cm.ExecuteReader
            dr.Read()
            clase.usuario = dr("nombre_usuario")




            Me.Session("nombre_usuario") = Me.Login1.UserName.ToString
            'If FormsAuthentication.Authenticate(Login1.UserName.ToString, Login1.Password.ToString) Then
            '    Session.Add("id_user", "10995662-7")

            '    FormsAuthentication.RedirectFromLoginPage(Login1.UserName.ToString, Login1.RememberMeSet)
            'End If

            genera_log(Me.Login1.UserName)
            'redirecciona a la pagina autenticada. si no hay ninguna, se desvia al default.aspx
            FormsAuthentication.RedirectFromLoginPage(Trim(Me.Login1.UserName.ToString), True) 'username y uso de cookies = true

        Else
            Me.Login1.UserNameRequiredErrorMessage = "Usuario o contraseña no validos"
            genera_login_fail(Me.Login1.UserName, Me.Login1.Password)

        End If
        con.Close()
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            llena_Cbo_empresas("Empresas", Cbo_Empresas)

        End If

    End Sub

    Sub llena_Cbo_empresas(ByVal columna As String, ByVal combo As DropDownList)

        Cbo_Empresas.Items.Clear()
        Dim sql As String
        Dim i As Integer
        Dim da As SqlDataAdapter
        Dim tbl5 As New DataTable

        sql = "SELECT   nombre  FROM   Empresa order by nombre asc"
        da = New SqlDataAdapter(sql, con)
        combo.Items.Add("Seleccione.")

        da.Fill(tbl5)
        For i = 0 To tbl5.Rows.Count - 1
            combo.Items.Add(tbl5.Rows(i)(0).ToString)
        Next
        combo.DataBind()
        tbl5.Clear()
    End Sub

    Sub genera_log(ByVal usuario As String)
        Dim strStreamW As StreamWriter
        Dim FilePath As String = "c:\login_sismovil.csv"
        Dim Nombre As String = usuario
        Dim Hora As String = Now
        Try

            If Not System.IO.File.Exists(FilePath) Then

                strStreamW = File.AppendText(FilePath)
                strStreamW.WriteLine("USUARIO;HORA;DIRECCION IP")
                strStreamW.WriteLine(Nombre & ";" & Hora & ";" & ip)
                strStreamW.Close()
            Else
                strStreamW = File.AppendText(FilePath)
                strStreamW.WriteLine(Nombre & ";" & Hora & ";" & ip)
                strStreamW.Close()
            End If

        Catch ex As Exception
        End Try
    End Sub

    Sub genera_login_fail(ByVal usuario As String, ByVal password As String)
        Dim strStreamW As StreamWriter
        Dim FilePath As String = "\login_fail_sismovil.csv"
        Dim Nombre As String = usuario
        Dim contrasena As String = password
        Dim Hora As String = Now
        ' Dim ip As String = System.Net.Dns.GetHostName.ToString

        Try
            If Not System.IO.File.Exists(FilePath) Then
                strStreamW = File.AppendText(FilePath)
                strStreamW.WriteLine("USUARIO;CONTRASENA INGRESADA;HORA;DIRECCION IP")
                strStreamW.WriteLine("")
                strStreamW.WriteLine(Nombre & ";" & contrasena & ";" & Hora & ";" & ip)
                strStreamW.Close()
            Else
                strStreamW = File.AppendText(FilePath)
                strStreamW.WriteLine(Nombre & ";" & contrasena & ";" & Hora & ";" & ip)
                strStreamW.Close()
            End If

        Catch ex As Exception
        End Try
    End Sub

    Function Encripta(ByVal Pass As String) As String
        Dim Clave As String, i As Integer, Pass2 As String
        Dim CAR As String, Codigo As String
        Clave = "(&%#!=*]["
        Pass2 = ""
        For i = 1 To Len(Pass)
            CAR = Mid(Pass, i, 1)
            Codigo = Mid(Clave, ((i - 1) Mod Len(Clave)) + 1, 1)
            Pass2 = Pass2 & Right("0" & Hex(Asc(Codigo) Xor Asc(CAR)), 2)
        Next i
        Encripta = Pass2
    End Function

    'Function DesEncripta(ByVal Pass As String) As String
    '    Dim Clave As String, i As Integer, Pass2 As String
    '    Dim CAR As String, Codigo As String
    '    Dim j As Integer

    '    Clave = "(&%#!=*]["
    '    Pass2 = ""
    '    j = 1
    '    For i = 1 To Len(Pass) Step 2
    '        CAR = Mid(Pass, i, 2)
    '        Codigo = Mid(Clave, ((j - 1) Mod Len(Clave)) + 1, 1)
    '        Pass2 = Pass2 & Chr(Asc(Codigo) Xor Val("&h" + CAR))
    '        j = j + 1
    '    Next i
    '    DesEncripta = Pass2
    'End Function



    Protected Sub Cbo_Empresas_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles Cbo_Empresas.SelectedIndexChanged
        seleccione_empresa()
    End Sub
    Sub seleccione_empresa()

        con.Open()
        Dim sql As String = "select id from Empresa where nombre='" & Me.Cbo_Empresas.Text & "' "
        Dim comando As New SqlCommand(sql, con)
        Dim rs As SqlDataReader = comando.ExecuteReader()
        If rs.Read = True Then

            Me.Lbl_IdEmpresa.Text = rs("id")
        End If

        Session("variablenombre") = Lbl_IdEmpresa.Text



        con.Close()
    End Sub




End Class
