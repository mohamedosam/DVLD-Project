using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Security.Policy;
using System.Dynamic;
using System.Security.Permissions;

namespace DataLayer
{
    public class ClsLicenseData
    {


        public static bool GetLicenseByID(int LicenseID, ref int ApplicationID, ref int DriverID, ref int LicenseClass, ref DateTime IssueDate, ref DateTime ExpirationDate, ref string Notes, ref decimal PaidFees, ref bool IsActive, ref int IssueReason, ref int CreatedByUserID)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"SELECT [LicenseID]
                                  ,[ApplicationID]
                                  ,[DriverID]
                                  ,[LicenseClass]
                                  ,[IssueDate]
                                  ,[ExpirationDate]
                                  ,[Notes]
                                  ,[PaidFees]
                                  ,[IsActive]
                                  ,[IssueReason]
                                  ,[CreatedByUserID]
                              Where [LicenseID] = @LicenseID";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    LicenseID = (int)(reader["LicenseID"]);
                    ApplicationID = (int)(reader["ApplicationID"]);
                    DriverID = (int)(reader["DriverID"]);
                    LicenseClass = (int)(reader["LicenseClass"]);
                    IssueDate = (DateTime)(reader["IssueDate"]);
                    ExpirationDate = (DateTime)(reader["ExpirationDate"]);
                    Notes = (string)(reader["Notes"]);
                    PaidFees = (decimal)(reader["PaidFees"]);
                    IsActive = (bool)(reader["IsActive"]);
                    IssueReason = (int)(reader["IssueReason"]);
                    CreatedByUserID = (int)(reader["CreatedByUserID"]);
                 
                  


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
        public static int AddNewLicense(int ApplicationID, int DriverID, int LicenseClass, DateTime IssueDate, DateTime ExpirationDate, string Notes, decimal PaidFees, bool IsActive, int IssueReason, int CreatedByUserID)
        {
          int LicenseID = 0;


            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"INSERT INTO Licenses (ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID) " +
                "VALUES (@ApplicationID, @DriverID, @LicenseClass, @IssueDate, @ExpirationDate, @Notes, @PaidFees, @IsActive, @IssueReason, @CreatedByUserID); " +
                "SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            if (Notes == null || Notes.Trim() == "")
                command.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Notes", Notes);

            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {

                    LicenseID = InsertedID;


                }


            }
            catch (Exception ex)
            {


                // Console.WriteLine("ERROR :" + ex.Message);

            }


            finally
            {

                connection.Close();


            }

            return LicenseID;
        }

        //public static bool CheckIfDriverHasActiveLicense(int DriverID)
        //{
           
            

        //}

        public static DateTime GetExpirationDateByLicenseClass(int LicenseClass , DateTime IssueDate)
        {
            DateTime ExpirationDate = DateTime.MinValue;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);

                        string Query = @"SELECT DefaultValidityLength FROM LicenseClasses WHERE LicenseClassID = @LicenseClassID";

                        SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClass);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    ExpirationDate = IssueDate.AddYears(Convert.ToInt32(reader["DefaultValidityLength"]));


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

            return ExpirationDate;

        



    }

}
}
