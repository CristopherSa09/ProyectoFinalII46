<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="RegistroCitas.aspx.vb" Inherits="CitasMedicas.RegistroCitas" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Registro de Citas</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 20px; background-color: #f5f5f5; }
        h2 { color: #333; margin-bottom: 20px; }
        .grid-container { background-color: #fff; padding: 20px; border-radius: 10px; box-shadow: 0 2px 8px rgba(0,0,0,0.1); }
        .gridview th, .gridview td { padding: 10px; border-bottom: 1px solid #ddd; text-align: left; }
        .gridview th { background-color: #007ACC; color: white; }
        .gridview tr:nth-child(even) { background-color: #f2f2f2; }
        .btn { padding: 8px 16px; margin-top: 10px; background-color: #007ACC; color: white; border: none; border-radius: 5px; cursor: pointer; }
        .btn:hover { background-color: #005A9E; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="grid-container">
            <h2>Registro de Citas</h2>
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
            <asp:GridView ID="gvCitas" runat="server" AutoGenerateColumns="False" DataKeyNames="CitaId"
                CssClass="gridview">
                <Columns>
                    <asp:BoundField DataField="CitaId" HeaderText="ID" ReadOnly="True" />
                    <asp:BoundField DataField="PacienteNombre" HeaderText="Paciente" ReadOnly="True" />
                    <asp:BoundField DataField="DoctorNombre" HeaderText="Doctor" ReadOnly="True" />
                    <asp:BoundField DataField="FechaHora" HeaderText="Fecha y Hora" DataFormatString="{0:dd/MM/yyyy HH:mm}" ReadOnly="True" />
                    <asp:BoundField DataField="Estado" HeaderText="Estado" ReadOnly="True" />
                </Columns>
            </asp:GridView>
            <asp:Button ID="btnNuevaCita" runat="server" Text="Nueva Cita" CssClass="btn" OnClick="btnNuevaCita_Click" />
        </div>
    </form>
</body>
</html>
