using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class ClsUsersData
    {

        public static bool GetUserInfoByID(int UserID, ref int PersonID, ref string UserName,
            ref string Password, ref bool IsActive)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"SELECT [UserID]
                                  ,[PersonID]
                                  ,[UserName]
                                  ,[Password]
                                  ,[IsActive]
                              FROM [DVLD].[dbo].[Users]
                              Where [UserID] = @UserID";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    UserID = (int)(reader["UserID"]);
                    PersonID = (int)(reader["PersonID"]);
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
                   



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

        public static bool GetUserInfoByUsername(ref int UserID, ref int PersonID,  string UserName,
    ref string Password, ref bool IsActive)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"SELECT [UserID]
                                  ,[PersonID]
                                  ,[UserName]
                                  ,[Password]
                                  ,[IsActive]
                              FROM [DVLD].[dbo].[Users]
                              Where [UserName] = @UserName";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    UserID = (int)(reader["UserID"]);
                    PersonID = (int)(reader["PersonID"]);
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];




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

        public static int AddNewUser(int PersonID,  string UserName,
             string Password,  bool IsActive)
        {


            int UserID = -1;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                            INSERT INTO [dbo].[Users]
                            
                                   ([PersonID],[UserName],[Password],[IsActive])
                            VALUES
                                   (@PersonID,@UserName,@Password,@IsActive);
                            SELECT SCOPE_IDENTITY();
                            ";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@PersonID", PersonID);



            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {

                    UserID = InsertedID;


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

            return UserID;
        }
        public static bool UpdateUser(int UserID,int PersonID, string UserName,
             string Password, bool IsActive)
        {


            int RawAffected = 0;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                            UPDATE [dbo].[Users]
                               SET [PersonID] = @PersonID
                                  ,[UserName] = @UserName
                                  ,[Password] = @Password
                                  ,[IsActive] = @IsActive
                                 
                             WHERE UserID = @UserID

                            ";




            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@UserID", UserID);



            try
            {
                connection.Open();
                RawAffected = command.ExecuteNonQuery();




            }
            catch (Exception ex)
            {


                // Console.WriteLine("ERROR :" + ex.Message);
                return false;
            }


            finally
            {

                connection.Close();


            }

            return (RawAffected > 0);


        }
        public static bool DeleteUser(int ID)
        {


            int RawAffected = 0;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                             DELETE FROM [dbo].[Users]
		                            WHERE UserID = @UserID

                            ";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@UserID", ID);


            try
            {
                connection.Open();
                RawAffected = command.ExecuteNonQuery();




            }
            catch (Exception ex)
            {


                // Console.WriteLine("ERROR :" + ex.Message);
            }


            finally
            {

                connection.Close();


            }

            return (RawAffected > 0);


        }
        public static DataTable GetUsersList()
        {


            DataTable Dt = new DataTable();


            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"

                                SELECT [UserID]
                                      ,[PersonID]
                                      ,[UserName]
                                      ,[IsActive]
                                  FROM [DVLD].[dbo].[Users]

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


                // Console.WriteLine("ERROR :" + ex.Message);

            }


            finally
            {

                connection.Close();


            }
            return Dt;
        }
        public static bool IsUserExist(int ID)
        {
            bool IsFound = false;


            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = "Select Found = 1 From Users WHERE UserID = @UserID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                IsFound = reader.HasRows;
            }
            catch (Exception ex)
            {


                // Console.WriteLine("ERROR :" + ex.Message);

            }


            finally
            {

                connection.Close();


            }
            return IsFound;
        }
        public static bool IsUserExist(string Username)
        {
            bool IsFound = false;


            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = "Select Found = 1 From Users WHERE Username = @Username";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@Username", Username);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                IsFound = reader.HasRows;
            }
            catch (Exception ex)
            {


                // Console.WriteLine("ERROR :" + ex.Message);

            }


            finally
            {

                connection.Close();


            }
            return IsFound;
        }

    }
}

