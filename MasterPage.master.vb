Imports System.Data
Imports System.Data.SqlClient
Partial Class MasterPage
    Inherits System.Web.UI.MasterPage
    ' Dim id_empresa As Integer
    Public id_empresa As Integer
    Dim cadena_conexion As String = ConfigurationManager.ConnectionStrings("conexion").ConnectionString
    Dim conectar As New SqlConnection(cadena_conexion)
    'If DB.State <> ConnectionState.Open Then
    '    DB.Open()
    'End If

    Sub MostrarUsuario()
        Dim usuariosesion As String = HttpContext.Current.User.Identity.Name.Substring(HttpContext.Current.User.Identity.Name.IndexOf("\") + 1)

        Try

            '_________________MUESTRA EL NOMBRE DE SESION___________________
            If usuariosesion <> "" Then
                'desplegamos la informacion de las credenciales
                'Lblusuario.Text = "Bienvenido : " & User.Identity.Name & " Tipo de Autentificacion Usada :" & User.Identity.AuthenticationType


                Dim sql As String
                Dim cm As SqlCommand
                Dim dr As SqlDataReader

                conectar.Open()

                sql = "select usuario.Nombre as Nombre ,empresa.nombre as Nombre_empresa from usuario,empresa where empresa.id=usuario.empresaid  and nombre_usuario='" & usuariosesion & "' and empresa.id='" & CInt(Me.Lbl_IdEmpresa.Text) & "' "
                cm = New SqlCommand(sql, conectar)
                dr = cm.ExecuteReader
                dr.Read()
                Lblusuario.Text = dr("Nombre")
                Me.Lbl_NombreEmpresa.Text = dr("Nombre_empresa")
                '  Lblusuario.ForeColor = Drawing.Color.Chocolate
                conectar.Close()

                Me.Lbl_NombreEmpresa.Visible = True
            End If


        Catch ex As Exception
            Session.Clear()
            Session.Abandon()
            'delete the users auth cookie and sign out
            FormsAuthentication.SignOut()
            'redirect the user to their referring page
            ' Response.Redirect(Request.UrlReferrer.ToString())
        End Try

    
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If Session("variablenombre") = "" Then
        '    Response.Redirect("login.aspx")
        'End If


        'If Lbl_IdEmpresa.Text = "" Then

        '    Session.Clear()
        '    Session.Abandon()
        '    'delete the users auth cookie and sign out
        '    FormsAuthentication.SignOut()


        '    'Session.Clear()
        '    'Session.Abandon()
        '    ''delete the users auth cookie and sign out
        '    'FormsAuthentication.SignOut()
        '    ''redirect the user to their referring page
        '    'Response.Redirect("~/Login.aspx")   ~/Default.aspx
        '    ''   Response.Redirect(Request.UrlReferrer.ToString())
        'End If


        Dim usuariosesion As String = HttpContext.Current.User.Identity.Name.Substring(HttpContext.Current.User.Identity.Name.IndexOf("\") + 1)


        Session("empresa") = Lbl_IdEmpresa.Text

        If Session("variablenombre") Is Nothing Then
            '   Response.Redirect("~/Login.aspx")
            ' TxtCodigo.Text = "0" ' "tiene que logearse"
            Lbl_IdEmpresa.Text = "2"
            '  ~/Default.aspx
        Else
            Lbl_IdEmpresa.Text = Session("variablenombre").ToString  '"2004" '
            id_empresa = Session("variablenombre").ToString

        End If

        If Lbl_IdEmpresa.Text = "1" Then
            Image1.ImageUrl = "~/img/banners/logobc1.png"
        ElseIf Lbl_IdEmpresa.Text = "2004" Then
            Image1.ImageUrl = "~/img/banners/TPF3.png"
        End If

        'If Image1.ImageUrl = "~/img/banners/logobc1.png" Then
        '    'ImageButton1.ImageUrl = "~/img/icono/14.png"

        'Else
        '  Image1.ImageUrl = "~/img/banners/logobc1.png"

        'End If

        ' verificar_empresa()
       
        MostrarUsuario()
        Actualiza()
        crearmenu()

    End Sub
    Sub Actualiza()

        conectar.Open()
        Dim act As System.Data.SqlClient.SqlCommand
        act = New System.Data.SqlClient.SqlCommand()
        act.Connection = conectar
        act.CommandText = "Update MenuTreeView set Habilitado = 1 From MenuTreeView "
        Try
            act.ExecuteNonQuery()
            conectar.Close()
        Catch Exp As System.Data.OleDb.OleDbException
        End Try
        conectar.Close()
    End Sub

    Sub crearmenu()
        Dim usuariosesion As String = HttpContext.Current.User.Identity.Name.Substring(HttpContext.Current.User.Identity.Name.IndexOf("\") + 1)
        If usuariosesion <> "" Then
            Dim sql As String
            Dim cm As SqlCommand
            Dim dr As SqlDataReader

            conectar.Open()

            sql = "select nombre from usuario where nombre_usuario='" & usuariosesion & "' AND empresaid='" & CInt(Lbl_IdEmpresa.Text) & "' "
            cm = New SqlCommand(sql, conectar)
            dr = cm.ExecuteReader
            dr.Read()
            'Lblusuario.Text = dr("nombre")
            '  Lblusuario.ForeColor = Drawing.Color.Chocolate
            conectar.Close()


            '______________CARGA EL MENU SEGUN EL PERFIL DE USUARIO________________
            conectar.Open()

            Dim cmd As System.Data.SqlClient.SqlCommand
            cmd = New System.Data.SqlClient.SqlCommand()
            cmd.Connection = conectar
            'cmd.CommandText = "Update menu set Habilitado = 0 From menu INNER JOIN perfiles ON menu.MenuId= perfiles.MenuId WHERE perfiles.usuario = '" & usuariosesion & "' and perfiles.Estado = 0"
            cmd.CommandText = "Update MenuTreeView set Habilitado = 0   From MenuTreeView INNER JOIN PerfilesTreeView ON MenuTreeView.id= PerfilesTreeView.MenuId WHERE PerfilesTreeView.usuario = '" & usuariosesion & "'  and PerfilesTreeView.Estado = 0" ' and PerfilesTreeView.empresaid = '" & CInt(Lbl_IdEmpresa.Text) & "'
            Try
                cmd.ExecuteNonQuery()
                conectar.Close()
            Catch Exp As System.Data.OleDb.OleDbException
            End Try
            conectar.Close()


            '_____________AQUI SE CREA EL MENU DINAMICO______________________º
            If Not Page.IsPostBack Then
                GetTreeViewItems()
            End If


        End If

    End Sub



    Private Sub GetTreeViewItems()
        Dim cs As String = ConfigurationManager.ConnectionStrings("conexion").ConnectionString
        Dim con As New SqlConnection(cs)
        Dim da As New SqlDataAdapter("SP_MenuTreeView", con)
        Dim ds As New DataSet()
        da.Fill(ds)

        ds.Relations.Add("ChildRows", ds.Tables(0).Columns("ID"), ds.Tables(0).Columns("ParentId"))

        For Each level1DataRow As DataRow In ds.Tables(0).Rows
            If String.IsNullOrEmpty(level1DataRow("ParentId").ToString()) Then
                Dim treeNode As New TreeNode()
                treeNode.Text = level1DataRow("TreeViewText").ToString()
                treeNode.NavigateUrl = level1DataRow("NavigateURL").ToString()

                Dim level2DataRows As DataRow() = level1DataRow.GetChildRows("ChildRows")
                For Each level2DataRow As DataRow In level2DataRows
                    Dim childTreeNode As New TreeNode()
                    childTreeNode.Text = level2DataRow("TreeViewText").ToString()
                    childTreeNode.NavigateUrl = level2DataRow("NavigateURL").ToString()
                    treeNode.ChildNodes.Add(childTreeNode)
                Next
                Treeview1.Nodes.Add(treeNode)
            End If
        Next
    End Sub






    Protected Sub LinkButton1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles LinkButton1.Click
        '______________BORRAR LOS DATOS DE SESION___________________
        'borrar sesion
        Session.Clear()
        Session.Abandon()
        'delete the users auth cookie and sign out
        FormsAuthentication.SignOut()
        'redirect the user to their referring page
        Response.Redirect(Request.UrlReferrer.ToString())
    End Sub


    Sub verificar_empresa()
        If id_empresa <= 0 Then
            Session.Clear()
            Session.Abandon()
            'delete the users auth cookie and sign out
            FormsAuthentication.SignOut()
            'redirect the user to their referring page
            Response.Redirect(Request.UrlReferrer.ToString())
        End If

    End Sub



End Class

