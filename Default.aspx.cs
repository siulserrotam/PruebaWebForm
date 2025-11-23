using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
namespace PruebaWebForm
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarGrilla();
        }
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lblError.Text = ""; // Limpiar mensaje de error
            // Validar que el teléfono sea un número
            if (!int.TryParse(txtTelefono.Text, out int numeroTelefono))
            {
                lblError.Text = "El teléfono debe ser un número válido.";
                return;
            }
            // Obtener el tipo de teléfono desde el DropDownList
            int tipoTelefono = Convert.ToInt32(ddlTipo.SelectedValue);
            try
            {
                // INSERT en Personas con RETURNING Id
                string sqlPersona = @"
                    INSERT INTO Personas (Nombre, Apellido)
                    VALUES (:Nom, :Ape)
                    RETURNING Id INTO :Id";
                int idPersona = OracleHelper.EjecutarScalar(
                    sqlPersona,
                    "Id",
                    new OracleParameter("Nom", txtNombre.Text),
                    new OracleParameter("Ape", txtApellido.Text)
                );
                // INSERT en Telefonos usando el tipo seleccionado
                string sqlTel = @"
                    INSERT INTO Telefonos (Numero, Tipo, idPersona)
                    VALUES (:Num, :Tipo, :IdPer)";
                OracleHelper.EjecutarNonQuery(
                    sqlTel,
                    new OracleParameter("Num", numeroTelefono),
                    new OracleParameter("Tipo", tipoTelefono),
                    new OracleParameter("IdPer", idPersona)
                );
                CargarGrilla();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }
        private void CargarGrilla()
        {
            try
            {
                string sql = @"
                    SELECT p.Id,
                           p.Nombre,
                           p.Apellido,
                           LISTAGG(
                                t.Numero || ' (' ||
                                CASE t.Tipo WHEN 0 THEN 'F' ELSE 'C' END || ')', ' - '
                           ) WITHIN GROUP (ORDER BY t.Id) AS Telefonos
                    FROM Personas p
                    LEFT JOIN Telefonos t ON p.Id = t.idPersona
                    GROUP BY p.Id, p.Nombre, p.Apellido
                    ORDER BY p.Id";
                DataTable dt = OracleHelper.EjecutarConsulta(sql);
                gvPersonas.DataSource = dt;
                gvPersonas.DataBind();
            }
            catch (Exception ex)
            {
                lblError.Text = "Error al cargar datos: " + ex.Message;
            }
        }
        private void LimpiarFormulario()
        {
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtTelefono.Text = "";
            ddlTipo.SelectedIndex = 0; // Reinicia el DropDownList al primer valor (Fijo)
        }
        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }
    }
}
