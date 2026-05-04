using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DataLayer
{
    public class ClsLApplicationsData
    {

        public static int AddNewApplication(int ApplicantPersonID, DateTime ApplicationDate,
     int ApplicationTypeID, int ApplicationStatus, DateTime LastStatusDate, decimal PaidFees,
     int CreatedByUserID , int LicenseClassID = -1)
        {


            int ApplicationID = -1;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                            INSERT INTO [DVLD].[dbo].[Applications]
                            
                                   ([ApplicantPersonID],[ApplicationDate],[ApplicationTypeID],[ApplicationStatus],[LastStatusDate],[PaidFees],[CreatedByUserID])
                            VALUES
                                   (@ApplicantPersonID,@ApplicationDate,@ApplicationTypeID,@ApplicationStatus,@LastStatusDate,@PaidFees,@CreatedByUserID);
                            SELECT SCOPE_IDENTITY();
                            
                            ";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);


            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    ApplicationID = InsertedID;
                    if (LicenseClassID != -1) {


                  
                        string Query2 = @"
                                        INSERT INTO [DVLD].[dbo].[LocalDrivingLicenseApplications]
                                            ([ApplicationID], [LicenseClassID])
                                        VALUES
                                            (@ApplicationID, @LicenseClassID);
                            
                            ";
                        SqlCommand command2 = new SqlCommand(Query2, connection);

                        command2.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                        command2.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

                        command2.ExecuteNonQuery();

                    }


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

            return ApplicationID;
        }

        public static bool FindApplicationByID( int ApplicationID ,ref int ApplicantPersonID, ref DateTime ApplicationDate,
    ref int ApplicationTypeID, ref int ApplicationStatus, ref DateTime LastStatusDate, ref decimal PaidFees,
    ref int CreatedByUserID)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                                SELECT 
                                      [ApplicantPersonID]
                                      ,[ApplicationDate]
                                      ,[ApplicationTypeID]
                                      ,[ApplicationStatus]
                                      ,[LastStatusDate]
                                      ,[PaidFees]
                                      ,[CreatedByUserID]
                                  FROM [DVLD].[dbo].[Applications]
                                  Where [ApplicationID] = @ApplicationID

";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    ApplicantPersonID = Convert.ToInt32(reader["ApplicantPersonID"]);
                    ApplicationDate = Convert.ToDateTime(reader["ApplicationDate"]);
                    ApplicationTypeID = Convert.ToInt32(reader["ApplicationTypeID"]);
                    ApplicationStatus = Convert.ToInt32(reader["ApplicationStatus"]);
                    LastStatusDate = Convert.ToDateTime(reader["LastStatusDate"]);
                    PaidFees = Convert.ToDecimal(reader["PaidFees"]);
                    CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
          


                    IsFound = true;

                }
                reader.Close();

            }
            catch (Exception ex)
            {


                 Console.WriteLine("ERROR :" + ex.Message);
                IsFound = false;
            }


            finally
            {

                connection.Close();


            }

            return IsFound;

        }

        public static bool UpdateApplication(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate,
         int ApplicationTypeID, int ApplicationStatus, DateTime LastStatusDate, decimal PaidFees,
         int CreatedByUserID)
        {


            int RawAffected = 0;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                            UPDATE [dbo].[Applications]
                               SET [ApplicantPersonID] = @ApplicantPersonID
                                  ,[ApplicationDate] = @ApplicationDate
                                  ,[ApplicationTypeID] = @ApplicationTypeID
                                  ,[ApplicationStatus] = @ApplicationStatus
                                  ,[LastStatusDate] = @LastStatusDate
                                  ,[PaidFees] = @PaidFees
                                  ,[CreatedByUserID] = @CreatedByUserID
                             WHERE ApplicationID = @ApplicationID

                            ";




            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);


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


        public static decimal GetFeesByLicenseType(int LicenseClassID)
        {

            decimal ClassFees = 0;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                                SELECT [ClassFees]
                                  FROM [DVLD].[dbo].[LicenseClasses]
                                  Where LicenseClassID = @LicenseClassID;
";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    ClassFees = (decimal)(reader["ClassFees"]);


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

            return ClassFees;

        }

        public static bool ChangeApplicationStatus(int ApplicationID, int NewStatus, DateTime StatusDate)
        {

            bool isUpdated = false;
            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                            UPDATE [DVLD].[dbo].[Applications]
                               SET [ApplicationStatus] = @NewStatus
                                  ,[LastStatusDate] = @StatusDate
                             WHERE ApplicationID = @ApplicationID
                            ";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@NewStatus", NewStatus);
            command.Parameters.AddWithValue("@StatusDate", StatusDate);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();
                command.ExecuteNonQuery();
                isUpdated = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR :" + ex.Message);
                isUpdated = false;
            }
            finally
            {
                connection.Close();
            }
            return isUpdated;
        }

        //---------------------------------------------------------------------------------//

        public static DataTable GetLocalDriverLicenseApplications()
        {


            DataTable Dt = new DataTable();


            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                            SELECT TOP (1000) [LocalDrivingLicenseApplicationID]
                                  ,[ClassName]
                                  ,[NationalNo]
                                  ,[FullName]
                                  ,[ApplicationDate]
                                  ,[PassedTestCount]
                                  ,[Status]
                              FROM [DVLD].[dbo].[LocalDrivingLicenseApplications_View]



";




            SqlCommand command = new SqlCommand(Query, connection);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.HasRows)
                {

                    Dt.Load(reader);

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
            return Dt;
        }




        public static bool GetLDLInfoByLDLAppID(ref int ApplicationID,  int LocalDrivingLicenseApplicationID, ref string Fullname, ref string ClassName, ref string NationalNo, ref DateTime Applicationdate,
          ref int PassedTestCount , ref string Status, ref DateTime LastStatusDate, ref decimal ClassFees, ref string ApplicationTypeTitle, ref int CreatedByUserID, ref string UserName)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                                SELECT  [LocalDrivingLicenseApplicationID]
                                      ,[FullName]
                                      ,[ClassName]
                                      ,[NationalNo]
                                      ,[ApplicationDate]
                                      ,[PassedTestCount]
                                      ,[Status]
                                      ,[LastStatusDate]
                                      ,[ClassFees]
                                      ,[ApplicationID]
                                      ,[ApplicationTypeTitle]
                                      ,[CreatedByUserID]
                                      ,[UserName]
                                  FROM [DVLD].[dbo].[LocalDrivingLicenseApplications_View]
                                  Where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID


