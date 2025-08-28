' Clase base Usuario
Public Class Usuario
    Public Property UsuarioId As Integer
    Public Property Nombre As String
    Public Property Apellidos As String
    Public Property Email As String
    Public Property Contraseña As String
    Public Property Rol As String ' "Paciente" o "Administrador"
End Class

' Clase Paciente hereda de Usuario
Public Class Paciente
    Inherits Usuario
    Public Property FechaNacimiento As Date
End Class

' Clase Doctor
Public Class Doctor
    Public Property DoctorId As Integer
    Public Property Nombre As String
    Public Property Especialidad As String
End Class

' Clase Cita
Public Class Cita
    Public Property CitaId As Integer
    Public Property Paciente As Paciente
    Public Property Doctor As Doctor
    Public Property FechaHora As DateTime
    Public Property Estado As String ' "Pendiente", "Confirmada", "Cancelada"
End Class
