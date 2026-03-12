using DataAccessSettings;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD.DataAccess
{
    public static class LicenseDataAccess
    {
        public static bool FindByID(int LicenseID, ref int ApplicationID, ref int DriverID,
                                   ref int LicenseClass, ref DateTime IssueDate,
                                   ref DateTime ExpirationDate, ref string Notes, ref decimal Fees,
                                   ref bool IsActive, ref int IssueReason, ref int CreatedByUserID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = "SELECT * FROM Licenses WHERE LicenseID = @LicenseID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    ApplicationID = (int)reader["ApplicationID"];
                    DriverID = (int)reader["DriverID"];
                    LicenseClass = (int)reader["LicenseClass"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];
                    Notes = reader["Notes"] != DBNull.Value ? (string)reader["Notes"] : "";
                    Fees = (decimal)reader["PaidFees"];
                    IsActive = (bool)reader["IsActive"];
                    IssueReason = (byte)reader["IssueReason"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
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

        public static bool FindByApplicationID(int ApplicationID, ref int LicenseID, ref int DriverID,
                                              ref int LicenseClass, ref DateTime IssueDate,
                                              ref DateTime ExpirationDate, ref string Notes, ref decimal Fees,
                                              ref bool IsActive, ref int IssueReason, ref int CreatedByUserID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = "SELECT * FROM Licenses WHERE ApplicationID = @ApplicationID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    LicenseID = (int)reader["LicenseID"];
                    DriverID = (int)reader["DriverID"];
                    LicenseClass = (int)reader["LicenseClass"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];
                    Notes = reader["Notes"] != DBNull.Value ? (string)reader["Notes"] : "";
                    Fees = (Decimal)reader["PaidFees"];
                    IsActive = (bool)reader["IsActive"];
                    IssueReason = (byte)reader["IssueReason"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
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

        public static bool FindByDriverID(int DriverID, ref int LicenseID, ref int ApplicationID,
                                         ref int LicenseClass, ref DateTime IssueDate,
                                         ref DateTime ExpirationDate, ref string Notes, ref decimal Fees,
                                         ref bool IsActive, ref int IssueReason, ref int CreatedByUserID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = "SELECT * FROM Licenses WHERE DriverID = @DriverID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    LicenseID = (int)reader["LicenseID"];
                    ApplicationID = (int)reader["ApplicationID"];
                    LicenseClass = (int)reader["LicenseClass"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];
                    Notes = reader["Notes"] != DBNull.Value ? (string)reader["Notes"] : "";
                    Fees = (decimal)reader["Fees"];
                    IsActive = (bool)reader["IsActive"];
                    IssueReason = (int)reader["IssueReason"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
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

        public static int AddNew(int ApplicationID, int DriverID, int LicenseClass,
                                DateTime IssueDate, DateTime ExpirationDate, string Notes,
                                decimal PaidFees, bool IsActive, int IssueReason, int CreatedByUserID)
        {
            int LicenseID = -1;
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = @"INSERT INTO Licenses (ApplicationID, DriverID, LicenseClass, IssueDate, 
                            ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID)
                            VALUES (@ApplicationID, @DriverID, @LicenseClass, @IssueDate, 
                                    @ExpirationDate, @Notes, @PaidFees, @IsActive, @IssueReason, @CreatedByUserID);
                            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);

            if (Notes == "")
            {
                command.Parameters.AddWithValue("@Notes", DBNull.Value);
            }
            else
            { command.Parameters.AddWithValue("@Notes", Notes); }
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LicenseID = insertedID;
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return LicenseID;
        }

        public static bool Update(int LicenseID, int ApplicationID, int DriverID, int LicenseClass,
                                 DateTime IssueDate, DateTime ExpirationDate, string Notes,
                                 decimal Fees, bool IsActive, int IssueReason, int CreatedByUserID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = @"UPDATE Licenses  
                            SET ApplicationID = @ApplicationID, 
                                DriverID = @DriverID, 
                                LicenseClass = @LicenseClass, 
                                IssueDate = @IssueDate,
                                ExpirationDate = @ExpirationDate,
                                Notes = @Notes,
                                Fees = @Fees,
                                IsActive = @IsActive,
                                IssueReason = @IssueReason,
                                CreatedByUserID = @CreatedByUserID
                            WHERE LicenseID = @LicenseID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            if (Notes == "")
            {
                command.Parameters.AddWithValue("@Notes", DBNull.Value);
            }
            else
            { command.Parameters.AddWithValue("@Notes", Notes); }
            command.Parameters.AddWithValue("@Fees", Fees);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);
        }

        public static DataTable GetAll()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = @"SELECT L.LicenseID, L.ApplicationID, L.DriverID, 
                                   P.FirstName + ' ' + P.LastName as DriverName,
                                   LC.ClassName as LicenseClass,
                                   L.IssueDate, L.ExpirationDate, L.Fees,
                                   CASE WHEN L.IsActive = 1 THEN 'Active' ELSE 'Inactive' END as Status,
                                   CASE 
                                       WHEN L.IssueReason = 1 THEN 'First Time'
                                       WHEN L.IssueReason = 2 THEN 'Renew'
                                       WHEN L.IssueReason = 3 THEN 'Replacement for Damaged'
                                       WHEN L.IssueReason = 4 THEN 'Replacement for Lost'
                                       ELSE 'Unknown'
                                   END as IssueReason,
                                   U.Username as CreatedBy
                            FROM Licenses L
                            JOIN Drivers D ON L.DriverID = D.DriverID
                            JOIN People P ON D.PersonID = P.PersonID
                            JOIN LicenseClasses LC ON L.LicenseClass = LC.LicenseClassID
                            JOIN Users U ON L.CreatedByUserID = U.UserID";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        public static DataTable GetActiveLicenses()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = @"SELECT L.LicenseID, L.ApplicationID, L.DriverID, 
                                   P.FirstName + ' ' + P.LastName as DriverName,
                                   LC.ClassName as LicenseClass,
                                   L.IssueDate, L.ExpirationDate, L.Fees,
                                   CASE 
                                       WHEN L.IssueReason = 1 THEN 'First Time'
                                       WHEN L.IssueReason = 2 THEN 'Renew'
                                       WHEN L.IssueReason = 3 THEN 'Replacement for Damaged'
                                       WHEN L.IssueReason = 4 THEN 'Replacement for Lost'
                                       ELSE 'Unknown'
                                   END as IssueReason
                            FROM Licenses L
                            JOIN Drivers D ON L.DriverID = D.DriverID
                            JOIN People P ON D.PersonID = P.PersonID
                            JOIN LicenseClasses LC ON L.LicenseClass = LC.LicenseClassID
                            WHERE L.IsActive = 1";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        public static DataTable GetLicensesByDriver(int DriverID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = @"SELECT L.LicenseID, L.ApplicationID, 
                                   LC.ClassName as LicenseClass,
                                   L.IssueDate, L.ExpirationDate, L.PaidFees,
                                   CASE WHEN L.IsActive = 1 THEN 'Active' ELSE 'Inactive' END as Status,
                                   CASE 
                                       WHEN L.IssueReason = 1 THEN 'First Time'
                                       WHEN L.IssueReason = 2 THEN 'Renew'
                                       WHEN L.IssueReason = 3 THEN 'Replacement for Damaged'
                                       WHEN L.IssueReason = 4 THEN 'Replacement for Lost'
                                       ELSE 'Unknown'
                                   END as IssueReason
                            FROM Licenses L
                            JOIN LicenseClasses LC ON L.LicenseClass = LC.LicenseClassID
                            WHERE L.DriverID = @DriverID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        public static DataTable GetLicensesByApplicationType(int ApplicationTypeID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = @"SELECT L.LicenseID, L.ApplicationID, L.DriverID, 
                                   P.FirstName + ' ' + P.LastName as DriverName,
                                   LC.ClassName as LicenseClass,
                                   L.IssueDate, L.ExpirationDate, L.Fees,
                                   CASE WHEN L.IsActive = 1 THEN 'Active' ELSE 'Inactive' END as Status,
                                   CASE 
                                       WHEN L.IssueReason = 1 THEN 'First Time'
                                       WHEN L.IssueReason = 2 THEN 'Renew'
                                       WHEN L.IssueReason = 3 THEN 'Replacement for Damaged'
                                       WHEN L.IssueReason = 4 THEN 'Replacement for Lost'
                                       ELSE 'Unknown'
                                   END as IssueReason
                            FROM Licenses L
                            JOIN Applications A ON L.ApplicationID = A.ApplicationID
                            JOIN Drivers D ON L.DriverID = D.DriverID
                            JOIN People P ON D.PersonID = P.PersonID
                            JOIN LicenseClasses LC ON L.LicenseClass = LC.LicenseClassID
                            WHERE A.ApplicationTypeID = @ApplicationTypeID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        public static bool Delete(int LicenseID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = "DELETE FROM Licenses WHERE LicenseID = @LicenseID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);
        }

        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClass)
        {
            int LicenseID = -1;

            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = @" SELECT        Licenses.LicenseID
                            FROM Licenses INNER JOIN
                                                     Drivers ON Licenses.DriverID = Drivers.DriverID
                            WHERE                              
                             Licenses.LicenseClass = @LicenseClass 
                              AND Drivers.PersonID = @PersonID
                              And IsActive=1;";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int N))
                {
                    LicenseID = N;
                }

            }
            catch (Exception ex) { }
            finally { connection.Close(); }
            return LicenseID;
        }
        public static bool Deactivate(int LicenseID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = "UPDATE Licenses SET IsActive = 0 WHERE LicenseID = @LicenseID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);
        }

        public static bool IsLicenseExist(int LicenseID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = "SELECT Found=1 FROM Licenses WHERE LicenseID = @LicenseID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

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
        public static bool IsLicenseExist(int ApplicationID, int LicenseClass)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = "SELECT Found=1 FROM Licenses WHERE ApplicationID = @ApplicationID AND LicenseClass = @LicenseClass";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);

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
        public static bool IsLicenseExistByPersonID(int PersonID, int LicenseClass)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = "SELECT Found=1 FROM Licenses WHERE PersonID = @PersonID AND LicenseClass = @LicenseClass";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);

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

        public static bool IsActiveLicenseExist(int ApplicationID, int LicenseClass)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = "SELECT Found=1 FROM Licenses WHERE ApplicationID = @ApplicationID AND LicenseClass = @LicenseClass AND IsActive = 1";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);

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
        public static bool IsActiveLicenseExist(int DriverID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = "SELECT Found=1 FROM Licenses WHERE DriverID = @DriverID AND IsActive = 1";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);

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