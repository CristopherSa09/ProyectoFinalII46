Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration

Public Class DatabaseHelper
    ' Obtener la cadena de conexión desde Web.config
    Private Shared ReadOnly connectionString As String = ConfigurationManager.ConnectionStrings("CitasMedicasDB").ConnectionString

    ' ---------------------------
    ' Usuarios
    ' ---------------------------
    Public Shared Function ObtenerUsuario(email As String, password As String) As Usuario
        Dim u As Usuario = Nothing
        Using conn As New SqlConnection(connectionString)
            Dim sql As String = "SELECT UsuarioId, Nombre, Apellidos, Email, Contraseña, Rol FROM Usuarios WHERE Email=@email AND Contraseña=@pass"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@email", email)
                cmd.Parameters.AddWithValue("@pass", password)
                conn.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        u = New Usuario With {
                            .UsuarioId = Convert.ToInt32(dr("UsuarioId")),
                            .Nombre = dr("Nombre").ToString(),
                            .Apellidos = dr("Apellidos").ToString(),
                            .Email = dr("Email").ToString(),
                            .Contraseña = dr("Contraseña").ToString(),
                            .Rol = dr("Rol").ToString()
                        }
                    End If
                End Using
            End Using
        End Using
        Return u
    End Function

    ' ---------------------------
    ' Citas
    ' ---------------------------
    Public Shared Function ObtenerCitas() As DataTable
        Dim dt As New DataTable()
        Using conn As New SqlConnection(connectionString)
            Dim sql As String = "SELECT c.CitaId, u.Nombre + ' ' + u.Apellidos AS PacienteNombre, d.Nombre AS DoctorNombre, c.FechaHora, c.Estado " &
                                "FROM Citas c " &
                                "INNER JOIN Usuarios u ON c.PacienteId = u.UsuarioId " &
                                "INNER JOIN Doctores d ON c.DoctorId = d.DoctorId"
            Using cmd As New SqlCommand(sql, conn)
                conn.Open()
                dt.Load(cmd.ExecuteReader())
            End Using
        End Using
        Return dt
    End Function

    Public Shared Function ObtenerCitasPorRol(usuario As Usuario) As DataTable
        If usuario.Rol = "Administrador" Then
            Return ObtenerCitas()
        ElseIf usuario.Rol = "Paciente" Then
            Return ObtenerCitasPaciente(usuario.UsuarioId)
        Else
            Return New DataTable()
        End If
    End Function

    Public Shared Function ObtenerCitasPaciente(pacienteId As Integer) As DataTable
        Dim dt As New DataTable()
        Using conn As New SqlConnection(connectionString)
            Dim sql As String = "SELECT c.CitaId, u.Nombre + ' ' + u.Apellidos AS PacienteNombre, d.Nombre AS DoctorNombre, c.FechaHora, c.Estado " &
                                "FROM Citas c " &
                                "INNER JOIN Usuarios u ON c.PacienteId = u.UsuarioId " &
                                "INNER JOIN Doctores d ON c.DoctorId = d.DoctorId " &
                                "WHERE c.PacienteId=@pacienteId"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@pacienteId", pacienteId)
                conn.Open()
                dt.Load(cmd.ExecuteReader())
            End Using
        End Using
        Return dt
    End Function

    Public Shared Sub InsertarCita(pacienteId As Integer, doctorId As Integer, fechaHora As DateTime, Optional estado As String = "Pendiente")
        Using conn As New SqlConnection(connectionString)
            Dim sql As String = "INSERT INTO Citas (PacienteId, DoctorId, FechaHora, Estado) VALUES (@pac, @doc, @fecha, @estado)"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@pac", pacienteId)
                cmd.Parameters.AddWithValue("@doc", doctorId)
                cmd.Parameters.AddWithValue("@fecha", fechaHora)
                cmd.Parameters.AddWithValue("@estado", estado)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Shared Sub ActualizarCita(citaId As Integer, estado As String)
        Using conn As New SqlConnection(connectionString)
            Dim sql As String = "UPDATE Citas SET Estado=@estado WHERE CitaId=@id"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@estado", estado)
                cmd.Parameters.AddWithValue("@id", citaId)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Shared Sub ActualizarCitaAdmin(citaId As Integer, doctorId As Integer, estado As String)
        Using conn As New SqlConnection(connectionString)
            Dim sql As String = "UPDATE Citas SET DoctorId=@doc, Estado=@estado WHERE CitaId=@id"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@doc", doctorId)
                cmd.Parameters.AddWithValue("@estado", estado)
                cmd.Parameters.AddWithValue("@id", citaId)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Shared Sub EliminarCita(citaId As Integer)
        Using conn As New SqlConnection(connectionString)
            Dim sql As String = "DELETE FROM Citas WHERE CitaId=@id"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", citaId)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ' ---------------------------
    ' Doctores
    ' ---------------------------
    Public Shared Function ObtenerDoctores() As DataTable
        Dim dt As New DataTable()
        Using conn As New SqlConnection(connectionString)
            Dim sql As String = "SELECT DoctorId, Nombre, Especialidad FROM Doctores"
            Using cmd As New SqlCommand(sql, conn)
                conn.Open()
                dt.Load(cmd.ExecuteReader())
            End Using
        End Using
        Return dt
    End Function

    ' ---------------------------
    ' Pacientes
    ' ---------------------------
    Public Shared Function ObtenerPacientes() As DataTable
        Dim dt As New DataTable()
        Using conn As New SqlConnection(connectionString)
            Dim sql As String = "SELECT UsuarioId, Nombre + ' ' + Apellidos AS NombreCompleto FROM Usuarios WHERE Rol='Paciente'"
            Using cmd As New SqlCommand(sql, conn)
                conn.Open()
                dt.Load(cmd.ExecuteReader())
            End Using
        End Using
        Return dt
    End Function
End Class
