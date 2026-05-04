using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DataLayer
{
    public class ClsTestsAndAppointmentsData
    {

        public static int AddNewAppointment(int TestTypeID, DateTime AppointmentDate,
int LocalDrivingLicenseApplicationID, decimal PaidFees,
int CreatedByUserID, bool IsLocked)
        {


            int TestAppointmentID = -1;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                          INSERT INTO [dbo].[TestAppointments]
           ([TestTypeID]
           ,[LocalDrivingLicenseApplicationID]
           ,[AppointmentDate]
           ,[PaidFees]
           ,[CreatedByUserID]
           ,[IsLocked])
     VALUES
                                   (@TestTypeID,@LocalDrivingLicenseApplicationID,@AppointmentDate,@PaidFees,@CreatedByUserID,@IsLocked);
                            SELECT SCOPE_IDENTITY();
                            
                            ";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@IsLocked", IsLocked);


            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    TestAppointmentID = InsertedID;







                }



            }
            catch (Exception ex)
            {


                Console.WriteLine("ERROR :" + ex.Message);

            }


            finally
            {

                connection.Close();


            }

            return TestAppointmentID;
        }

        public static bool UpdateAppointmentDate(int TestAppointmentID, DateTime NewAppointmentDate , bool IsLocked = true)
        {
            int RawAffected = 0;
            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                                UPDATE [DVLD].[dbo].[TestAppointments]
                                   SET [AppointmentDate] = @NewAppointmentDate
                                   ,   [IsLocked] = @IsLocked

                                  Where TestAppointmentID = @TestAppointmentID; ";



            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@NewAppointmentDate", NewAppointmentDate);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            if (IsLocked != null) {

                command.Parameters.AddWithValue("@IsLocked", IsLocked);

            }
           



            try
            {
                connection.Open();
                RawAffected = command.ExecuteNonQuery();




            }
            catch (Exception ex)
            {


                Console.WriteLine("ERROR :" + ex.Message);
                return false;
            }


            finally
            {

                connection.Close();


            }

            return (RawAffected > 0);


        }

        public static int GetTrailsByTestIDAndLDLAppID(int TestTypeID, int LocalDrivingLicenseApplicationID)
        {
            int Trails = 0;
            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                                SELECT COUNT(*) AS Trails
                                   FROM [DVLD].[dbo].[TestAppointments]
                                  Where TestTypeID = @TestTypeID AND LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;
";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int Count))
                {
                    Trails = Count;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR :" + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return Trails;
        }


        public static bool FindAppointmentByID(int TestAppointmentID, ref int TestTypeID, ref int LocalDrivingLicenseApplicationID, ref DateTime AppointmentDate, ref decimal PaidFees, ref int CreatedByUserID, ref bool IsLocked)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                                SELECT  *
                                   FROM [DVLD].[dbo].[TestAppointments]
                                  Where TestAppointmentID = @TestAppointmentID;";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    TestTypeID = (int)reader["TestTypeID"];
                    LocalDrivingLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                    AppointmentDate = (DateTime)reader["AppointmentDate"];
                    PaidFees = (decimal)reader["PaidFees"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    IsLocked = (bool)reader["IsLocked"];
                    IsFound = true;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR :" + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }

        public static decimal GetFeesByTestType(int TestTypeID)
        {

            decimal TestFees = 0;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                                SELECT [TestTypeFees]
                                   FROM [DVLD].[dbo].[TestTypes]
                                  Where TestTypeID = @TestTypeID;
";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    TestFees = (decimal)(reader["TestTypeFees"]);

                }
                reader.Close();

            }
            catch (Exception ex)
            {


                Console.WriteLine("ERROR :" + ex.Message);

            }


            finally
            {

                connection.Close();


            }

            return TestFees;

        }

   
        public static DataTable GetAppointmentsListByLocalDrivingLicenseApplicationIDandTestTypeID(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                                SELECT  TA.TestAppointmentID, TT.TestTypeTitle, TA.AppointmentDate, TA.PaidFees, TA.IsLocked
                                   FROM [DVLD].[dbo].[TestAppointments] TA
                                   INNER JOIN [DVLD].[dbo].[TestTypes] TT ON TA.TestTypeID = TT.TestTypeID
                                  Where TA.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID AND TA.TestTypeID = @TestTypeID;";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR :" + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return dt;

        }


        /*
         
         SELECT TOP (1000) [TestID]
      ,[TestAppointmentID]
      ,[TestResult]
      ,[Notes]
      ,[CreatedByUserID]
  FROM [DVLD].[dbo].[Tests]
         */
        public static int AddNewTest(int TestAppointmentID, bool TestResult, int CreatedByUserID, string Notes)
        {


            int TestID = -1;
            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                                      INSERT INTO [dbo].[Tests]
                       ([TestAppointmentID]
                       ,[TestResult]
                       ,[Notes]
                       ,[CreatedByUserID])

                        VALUES
                        (@TestAppointmentID,@TestResult,@Notes,@CreatedByUserID);
                        SELECT SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue("@TestResult", TestResult);

            if (Notes == null)
            {
                command.Parameters.AddWithValue("@Notes", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@Notes", Notes);
            }
          
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            
            try
            {
                connection.Open();
                int result = Convert.ToInt32(command.ExecuteScalar());
                if (result > 0)
                {
                    TestID = result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR :" + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return TestID;





        }





    }
    
}
