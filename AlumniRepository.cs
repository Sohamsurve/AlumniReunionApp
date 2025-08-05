using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BComAlumniReunionApp.Models;
using Microsoft.Data.SqlClient;

public class AlumniRepository
{
    string sConnectionString = "Data Source=(local); Initial Catalog=AlumniReunionDB; Integrated Security= False; User ID=sa; Password=Surve_1663;TrustServerCertificate=True;";
    public List<tCityDto> GetCity()
    {
        List<tCityDto> lstCities = new List<tCityDto>();
        using (SqlConnection con = new SqlConnection(sConnectionString))
        {
            string sQuery = "SELECT jCId, sCityName FROM tCity";
            SqlCommand cmd = new SqlCommand(sQuery, con);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                tCityDto city = new tCityDto
                {
                    jCId = reader.GetInt32("jCId"),
                    sCity = reader.GetString("sCityName"),
                };
                lstCities.Add(city);

            }

        }
        return lstCities;
    }

    public int SaveUser(tUsersDto user, List<tPhotoDto> photos)
    {
        int userId = 0;
        using (SqlConnection con = new SqlConnection(sConnectionString))
        {
            con.Open();
            string userQuery = @"INSERT INTO tUsers 
                (sFirstName, sMiddleName, sLastName, sGender, dtDoB, cDivision, 
                 sMobileNumber1, sMobileNumber2, sEmailID, sQualification, 
                 sMaritalStatus, jNoOfChildren, jCId, sProfessionalStatus, 
                 sBusinessOrCompanyName, sStatus, sAdminRemark) 
                VALUES 
                (@sFirstName, @sMiddleName, @sLastName, @sGender, @dtDoB, @cDivision,
                 @sMobileNumber1, @sMobileNumber2, @sEmailID, @sQualification,
                 @sMaritalStatus, @jNoOfChildren, @jCId, @sProfessionalStatus,
                 @sBusinessOrCompanyName, @sUserStatus, @sAdminRemark);
                SELECT SCOPE_IDENTITY();";

            SqlCommand userCmd = new SqlCommand(userQuery, con);
            userCmd.Parameters.AddWithValue("@sFirstName", user.sFirstName);
            userCmd.Parameters.AddWithValue("@sMiddleName", user.sMiddleName);
            userCmd.Parameters.AddWithValue("@sLastName", user.sLastName);
            userCmd.Parameters.AddWithValue("@sGender", user.sGender);
            userCmd.Parameters.AddWithValue("@dtDoB", user.dtDoB);
            userCmd.Parameters.AddWithValue("@cDivision", user.cDivision);
            userCmd.Parameters.AddWithValue("@sMobileNumber1", user.sMobileNumber1);
            userCmd.Parameters.AddWithValue("@sMobileNumber2", user.sMobileNumber2 ?? (object)DBNull.Value);
            userCmd.Parameters.AddWithValue("@sEmailID", user.sEmailID);
            userCmd.Parameters.AddWithValue("@sQualification", user.sQualification ?? (object)DBNull.Value);
            userCmd.Parameters.AddWithValue("@sMaritalStatus", user.sMaritalStatus ?? (object)DBNull.Value);
            userCmd.Parameters.AddWithValue("@jNoOfChildren", user.jNoOfChildren ?? (object)DBNull.Value);
            userCmd.Parameters.AddWithValue("@jCId", user.jCId);
            userCmd.Parameters.AddWithValue("@sProfessionalStatus", user.sProfessionalStatus);
            userCmd.Parameters.AddWithValue("@sBusinessOrCompanyName", user.sBusinessOrCompanyName ?? (object)DBNull.Value);
            userCmd.Parameters.AddWithValue("@sUserStatus", user.sUserStatus);
            userCmd.Parameters.AddWithValue("@sAdminRemark", user.sAdminRemark ?? (object)DBNull.Value);

            var result = userCmd.ExecuteScalar();
            userId = Convert.ToInt32(result);

            foreach (var photo in photos)
            {
                string photoQuery = @"INSERT INTO tPhotos (jUId, abPhoto, sPhotoType, dtUploadDate) 
                                    VALUES (@jUId, @abPhoto, @sPhotoType, @dtUploadDate)";

                SqlCommand photoCmd = new SqlCommand(photoQuery, con);
                photoCmd.Parameters.AddWithValue("@jUId", userId);
                photoCmd.Parameters.AddWithValue("@abPhoto", photo.abPhoto);
                photoCmd.Parameters.AddWithValue("@sPhotoType", photo.sPhotoType);
                photoCmd.Parameters.AddWithValue("@dtUploadDate", photo.dtUploadDate);

                photoCmd.ExecuteNonQuery();
            }

        }
        return userId;
    }

    public List<AdminViewModel> GetAllUsersForAdmin()
    {
        List<AdminViewModel> users = new List<AdminViewModel>();

        Dictionary<int, string> cityLookup = new Dictionary<int, string>();
        var cities = GetCity();
        foreach (var city in cities)
        {
            cityLookup[city.jCId] = city.sCity;
        }




        using (SqlConnection con = new SqlConnection(sConnectionString))
        {

            string query = @"SELECT jUId, sFirstName, sMiddleName, sLastName, sGender, cDivision,
                                   sEmailID, sMobileNumber1, jCId, sStatus, sAdminRemark
                            FROM tUsers";

            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int cityId = reader.IsDBNull("jCId") ? 0 : reader.GetInt32("jCId");
                string cityName = cityLookup.ContainsKey(cityId) ? cityLookup[cityId] : "N/A";

                AdminViewModel user = new AdminViewModel
                {
                    jUId = reader.GetInt32("jUId"),
                    sFirstName = reader.IsDBNull("sFirstName") ? null : reader.GetString("sFirstName"),
                    sMiddleName = reader.IsDBNull("sMiddleName") ? null : reader.GetString("sMiddleName"),
                    sLastName = reader.IsDBNull("sLastName") ? null : reader.GetString("sLastName"),
                    sGender = reader.IsDBNull("sGender") ? null : reader.GetString("sGender"),
                    cDivision = reader.IsDBNull("cDivision") ? null : reader.GetString("cDivision"),
                    sEmailID = reader.IsDBNull("sEmailID") ? null : reader.GetString("sEmailID"),
                    sMobileNumber1 = reader.IsDBNull("sMobileNumber1") ? null : reader.GetString("sMobileNumber1"),
                    sCity = cityName,
                    sUserStatus = reader.IsDBNull("sStatus") ? null : reader.GetString("sStatus"),
                    sAdminRemark = reader.IsDBNull("sAdminRemark") ? null : reader.GetString("sAdminRemark"),
                };
                users.Add(user);
            }
        }
        return users;
    }

    public bool UpdateUserStatus(int userId, string status, string? adminRemark = null)
    {
        using (SqlConnection con = new SqlConnection(sConnectionString))
        {
            string query = @"UPDATE tUsers 
                           SET sStatus = @status, sAdminRemark = @adminRemark 
                           WHERE jUId = @userId";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@adminRemark", adminRemark ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@userId", userId);

            con.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }
    }

    public List<tUsersDto> GetApprovedUsersWithPhotos()
    {
        List<tUsersDto> users = new List<tUsersDto>();

        Dictionary<int, string> cityLookup = new Dictionary<int, string>();
        var cities = GetCity();
        foreach (var city in cities)
        {
            cityLookup[city.jCId] = city.sCity;
        }


        using (SqlConnection con = new SqlConnection(sConnectionString))
        {
            string query = @"SELECT u.jUId, u.sFirstName, u.sMiddleName, u.sLastName, u.sGender, 
                                   u.dtDoB, u.cDivision, u.sMobileNumber1, u.sMobileNumber2, u.sEmailID, 
                                   u.sQualification, u.sMaritalStatus, u.jNoOfChildren, u.jCId, 
                                   u.sProfessionalStatus, u.sBusinessOrCompanyName, u.sStatus, u.sAdminRemark
                            FROM tUsers u
                            WHERE u.sStatus = 'Approved'
                            ORDER BY u.sFirstName";

            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int cityId = reader.IsDBNull("jCId") ? 0 : reader.GetInt32("jCId");
                string sCity = cityLookup.ContainsKey(cityId) ? cityLookup[cityId] : "N/A";

                tUsersDto user = new tUsersDto
                {
                    jUId = reader.GetInt32("jUId"),
                    sFirstName = reader.IsDBNull("sFirstName") ? "" : reader.GetString("sFirstName"),
                    sMiddleName = reader.IsDBNull("sMiddleName") ? "" : reader.GetString("sMiddleName"),
                    sLastName = reader.IsDBNull("sLastName") ? "" : reader.GetString("sLastName"),
                    sGender = reader.IsDBNull("sGender") ? "" : reader.GetString("sGender"),
                    dtDoB = reader.IsDBNull("dtDoB") ? DateOnly.MinValue : DateOnly.FromDateTime(reader.GetDateTime("dtDoB")),
                    cDivision = reader.IsDBNull("cDivision") ? ' ' : reader.GetString("cDivision")[0],
                    sMobileNumber1 = reader.IsDBNull("sMobileNumber1") ? "" : reader.GetString("sMobileNumber1"),
                    sMobileNumber2 = reader.IsDBNull("sMobileNumber2") ? null : reader.GetString("sMobileNumber2"),
                    sEmailID = reader.IsDBNull("sEmailID") ? "" : reader.GetString("sEmailID"),
                    sQualification = reader.IsDBNull("sQualification") ? null : reader.GetString("sQualification"),
                    sMaritalStatus = reader.IsDBNull("sMaritalStatus") ? null : reader.GetString("sMaritalStatus"),
                    jNoOfChildren = reader.IsDBNull("jNoOfChildren") ? null : reader.GetInt32("jNoOfChildren"),
                    jCId = reader.GetInt32("jCId"),
                    sCity = sCity,
                    sProfessionalStatus = reader.IsDBNull("sProfessionalStatus") ? "" : reader.GetString("sProfessionalStatus"),
                    sBusinessOrCompanyName = reader.IsDBNull("sBusinessOrCompanyName") ? "" : reader.GetString("sBusinessOrCompanyName"),
                    sUserStatus = reader.IsDBNull("sStatus") ? "" : reader.GetString("sStatus"),
                    sAdminRemark = reader.IsDBNull("sAdminRemark") ? null : reader.GetString("sAdminRemark")
                };
                users.Add(user);
            }
        }
        return users;
    }

    public List<tPhotoDto> GetUserPhotos(int userId)
    {
        List<tPhotoDto> photos = new List<tPhotoDto>();
        using (SqlConnection con = new SqlConnection(sConnectionString))
        {
            string query = @"SELECT jPhotoId, jUId, abPhoto, sPhotoType, dtUploadDate 
                            FROM tPhotos 
                            WHERE jUId = @userId";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@userId", userId);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                tPhotoDto photo = new tPhotoDto
                {
                    jPhotoId = reader.GetInt32("jPhotoId"),
                    jUId = reader.GetInt32("jUId"),
                    abPhoto = (byte[])reader["abPhoto"],
                    sPhotoType = reader.IsDBNull("sPhotoType") ? null : reader.GetString("sPhotoType"),
                    dtUploadDate = reader.GetDateTime("dtUploadDate")
                };
                photos.Add(photo);
            }
        }
        return photos;
    }

    public List<tUsersDto> GetUserById(int userId)
    {
        List<tUsersDto> users = new List<tUsersDto>();

        Dictionary<int, string> cityLookup = new Dictionary<int, string>();
        var cities = GetCity();
        foreach (var city in cities)
        {
            cityLookup[city.jCId] = city.sCity;
        }


        using (SqlConnection con = new SqlConnection(sConnectionString))
        {
            string query = @"SELECT u.jUId, u.sFirstName, u.sMiddleName, u.sLastName, u.sGender, 
                                   u.dtDoB, u.cDivision, u.sMobileNumber1, u.sMobileNumber2, u.sEmailID, 
                                   u.sQualification, u.sMaritalStatus, u.jNoOfChildren, u.jCId, 
                                   u.sProfessionalStatus, u.sBusinessOrCompanyName, u.sStatus, u.sAdminRemark
                            FROM tUsers u
                            WHERE u.jUId = @userId";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@userId", userId);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int cityId = reader.IsDBNull("jCId") ? 0 : reader.GetInt32("jCId");
                string sCity = cityLookup.ContainsKey(cityId) ? cityLookup[cityId] : "N/A";

                tUsersDto user = new tUsersDto
                {
                    jUId = reader.GetInt32("jUId"),
                    sFirstName = reader.IsDBNull("sFirstName") ? "" : reader.GetString("sFirstName"),
                    sMiddleName = reader.IsDBNull("sMiddleName") ? "" : reader.GetString("sMiddleName"),
                    sLastName = reader.IsDBNull("sLastName") ? "" : reader.GetString("sLastName"),
                    sGender = reader.IsDBNull("sGender") ? "" : reader.GetString("sGender"),
                    dtDoB = reader.IsDBNull("dtDoB") ? DateOnly.MinValue : DateOnly.FromDateTime(reader.GetDateTime("dtDoB")),
                    cDivision = reader.IsDBNull("cDivision") ? ' ' : reader.GetString("cDivision")[0],
                    sMobileNumber1 = reader.IsDBNull("sMobileNumber1") ? "" : reader.GetString("sMobileNumber1"),
                    sMobileNumber2 = reader.IsDBNull("sMobileNumber2") ? null : reader.GetString("sMobileNumber2"),
                    sEmailID = reader.IsDBNull("sEmailID") ? "" : reader.GetString("sEmailID"),
                    sQualification = reader.IsDBNull("sQualification") ? null : reader.GetString("sQualification"),
                    sMaritalStatus = reader.IsDBNull("sMaritalStatus") ? null : reader.GetString("sMaritalStatus"),
                    jNoOfChildren = reader.IsDBNull("jNoOfChildren") ? null : reader.GetInt32("jNoOfChildren"),
                    jCId = reader.GetInt32("jCId"),
                    sCity = sCity,
                    sProfessionalStatus = reader.IsDBNull("sProfessionalStatus") ? "" : reader.GetString("sProfessionalStatus"),
                    sBusinessOrCompanyName = reader.IsDBNull("sBusinessOrCompanyName") ? "" : reader.GetString("sBusinessOrCompanyName"),
                    sUserStatus = reader.IsDBNull("sStatus") ? "" : reader.GetString("sStatus"),
                    sAdminRemark = reader.IsDBNull("sAdminRemark") ? null : reader.GetString("sAdminRemark")
                };
                users.Add(user);
            }
        }
        return users;
    }

    public bool SaveUserCredentials(int uId, string userID, string password)
    {
        using (SqlConnection con = new SqlConnection(sConnectionString))
        {

            string query = @"INSERT INTO tUserCredentials (jUId, sUserID, sPassword) 
                           VALUES (@uId, @sUserID, @sPassword)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@uId", uId);
            cmd.Parameters.AddWithValue("@sUserID", userID);
            cmd.Parameters.AddWithValue("@sPassword", password);

            con.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }
    }

    public List<tUserCredentialsDto> GetUserCredentials()
    {
        List<tUserCredentialsDto> credentials = new List<tUserCredentialsDto>();
        using (SqlConnection con = new SqlConnection(sConnectionString))
        {
            string query = @"SELECT jUId, sUserID, sPassword FROM tUserCredentials";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                tUserCredentialsDto credential = new tUserCredentialsDto
                {
                    jUId = reader.GetInt32("jUId"),
                    sUserID = reader.GetString("sUserID"),
                    sPassword = reader.GetString("sPassword")
                };
                credentials.Add(credential);
            }
        }
        return credentials;
    }

    public bool AddLike(tLikesDto likeDto)
    {
        using (SqlConnection con = new SqlConnection(sConnectionString))
        {
            string query = @"INSERT INTO tLikes (jPhotoId, jUId, dtDateAndTime) 
                           VALUES (@jPhotoId, @jUId, @dtDateAndTime)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@jPhotoId", likeDto.jPhotoId);
            cmd.Parameters.AddWithValue("@jUId", likeDto.jUId);
            cmd.Parameters.AddWithValue("@dtDateAndTime", likeDto.dtDateAndTime);

            con.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }
    }

    
}