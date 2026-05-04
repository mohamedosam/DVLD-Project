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
    public class ClsPersonsData
    {

        public static bool GetPersonInfoByID(int PersonID, ref string NationalNo, ref string Firstname,
            ref string SecondName, ref string ThirdName, ref string Lastname, ref bool Gender,
            ref string Email, ref string Phone, ref string Address, ref DateTime DateOfBirth,
            ref int NationalityCountryID, ref string ImagePath)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"SELECT [PersonID]
                                  ,[NationalNo]
                                  ,[FirstName]
                                  ,[SecondName]
                                  ,[ThirdName]
                                  ,[LastName]
                                  ,[DateOfBirth]
                                  ,[Gendor]
                                  ,[Address]
                                  ,[Phone]
                                  ,[Email]
                                  ,[NationalityCountryID]
                                  ,[ImagePath]
                              FROM [DVLD].[dbo].[People]
                              Where [PersonID] = @PersonID";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    PersonID = (int)(reader["PersonID"]);
                    NationalNo = (string)(reader["NationalNo"]);
                    Firstname = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = (string)reader["ThirdName"];
                    Gender = Convert.ToBoolean(reader["Gendor"]);
                    Lastname = (string)reader["LastName"];
                    Email = (string)reader["Email"];
                    Phone = (string)reader["Phone"];
                    Address = (string)reader["Address"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    NationalityCountryID = (int)reader["NationalityCountryID"];

                    if (reader["ImagePath"] != DBNull.Value)
                    {

                        ImagePath = (string)reader["ImagePath"];
                    }
                    else
                    {

                        ImagePath = string.Empty;


                    }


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
        public static int AddNewPerson(string NationalNo, string Firstname,
             string SecondName, string ThirdName, string Lastname, bool Gender,
             string Email, string Phone, string Address, DateTime DateOfBirth,
             int NationalityCountryID, string ImagePath)
        {


            int PersonID = -1;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                            INSERT INTO [dbo].[People]
                            
                                   ([NationalNo],[FirstName],[SecondName],[ThirdName],[Gendor],[LastName],[Email],[Phone],[Address],[DateOfBirth],[NationalityCountryID],[ImagePath])
                            VALUES
                                   (@NationalNo,@FirstName,@SecondName,@ThirdName,@Gender,@LastName,@Email,@Phone,@Address,@DateOfBirth,@NationalityCountryID,@ImagePath);
                            SELECT SCOPE_IDENTITY();
                            ";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", Firstname);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", ThirdName);
            command.Parameters.AddWithValue("@Gender", Gender);
            command.Parameters.AddWithValue("@LastName", Lastname);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);


            if (ImagePath == null || ImagePath == string.Empty)
            {
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@ImagePath", ImagePath);

            }


            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {

                    PersonID = InsertedID;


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

            return PersonID;
        }
        public static bool UpdatePerson(int ID, string NationalNo, string Firstname,
             string SecondName, string ThirdName, string Lastname, bool Gender,
             string Email, string Phone, string Address, DateTime DateOfBirth,
             int NationalityCountryID, string ImagePath)
        {


            int RawAffected = 0;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                            UPDATE [dbo].[People]
                               SET [FirstName] = @FirstName
                                  ,[NationalNo] = @NationalNo
                                  ,[SecondName] = @SecondName
                                  ,[ThirdName] = @ThirdName
                                  ,[LastName] = @LastName
                                  ,[Gendor] = @Gender
                                  ,[Email] = @Email
                                  ,[Phone] = @Phone
                                  ,[Address] = @Address
                                  ,[DateOfBirth] = @DateOfBirth
                                  ,[NationalityCountryID] = @NationalityCountryID
                                  ,[ImagePath] = @ImagePath
                             WHERE PersonID = @PersonID

                            ";




            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@PersonID", ID);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", Firstname);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", ThirdName);
            command.Parameters.AddWithValue("@Gender", Gender);
            command.Parameters.AddWithValue("@LastName", Lastname);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);



            if (ImagePath == null || ImagePath == string.Empty)
            {
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@ImagePath", ImagePath);

            }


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
        public static bool DeletePerson(int ID)
        {


            int RawAffected = 0;

            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"
                             DELETE FROM [dbo].[People]
		                            WHERE PersonID = @PersonID

                            ";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@PersonID", ID);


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
        public static DataTable GetPersonsList()
        {


            DataTable Dt = new DataTable();


            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = @"SELECT dbo.People.PersonID
, dbo.People.NationalNo
, dbo.People.FirstName
, dbo.People.SecondName
, dbo.People.ThirdName
, dbo.People.LastName
, dbo.People.DateOfBirth
, 
CASE 
    WHEN Gendor = 0 THEN 'Male'
    WHEN Gendor = 1 THEN 'Female'
	END AS Gendor
, dbo.People.Address
,dbo.People.Phone
,dbo.People.Email
,dbo.Countries.CountryName
FROM dbo.People INNER JOIN
                         dbo.Countries ON dbo.People.NationalityCountryID = dbo.Countries.CountryID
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
        public static bool IsPersonExist(int ID)
        {
            bool IsFound = false;


            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = "Select Found = 1 From People WHERE PersonID = @PersonID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", ID);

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
        public static bool IsNationalNumberExist(string NationalNo)
        {
            bool IsFound = false;


            SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
            string Query = "Select Found = 1 From People WHERE NationalNo = @NationalNo";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);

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


        public static bool GetPersonInfoByAnyThing(string SearchBy, string SearchText, ref int PersonID)
        {
            {

                bool IsFound = false;

                SqlConnection connection = new SqlConnection(ClsDataLayerSettings.ConnectionString);
                string Query = @"SELECT [PersonID]
                                  
                              FROM [DVLD].[dbo].[People]
                              Where 1 = 1 ";

                SqlCommand command = new SqlCommand(Query, connection);

                switch (SearchBy)
                {

                    case "FirstName":
                        Query += "AND FirstName = @FirstName";
                        command.CommandText = Query;
                        command.Parameters.AddWithValue("@FirstName", SearchText);
                        break;
                    case "NationalNo":
                        Query += "AND NationalNo = @NationalNo";
                        command.CommandText = Query;
                        command.Parameters.AddWithValue("@NationalNo", SearchText);
                        break;

                    case "SecondName":
                        Query += "AND SecondName = @SecondName";
                        command.CommandText = Query;
                        command.Parameters.AddWithValue("@SecondName", SearchText);
                        break;

                    case "ThirdName":
                        Query += "AND ThirdName = @ThirdName";
                        command.CommandText = Query;
                        command.Parameters.AddWithValue("@ThirdName", SearchText);
                        break;

                    case "LastName":
                        Query += "AND LastName = @LastName";
                        command.CommandText = Query;
                        command.Parameters.AddWithValue("@LastName", SearchText);
                        break;
                    case "DateOfBirth":
                        Query += "AND DateOfBirth = @DateOfBirth";
                        command.CommandText = Query;
                        command.Parameters.AddWithValue("@DateOfBirth", SearchText);
                        break;
                    case "Gendor":
                        Query += "AND Gendor = @Gendor";
                        command.CommandText = Query;
                        command.Parameters.AddWithValue("@Gendor", SearchText);
                        break;
                    case "Address":
                        Query += "AND Address = @Address";
                        command.CommandText = Query;
                        command.Parameters.AddWithValue("@Address", SearchText);
                        break;
                    case "Phone":
                        Query += "AND Phone = @Phone";
                        command.CommandText = Query;
                        command.Parameters.AddWithValue("@Phone", SearchText);
                        break;
                    case "Email":
                        Query += "AND Email = @Email";
                        command.CommandText = Query;
                        command.Parameters.AddWithValue("@Email", SearchText);
                        break;


                };


                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {

                        PersonID = (int)(reader["PersonID"]);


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
}




