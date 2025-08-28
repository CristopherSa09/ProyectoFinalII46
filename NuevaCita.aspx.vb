Imports System.Data

Partial Class NuevaCita
    Inherits System.Web.UI.Page

    Private usuario As Usuario

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("Usuario") Is Nothing Then
            Response.Redirect("Login.aspx")
            Return
        End If

        usuario = CType(Session("Usuario"), Usuario)

        If Not IsPostBack Then
            CargarDoctores()
            CargarHorarios()
        End If
    End Sub

    Private Sub CargarDoctores()
        Dim dt As DataTable = DatabaseHelper.ObtenerDoctores()
        ddlDoctores.DataSource = dt
        ddlDoctores.DataTextField = "Nombre"
        ddlDoctores.DataValueField = "DoctorId"
        ddlDoctores.DataBind()
    End Sub

    Private Sub CargarHorarios()
        ddlHorarios.Items.Clear()
        For i As Integer = 8 To 17 ' 8 AM a 5 PM
            ddlHorarios.Items.Add(i.ToString("D2") & ":00")
            ddlHorarios.Items.Add(i.ToString("D2") & ":30")
        Next
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)
        Try
            Dim doctorId As Integer = Convert.ToInt32(ddlDoctores.SelectedValue)
            Dim fecha As DateTime = DateTime.ParseExact(txtFecha.Text, "dd/MM/yyyy", Nothing)
            Dim hora As String = ddlHorarios.SelectedValue
            Dim fechaHora As DateTime = DateTime.Parse(fecha.ToString("yyyy-MM-dd") & " " & hora)

            DatabaseHelper.InsertarCita(usuario.UsuarioId, doctorId, fechaHora)
            Response.Redirect("RegistroCitas.aspx")
        Catch ex As Exception
            lblMessage.Text = "Error al guardar la cita: " & ex.Message
        End Try
    End Sub
End Class
