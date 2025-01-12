using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseChoresManagement.DBContext
{
    public static class ComplaintService
    {
        private static SqlConnection conn = new SqlConnection("Server=mssqlstud.fhict.local;Database=dbi549842_housing;User Id=dbi549842_housing;Password=;TrustServerCertificate=True;");
    }
}