";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    Fullname = (string)(reader["FullName"]);
                    NationalNo = (string)(reader["NationalNo"]);
                    Applicationdate = (DateTime)(reader["ApplicationDate"]);
                    PassedTestCount = (int)(reader["PassedTestCount"]);
                    Status = (string)(reader["Status"]);
                    LastStatusDate = (DateTime)(reader["LastStatusDate"]);
                    ClassFees = (decimal)(reader["ClassFees"]);
                    ApplicationTypeTitle = (string)(reader["ApplicationTypeTitle"]);
                    CreatedByUserID = (int)(reader["CreatedByUserID"]);
                    UserName = (string)(reader["UserName"]);
                    ApplicationID  = (int)(reader["ApplicationID"]);
                    ClassName = (string)(reader["ClassName"]);




                    IsFound = true;

                }
                reader.Close();

            }
            catch (Exception ex)
            {


                Console.WriteLine("ERROR :" + ex.Message);
                IsFound = false;
            }


            finally
            {

                connection.Close();


            }

            return IsFound;

        }


 
        public static bool FindLicenseClassIDByLDLAppID(int LocalDrivingLicenseApplicationID, ref int LicenseClassID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                               SELECT [LicenseClassID]
                                 FROM [DVLD].[dbo].[LocalDrivingLicenseApplications]
                                 Where [LocalDrivingLicenseApplicationID] = @LocalDrivingLicenseApplicationID


";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);



            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    LicenseClassID = (int)(reader["LicenseClassID"]);





                    IsFound = true;

                }
                reader.Close();

            }
            catch (Exception ex)
            {


                Console.WriteLine("ERROR :" + ex.Message);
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

