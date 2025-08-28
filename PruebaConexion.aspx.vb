Imports System.Data.SqlClient

Partial Class PruebaConexion
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim connStr As String = "Data Source=localhost\SQLEXPRESS;Initial Catalog=CitasMedicas;Integrated Security=True"
        Using conn As New SqlConnection(connStr)
            Try
                conn.Open()
                Response.Write("¡Conexión exitosa!")
            Catch ex As Exception
                Response.Write("Error de conexión: " & ex.Message)
            End Try
        End Using
    End Sub
End Class
