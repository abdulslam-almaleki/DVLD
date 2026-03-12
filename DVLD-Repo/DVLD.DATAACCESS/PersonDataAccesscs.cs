using DataAccessSettings;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD.DataAccess
{
    public static class PersonDataAccess
    {
        public static bool FindByNo(ref int ID, string NationalNo, ref string FirstName, ref string SecondName,
                                   ref string ThirdName, ref string LastName, ref DateTime DateOfBirth,
                                   ref int Gendor, ref string Address, ref string Phone, ref string Email,
                                   ref int NationalityCountryID, ref string ImagePath)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = "SELECT * FROM People WHERE NationalNo= @NationalNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    ID = (int)reader["PersonID"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = (string)reader["ThirdName"];
                    LastName = (string)reader["LastName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gendor = (byte)reader["Gendor"];
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];
                    Email = (string)reader["Email"];
                    NationalityCountryID = (int)reader["NationalityCountryID"];
                    ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : "";
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }
        public static bool GetPeopleInfoByID(int PersonID, ref string NationalNo, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref int Gendor, ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString))
            {
                string query = "SELECT * FROM People WHERE PersonID = @PersonID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@PersonID", PersonID);
                try
                {
                    connection.Open(); SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        isFound = true;
                        NationalNo = (string)reader["NationalNo"];
                        FirstName = (string)reader["FirstName"];
                        SecondName = (string)reader["SecondName"];
                        ThirdName = reader["ThirdName"] != DBNull.Value ? (string)reader["ThirdName"] : default(string);
                        LastName = (string)reader["LastName"];
                        DateOfBirth = (DateTime)reader["DateOfBirth"];
                        Gendor = (byte)reader["Gendor"];
                        Address = (string)reader["Address"];
                        Phone = (string)reader["Phone"];
                        Email = reader["Email"] != DBNull.Value ? (string)reader["Email"] : default(string);
                        NationalityCountryID = (int)reader["NationalityCountryID"];
                        ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : default(string);
                    }
                    reader.Close();
                }
                catch { isFound = false; }
            }
            return isFound;
        }

        public static int AddNew(string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName, DateTime DateOfBirth, int Gendor, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            int ID = -1;
            using (SqlConnection conn = new SqlConnection(ConnectionString.ConnectingString))
            {
                string q = @"INSERT INTO People (NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,Gendor,Address,Phone,Email,NationalityCountryID,ImagePath) VALUES (@NationalNo,@FirstName,@SecondName,@ThirdName,@LastName,@DateOfBirth,@Gendor,@Address,@Phone,@Email,@NationalityCountryID,@ImagePath); SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@NationalNo", (object)NationalNo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FirstName", (object)FirstName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SecondName", (object)SecondName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ThirdName", (object)ThirdName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastName", (object)LastName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateOfBirth", (object)DateOfBirth ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Gendor", (object)Gendor ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Address", (object)Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", (object)Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NationalityCountryID", (object)NationalityCountryID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ImagePath", (object)ImagePath ?? DBNull.Value);
                try { conn.Open(); object res = cmd.ExecuteScalar(); if (res != null && int.TryParse(res.ToString(), out int insID)) ID = insID; } catch { }
            }
            return ID;
        }

        public static bool Update(int PersonID, string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName, DateTime DateOfBirth, int Gendor, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            int rows = 0;
            using (SqlConnection conn = new SqlConnection(ConnectionString.ConnectingString))
            {
                string q = "UPDATE People SET NationalNo=@NationalNo,FirstName=@FirstName,SecondName=@SecondName,ThirdName=@ThirdName,LastName=@LastName,DateOfBirth=@DateOfBirth,Gendor=@Gendor,Address=@Address,Phone=@Phone,Email=@Email,NationalityCountryID=@NationalityCountryID,ImagePath=@ImagePath WHERE PersonID=@PersonID";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@PersonID", (object)PersonID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NationalNo", (object)NationalNo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FirstName", (object)FirstName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SecondName", (object)SecondName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ThirdName", (object)ThirdName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastName", (object)LastName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateOfBirth", (object)DateOfBirth ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Gendor", (object)Gendor ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Address", (object)Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", (object)Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NationalityCountryID", (object)NationalityCountryID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ImagePath", (object)ImagePath ?? DBNull.Value);
                try { conn.Open(); rows = cmd.ExecuteNonQuery(); } catch { return false; }
            }
            return rows > 0;
        }

        public static DataTable GetAll()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnectionString.ConnectingString))
            {
                SqlCommand cmd = new SqlCommand(@"SELECT 
    PersonID,
    NationalNo,
    FirstName,
    SecondName,
    ThirdName,
    LastName,
    CASE 
        WHEN Gendor = 0 THEN 'Female'
        WHEN Gendor = 1 THEN 'Male'
    END AS Gendor,
    DateOfBirth,
    C.CountryName,
    Phone,
    Email
FROM People P
INNER JOIN Countries C
    ON P.NationalityCountryID = C.CountryID;", conn);
                try
                {
                    conn.Open(); SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows) dt.Load(reader); reader.Close();
                }
                catch
                {
                }
            }
            return dt;
        }

        public static bool Delete(int PersonID) { int rows = 0; using (SqlConnection conn = new SqlConnection(ConnectionString.ConnectingString)) { SqlCommand cmd = new SqlCommand("DELETE FROM People WHERE PersonID=@PersonID", conn); cmd.Parameters.AddWithValue("@PersonID", PersonID); try { conn.Open(); rows = cmd.ExecuteNonQuery(); } catch { } } return rows > 0; }

        public static bool IsPersonExist(int PersonID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = "SELECT Found=1 FROM People WHERE PersonID = @PersonID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
                reader.Close();
            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }


        public static bool IsPersonExist(string NationalNo)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = "SELECT Found=1 FROM People WHERE NationalNo = @NationalNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
                reader.Close();
            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

    }
}