using System.Data;
using Oracle.ManagedDataAccess.Types;
using Oracle.ManagedDataAccess.Client;
public static class OracleHelper
{
    private static string conexion = "User Id=SYSTEM;Password=123456;Data Source=localhost:1521/xe;Persist Security Info=True;";

    // Ejecuta SELECT y devuelve DataTable
    public static DataTable EjecutarConsulta(string sql)
    {
        DataTable dt = new DataTable();
        using (OracleConnection con = new OracleConnection(conexion))
        {
            con.Open();
            using (OracleDataAdapter da = new OracleDataAdapter(sql, con))
            {
                da.Fill(dt);
            }
        }
        return dt;
    }

    // Ejecuta INSERT, UPDATE, DELETE
    public static int EjecutarNonQuery(string sql, params OracleParameter[] parametros)
    {
        using (OracleConnection con = new OracleConnection(conexion))
        {
            con.Open();
            using (OracleCommand cmd = new OracleCommand(sql, con))
            {
                if (parametros != null)
                    cmd.Parameters.AddRange(parametros);

                return cmd.ExecuteNonQuery();
            }
        }
    }

    // Ejecuta INSERT con RETURNING Id
    public static int EjecutarScalar(string sql, string outParamName, params OracleParameter[] parametros)
    {
        using (OracleConnection con = new OracleConnection(conexion))
        {
            con.Open();
            using (OracleCommand cmd = new OracleCommand(sql, con))
            {
                if (parametros != null)
                    cmd.Parameters.AddRange(parametros);

                OracleParameter outId = new OracleParameter(outParamName, OracleDbType.Int32);
                outId.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(outId);

                cmd.ExecuteNonQuery();

                // Convertir OracleDecimal a int
                return ((OracleDecimal)outId.Value).ToInt32();
            }
        }
    }
}
