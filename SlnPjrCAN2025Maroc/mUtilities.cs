using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SlnPjrCAN2025Maroc
{
    internal class mUtilities
    {
        public static string SqlDBConnectionString()
        {
            //définition de la chaine de connexion à la BD SQL-Server
            return @"Data Source=KETY\SQLEXPRESS;Initial Catalog=dbCan2025KK;Integrated Security=True";
        }

    }
}
