using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using MySql.Data.MySqlClient;
using MySQL;
using NuGet.Protocol;
using TodoApi.Models;
using System.Data;



public class GymContextToo
{

    MySql.Data.MySqlClient.MySqlConnection conn = new MySql.Data.MySqlClient.MySqlConnection();
    private bool isOpen = false;
    private void runMySqlConnection()
    {
        if (isOpen) return;
        string myConnectionString;
        myConnectionString = "server=127.0.0.1;uid=root;pwd=root;database=fittrack";
        conn.ConnectionString = myConnectionString;
        conn.Open();
        isOpen = true;
    }
    public GymContextToo()
    {
    }
    //cmd.CommandText = "SELECT id from residentes WHERE nome = @nome";
    //cmd.Parameters.AddWithValue("@nome",nomeres);
    //sql injection protection USEE!!!!!!
    public UserItem getUserByCookie(string cookie)
    {
        runMySqlConnection();
        MySqlCommand command = new MySqlCommand("sp_GetUserByAuthCode", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_auth_code", cookie);
        var reader = command.ExecuteReader();
        UserItem result = new UserItem();
        if(!reader.Read()){ reader.Close();return result; }
        result.Id = (int) reader["Id"];
        result.email = (string) reader["email"];
        result.username = (string) reader["username"];
        result.created_at = (DateTime) reader["created_at"];
        reader.Close();
        return result;
    }
    public Boolean isValidCookie(string cookie)
    {
        if(getUserByCookie(cookie).Id != 0) return true;
        else return false;
    }
    public Boolean CreateWorkout(WorkOuts workout, string cookie)
    {
        
        runMySqlConnection();
        UserItem user = getUserByCookie(cookie);
        if(user == new UserItem()) return false;
        MySqlCommand command = new MySqlCommand("sp_CreateWorkout", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_user_id", user.Id);
        command.Parameters.AddWithValue("p_title", workout.title);
        command.Parameters.AddWithValue("p_workout_date", workout.workout_date);
        command.Parameters.AddWithValue("p_duration_minutes", workout.duration_minutes);
        command.Parameters.AddWithValue("p_notes", workout.notes);
        //command.Parameters.("p_workout_id", workout.Id);
        //command.Parameters.Add("p_workout_id", MySqlDbType.Int32, 100).Direction =  ParameterDirection.Output;
        
        if(command.ExecuteNonQuery()>0) return true ;
        else return false;
    }
    public Boolean CreateExcercise(Excercises excercise, string cookie)
    {
        
        runMySqlConnection();
        UserItem user = getUserByCookie(cookie);
        if(user == new UserItem()) return false;
        //Console.WriteLine(new Excercises());
        MySqlCommand command = new MySqlCommand("sp_CreateExercise", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_category_id", excercise.category_id);
        command.Parameters.AddWithValue("p_created_by_user_id", user.Id);
        command.Parameters.AddWithValue("p_name", excercise.name);
        command.Parameters.AddWithValue("p_description", excercise.description);
        command.Parameters.AddWithValue("p_is_custom", excercise.is_custom);
        //command.Parameters.("p_workout_id", workout.Id);
        //command.Parameters.Add("p_workout_id", MySqlDbType.Int32, 100).Direction =  ParameterDirection.Output;
        
        if(command.ExecuteNonQuery()>0) return true ;
        else return false;
    }

        public Boolean CreateUserStat(UserStats userStats, string cookie)
    {
        
        runMySqlConnection();
        UserItem user = getUserByCookie(cookie);
        if(user == new UserItem()) return false;
        //Console.WriteLine(new Excercises());
        MySqlCommand command = new MySqlCommand("sp_CreateUserStat", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("user_id", user.Id);
        command.Parameters.AddWithValue("p_recorded_at", DateTime.Now);
        command.Parameters.AddWithValue("p_weight_kg", userStats.weight_kg);
        command.Parameters.AddWithValue("p_body_fat_percentage", userStats.body_fat_percentage);

        //command.Parameters.("p_workout_id", workout.Id);
        //command.Parameters.Add("p_workout_id", MySqlDbType.Int32, 100).Direction =  ParameterDirection.Output;
        
        if(command.ExecuteNonQuery()>0) return true ;
        else return false;
    }

    public string getAuthTokenFromCookies(string[] cookies)
    {
        string Cookie = "";
        for (int i = 0; i < cookies.Length; i++)
        {
            string a = cookies[i];
            if (a.Split("=")[0] == "session")
                Cookie = a.Split("=")[1];

        }
        return Cookie;
    }
    public Boolean checkCookie(string Cookie)
    {
        //Request.Headers.Cookie.ToArray(); 

        //string Cookie = getAuthTokenFromCookies(cookies);
        MySqlCommand myCommand = conn.CreateCommand();
        myCommand.CommandText = $"SELECT authentication_code FROM `users` where authentication_code=@mail";
        myCommand.Parameters.AddWithValue("@mail", Cookie);
        //myCommand.Parameters.AddWithValue("@pass",password.GetHashCode());
        MySqlDataReader reader = myCommand.ExecuteReader();
        if (reader.Read()){
            conn.Close();
            return true;
            }
        conn.Close();
        return false;
    }
    public Boolean isEmailInUser(string email)
    {
        runMySqlConnection();
        MySqlCommand myCommand = conn.CreateCommand();
        myCommand.CommandText = $"SELECT password_hash FROM `users` where email=@mail";
        myCommand.Parameters.AddWithValue("@mail", email);
        //myCommand.Parameters.AddWithValue("@pass",password.GetHashCode());
        MySqlDataReader reader = myCommand.ExecuteReader();
        if (reader.Read())
        {
            conn.Close();
            myCommand.Connection.Close();
            isOpen = false;
            return true;
        }
        conn.Close();
        isOpen = false;
        myCommand.Connection.Close();
        return false;
    }
    public string authenticateLogin(String email, String password)
    {

        getUserByEmail(email);
        runMySqlConnection();
        Service.PasswordService passwordService = new Service.PasswordService();
        Service.CookieService cookieService = new Service.CookieService();
        MySqlCommand myCommand = conn.CreateCommand();
        myCommand.CommandText = $"SELECT password_hash, authentication_code FROM `users` where email=@mail";
        myCommand.Parameters.AddWithValue("@mail", email);
        //myCommand.Parameters.AddWithValue("@pass",password.GetHashCode());
        MySqlDataReader reader = myCommand.ExecuteReader();

        bool isGood = false;
        bool hasCode = false;

        string authentication_code = "AUTH CODE WORKS";


        if (reader.Read())
        {
            //if(!reader.IsDBNull(reader.GetOrdinal("authentication_code")))
            if ((string)reader["authentication_code"] != "")
            {
                hasCode = true;
                authentication_code = (string)reader["authentication_code"];
            }
            else
            {
                authentication_code = Service.CookieService.CreateCookieValue();
            }
            if (passwordService.VerifyPassword((string)reader["password_hash"], password))
                isGood = true;
        }
        ;
        reader.Close();
        if (!hasCode)
        {

            myCommand = conn.CreateCommand();
            myCommand.CommandText = $"UPDATE `users` SET authentication_code = @auth_code where email=@mail";
            myCommand.Parameters.AddWithValue("@mail", email);
            myCommand.Parameters.AddWithValue("@auth_code", authentication_code);
            myCommand.ExecuteNonQuery();
        }

        if (isGood)
            return authentication_code;
        else
            return null;
    }

    public UserItem getUserByEmail(string email)
    {

        runMySqlConnection();
        MySqlCommand command = new MySqlCommand("sp_GetUserByEmail", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_email", email);
        //command.Connection.Open();
        var reader = command.ExecuteReader();
        reader.Read();
        //Console.WriteLine("Result: " + reader[0] + " " + reader[1] + " " + reader[2] + " " + reader[3] + " " + reader[4] + " " + reader[5] + " " + reader[6] + " " + reader[7]);
        //for(int i = 0;i<reader.FieldCount;i++) Console.WriteLine(reader[i]);
        UserItem newUser = new UserItem();
        newUser.Id = (int)reader["id"];
        newUser.username = (string)reader["username"];
        newUser.email = (string)reader["email"];
        newUser.password_hash = (string)reader["password_hash"];
        newUser.created_at = (DateTime)reader["created_at"];
        /*if (!reader.IsDBNull(reader.GetOrdinal("deleted_at")))
            newUser.updated_at = reader.GetDateTime(reader.GetOrdinal("update_at"));
        
        if (!reader.IsDBNull(reader.GetOrdinal("deleted_at")))
            newUser.deleted_at = reader.GetDateTime(reader.GetOrdinal("deleted_at"));
        newUser.is_deleted = (Boolean)reader["is_deleted"];
        */
        reader.Close();
        return newUser;
    }
    public string createUser(String username, String password, String email)
    {
        Service.PasswordService passwordService = new Service.PasswordService();

        string auth_token = "AUTH TOKEN WORKS";
        if (isEmailInUser(email)) return "Email már felhasználva";
        runMySqlConnection();
        MySqlCommand command = new MySqlCommand("sp_RegisterUser", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_username", username);
        command.Parameters.AddWithValue("p_email", email);
        command.Parameters.AddWithValue("p_password_hash", passwordService.HashPassword(password));
        //command.Connection.Open();
        var result = command.ExecuteNonQuery();
        command.Connection.Close();
        return auth_token;
    }
    public List<UserItem> getAll()
    {
        runMySqlConnection();
        MySqlCommand myCommand = conn.CreateCommand();
        myCommand.CommandText = $"SELECT * FROM `users` ";
        MySqlDataReader reader = myCommand.ExecuteReader();
        String result = "";
        List<UserItem> users = new List<UserItem>();
        List<String> lista = null;
        while (reader.Read())
        {
            // result = reader.GetName();
            // Console.WriteLine("Result: "+reader[0]+" "+reader[1]+" "+reader[2]+" "+reader[3]+" "+reader[4]+" "+reader[5]+" "+reader[6]+" "+reader[7]);
            UserItem newUser = new UserItem();
            newUser.Id = (int)reader["id"];
            newUser.username = (string)reader["username"];
            newUser.email = (string)reader["email"];
            newUser.password_hash = (string)reader["password_hash"];
            newUser.created_at = (DateTime)reader["created_at"];
            newUser.updated_at = (DateTime)reader["updated_at"];
            //if(reader.length<3)
            if (!reader.IsDBNull(reader.GetOrdinal("deleted_at")))
                newUser.deleted_at = reader.GetDateTime(reader.GetOrdinal("deleted_at"));
            newUser.is_deleted = (Boolean)reader["is_deleted"];
            //lista.Add(result);
            users.Add(newUser);
        }
        myCommand.Connection.Close();
        return users;
    }


}