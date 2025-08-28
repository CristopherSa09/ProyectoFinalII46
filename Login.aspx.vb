Imports System.Data.SqlClient

Partial Class Login
    Inherits System.Web.UI.Page

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim email As String = txtEmail.Text.Trim()
        Dim pass As String = txtPassword.Text.Trim()

        If email = "" Or pass = "" Then
            lblMessage.Text = "Por favor ingresa email y contraseña"
            Return
        End If

        Dim usuario As Usuario = DatabaseHelper.ObtenerUsuario(email, pass)
        If usuario IsNot Nothing Then
            Session("Usuario") = usuario

            Select Case usuario.Rol
                Case "Administrador"
                    Response.Redirect("RegistroCitas.aspx")
                Case "Paciente"
                    Response.Redirect("RegistroCitas.aspx") ' Versión filtrada
                Case Else
                    lblMessage.Text = "No tienes permisos."
            End Select
        Else
            lblMessage.Text = "Email o contraseña incorrecta"
        End If
    End Sub
End Class
