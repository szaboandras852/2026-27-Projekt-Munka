using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using MySql.Data.MySqlClient;
using MySQL;
using NuGet.Protocol;
using TodoApi.Models;


public class GymContextToo
{

    MySql.Data.MySqlClient.MySqlConnection conn = new MySql.Data.MySqlClient.MySqlConnection();
    private bool isOpen = false;
    private void runMySqlConnection()
    {
        if(isOpen) return;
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
    public Boolean authenticateLogin(String email, String password)
    {
        ///NOT TESTED
        runMySqlConnection();
        Service.PasswordService passwordService = new Service.PasswordService();
        
       MySqlCommand myCommand = conn.CreateCommand();
       myCommand.CommandText = $"SELECT password FROM `users` where email=@mail";
       myCommand.Parameters.AddWithValue("@mail",email);
       //myCommand.Parameters.AddWithValue("@pass",password.GetHashCode());
       MySqlDataReader reader = myCommand.ExecuteReader();
        if (reader.Read())
        {
            return passwordService.VerifyPassword((string)reader[0], password);
        }
        ;
        return false;
    }
    public Boolean createUser(String username, String password, String email)
    {
        Service.PasswordService passwordService = new Service.PasswordService();
        runMySqlConnection();
        MySqlCommand command = new MySqlCommand("sp_RegisterUser", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_username", username);
        command.Parameters.AddWithValue("p_email", email);
        command.Parameters.AddWithValue("p_password_hash", passwordService.HashPassword(password));
        //command.Connection.Open();
        var result = command.ExecuteNonQuery();
        command.Connection.Close();
        return true;
    }
    public List<UserItem> getAll()
    {
        runMySqlConnection();
       MySqlCommand myCommand = conn.CreateCommand();
       myCommand.CommandText = $"SELECT * FROM `users` ";
       MySqlDataReader reader = myCommand.ExecuteReader();
       String result ="";
       List<UserItem> users = new List<UserItem>();
        List<String> lista = null;
        while (reader.Read())
        {
           // result = reader.GetName();
            Console.WriteLine("Result: "+reader[0]+" "+reader[1]+" "+reader[2]+" "+reader[3]+" "+reader[4]+" "+reader[5]+" "+reader[6]+" "+reader[7]);
            UserItem newUser = new UserItem();
            newUser.Id = (int)reader["id"];
            newUser.username = (string)reader["username"];
            newUser.email = (string)reader["email"];
            newUser.password_hash = (string)reader["password_hash"];
            newUser.created_at = (DateTime)reader["created_at"];
            newUser.updated_at = (DateTime)reader["updated_at"];
            //if(reader.length<3)
            if(!reader.IsDBNull(reader.GetOrdinal("deleted_at")))
                newUser.deleted_at = reader.GetDateTime(reader.GetOrdinal("deleted_at"));
            newUser.is_deleted = (Boolean)reader["is_deleted"];
            //lista.Add(result);
            users.Add(newUser);
        }
        myCommand.Connection.Close();
        return users;
    }


}