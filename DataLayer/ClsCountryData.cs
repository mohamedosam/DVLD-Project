using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Security.Policy;

namespace DataLayer
{
    public class ClsCountryData
    {

        public static bool GetCountryByID(int CountryID , ref string ContryName)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                            SELECT  *
                              FROM [DVLD].[dbo].[Countries]
                              Where CountryID = @CountryID
";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    CountryID = (int)(reader["CountryID"]);
                    ContryName = (string)(reader["CountryName"]);




                    IsFound = true;

                }
                reader.Close();

            }
            catch (Exception ex)
            {


                // Console.WriteLine("ERROR :" + ex.Message);
                IsFound = false;
            }


            finally
            {

                connection.Close();


            }

            return IsFound;

        }


    }
}
