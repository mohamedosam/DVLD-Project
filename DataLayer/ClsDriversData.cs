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

    public class ClsDriversData
    {




        public static bool GetDriverByID(int DriverID, ref int PersonID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                                SELECT * [DriverID]
                                      ,[PersonID]
                                      ,[CreatedByUserID]
                                      ,[CreatedDate]
                                  FROM [DVLD].[dbo].[Drivers]
                                  WHERE DriverID = @DriverID
";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    PersonID = (int)(reader["PersonID"]);
                    CreatedByUserID = (int)(reader["CreatedByUserID"]);
                    CreatedDate = (DateTime)(reader["CreatedDate"]);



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
        public static int AddNewDriver(int PersonID, int CreatedByUserID, DateTime CreatedDate)
        {
            int newDriverID = 0;
            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                                INSERT INTO [DVLD].[dbo].[Drivers]
                                   ([PersonID]
                                   ,[CreatedByUserID]
                                   ,[CreatedDate])
                             VALUES
                                   (@PersonID
                                   ,@CreatedByUserID
                                   ,@CreatedDate);
                                SELECT SCOPE_IDENTITY();

";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@CreatedDate", CreatedDate);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {

                    newDriverID = InsertedID;


                }
            }

            catch (Exception ex)
            {
 
            }
            finally
            {
                connection.Close();
            }

            return newDriverID;
        }

        public static bool GetDriverByPersonID(int PersonID, ref int DriverID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                                SELECT * [DriverID]
                                      ,[PersonID]
                                      ,[CreatedByUserID]
                                      ,[CreatedDate]
                                  FROM [DVLD].[dbo].[Drivers]
                                  WHERE PersonID = @PersonID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    DriverID = (int)(reader["DriverID"]);
                    CreatedByUserID = (int)(reader["CreatedByUserID"]);
                    CreatedDate = (DateTime)(reader["CreatedDate"]);
                    IsFound = true;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                // Handle exception
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }

        public static bool CheckIfPersonIsDriver(int PersonID)
        {
            bool IsDriver = false;
            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                                SELECT COUNT(*) FROM [DVLD].[dbo].[Drivers]
                                WHERE PersonID = @PersonID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                int count = (int)command.ExecuteScalar();
                if (count > 0)
                {
                    IsDriver = true;
                }
            }
            catch (Exception ex)
            {
                // Handle exception
            }
            finally
            {
                connection.Close();
            }

            return IsDriver;
        }
    }
}