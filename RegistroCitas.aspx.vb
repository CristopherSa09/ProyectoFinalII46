Imports System.Data

Partial Class RegistroCitas
    Inherits System.Web.UI.Page

    Private usuario As Usuario

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("Usuario") Is Nothing Then
            Response.Redirect("Login.aspx")
            Return
        End If

        usuario = CType(Session("Usuario"), Usuario)

        If Not IsPostBack Then
            CargarCitas()
        End If
    End Sub

    Private Sub CargarCitas()
        Dim dt As DataTable = DatabaseHelper.ObtenerCitasPorRol(usuario)
        gvCitas.DataSource = dt
        gvCitas.DataBind()
    End Sub

    Protected Sub btnNuevaCita_Click(sender As Object, e As EventArgs)
        Response.Redirect("NuevaCita.aspx")
    End Sub
End Class
