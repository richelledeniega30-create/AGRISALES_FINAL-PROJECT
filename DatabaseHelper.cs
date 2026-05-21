using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sample
{
    public static class DatabaseHelper
    {
        public static OleDbConnection GetConnection()
        {
            return new OleDbConnection(
           @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\AGRISALES.mdb;");
        }
    }
}
