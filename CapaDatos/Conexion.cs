using System;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class Conexion
    {
        // Cadena de conexión para SQL Server 22 con instancia MSSQLSERVER26
        public static string CN = "Data Source=LENOVO\\MSSQLSERVER26;" +
                                  "Initial Catalog=DBPRUEBAS;" +
                                  "Integrated Security=True;" +
                                  "Encrypt=True;" +
                                  "TrustServerCertificate=True;" +
                                  "MultipleActiveResultSets=True;" +
                                  "Application Name=Visual Studio;";

        // Ejemplo de cómo usar la conexión
        public static SqlConnection ObtenerConexion()
        {
            SqlConnection conexion = new SqlConnection(CN);
            return conexion;
        }
    }
}
