<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="NuevaCita.aspx.vb" Inherits="CitasMedicas.NuevaCita" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Nueva Cita</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.10.0/css/bootstrap-datepicker.min.css" rel="stylesheet" />
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        h2 { color: #333; margin-bottom: 20px; }
        .form-label { font-weight: bold; }
        .btn { margin-top: 10px; }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="container">
        <h2>Registrar Nueva Cita</h2>
        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

        <div class="mb-3">
            <label class="form-label">Seleccionar Fecha</label>
            <asp:TextBox ID="txtFecha" runat="server" CssClass="form-control" placeholder="Selecciona una fecha"></asp:TextBox>
        </div>

        <div class="mb-3">
            <label class="form-label">Horario Disponible</label>
            <asp:DropDownList ID="ddlHorarios" runat="server" CssClass="form-select"></asp:DropDownList>
        </div>

        <div class="mb-3">
            <label class="form-label">Doctor</label>
            <asp:DropDownList ID="ddlDoctores" runat="server" CssClass="form-select"></asp:DropDownList>
        </div>

        <asp:Button ID="btnGuardar" runat="server" Text="Guardar Cita" CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
    </form>

    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.10.0/js/bootstrap-datepicker.min.js"></script>

    <script type="text/javascript">
        $(function () {
            $('#<%= txtFecha.ClientID %>').datepicker({
                format: 'dd/mm/yyyy',
                startDate: '+0d',
                autoclose: true,
                todayHighlight: true
            }).on('changeDate', function (e) {
                __doPostBack('<%= txtFecha.UniqueID %>', '');
            });
        });
    </script>
</body>
</html>
