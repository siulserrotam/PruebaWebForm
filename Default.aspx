<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="PruebaWebForm.Default" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Personas y Teléfonos</title>
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <div class="container mt-5">
            <h2 class="mb-4 text-primary">Registrar Persona</h2>
            <!-- FORMULARIO -->
            <div class="row mb-3">
                <div class="col-md-3">
                    <label>Nombre</label>
                    <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-3">
                    <label>Apellido</label>
                    <asp:TextBox ID="txtApellido" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-3">
                    <label>Teléfono</label>
                    <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-3">
                    <label>Tipo</label>
                    <asp:DropDownList ID="ddlTipo" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Fijo" Value="0" />
                        <asp:ListItem Text="Celular" Value="1" />
                    </asp:DropDownList>
                </div>
            </div>
            <div class="mb-4">
                <asp:Button ID="btnGuardar" runat="server"
                            Text="Guardar"
                            CssClass="btn btn-primary"
                            OnClick="btnGuardar_Click" />
                <asp:Button ID="btnLimpiar" runat="server"
                            Text="Limpiar"
                            CssClass="btn btn-secondary ml-2"
                            OnClick="btnLimpiar_Click" />
            </div>
            <!-- MENSAJES DE ERROR -->
            <asp:Label ID="lblError" runat="server" CssClass="text-danger"></asp:Label>
            <!-- GRILLA -->
            <h3 class="mt-4">Personas Registradas</h3>
            <asp:GridView ID="gvPersonas" runat="server"
                CssClass="table table-bordered table-striped"
                AutoGenerateColumns="false">
                <Columns>
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="Apellido" HeaderText="Apellido" />
                    <asp:BoundField DataField="Telefonos" HeaderText="Teléfonos" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
    <script src="Scripts/bootstrap.bundle.min.js"></script>
</body>
</html>
