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
using Service;



public class GymContextToo
{

    MySql.Data.MySqlClient.MySqlConnection conn = new MySql.Data.MySqlClient.MySqlConnection();
    private bool isOpen = false;
    string otherConnectionString = "";
    private void runMySqlConnection()
    {
        if(conn.State == ConnectionState.Open) conn.Close();
        //if (isOpen) return;
        string myConnectionString;
        myConnectionString = "server=127.0.0.1;uid=root;pwd=root;database=fittrack";
        if(conn.State == ConnectionState.Closed) {
            //Console.WriteLine(conn.ConnectionString);
            conn.ConnectionString = myConnectionString;
            conn.Open();
            otherConnectionString = conn.ConnectionString;

        }
        //isOpen = true;
    }
    public void startSQLConnection()
    {
        conn.ConnectionString = "server=127.0.0.1;uid=root;pwd=root;database=fittrack";
        conn.Open();
    }
    public GymContextToo()
    {

    }
    //cmd.CommandText = "SELECT id from residentes WHERE nome = @nome";
    //cmd.Parameters.AddWithValue("@nome",nomeres);
    //sql injection protection USEE!!!!!!
    public UserItem getUserByCookie(string cookie)
    {
        /*runMySqlConnection();
        MySqlCommand command = new MySqlCommand("sp_GetUserByAuthCode", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_auth_code", cookie);
        var reader = command.ExecuteReader();
        UserItem result = new UserItem();
        result.Id = -1;
        if(!reader.Read()){ reader.Close();return result; }
        result.Id = (int) reader["Id"];
        result.email = (string) reader["email"];
        result.username = (string) reader["username"];
        result.created_at = (DateTime) reader["created_at"];
        reader.Close();*/
        UserItem result = new UserItem();
        result =  jwtService.ValidateJWT(cookie);
        if(result.Id == -1) return result;
        result = getUserByEmail(result.email);
        Console.WriteLine(result.Id);
        Console.WriteLine(result.authentication_code);
        Console.WriteLine(result.username);
        Console.WriteLine(result.email);
        Console.WriteLine(result.password_hash);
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

    public Boolean CreateExcerciseSet(ExcerciseSet excercise, string cookie)
    {
        
        runMySqlConnection();
        UserItem user = getUserByCookie(cookie);
        if(user == new UserItem()) return false;
        //Console.WriteLine(new Excercises());
        MySqlCommand command = new MySqlCommand("sp_CreateExerciseSet", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_workout_exercise_id", excercise.workout_exercise_id);
        command.Parameters.AddWithValue("p_set_number", excercise.set_number);
        command.Parameters.AddWithValue("p_weight_kg", excercise.weight_kg);
        command.Parameters.AddWithValue("p_reps", excercise.reps);
        command.Parameters.AddWithValue("p_rest_time_seconds", excercise.rest_time_seconds);
        command.Parameters.AddWithValue("p_completed", true);
        //command.Parameters.("p_workout_id", workout.Id);
        //command.Parameters.Add("p_workout_id", MySqlDbType.Int32, 100).Direction =  ParameterDirection.Output;
        
        if(command.ExecuteNonQuery()>0) return true ;
        else return false;
    }

    public Boolean CreateWorkoutExcercise(WorkoutExcercises excercise)
    {
        
        runMySqlConnection();
        MySqlCommand command = new MySqlCommand("sp_CreateWorkoutExercise", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_workout_id", excercise.workout_id);
        command.Parameters.AddWithValue("p_exercise_id", excercise.excercise_id);
        command.Parameters.AddWithValue("p_order_index", excercise.order_index);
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
        command.Parameters.AddWithValue("p_user_id", user.Id);
        command.Parameters.AddWithValue("p_recorded_at", DateTime.Now);
        command.Parameters.AddWithValue("p_weight_kg", userStats.weight_kg);
        command.Parameters.AddWithValue("p_body_fat_percentage", userStats.body_fat_percentage);

        //command.Parameters.("p_workout_id", workout.Id);
        
        if(command.ExecuteNonQuery()>0) return true ;
        else return false;
    }





    public bool updateUser(UserItem user)
    {
        runMySqlConnection();
        MySqlCommand command = new MySqlCommand("sp_UpdateUser", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_user_id", user.Id);
        command.Parameters.AddWithValue("p_email", user.email);
        command.Parameters.AddWithValue("p_password_hash", user.password_hash);
        command.Parameters.AddWithValue("p_authentication_code", user.authentication_code);
        command.Parameters.AddWithValue("p_username", user.username);
        if(0<command.ExecuteNonQuery()) return true;
        return false;
    }
    public string authenticateLogin(String email, String password)
    {

        UserItem user = getUserByEmail(email);
        
        Service.PasswordService passwordService = new Service.PasswordService();
        Service.CookieService cookieService = new Service.CookieService();


        

        bool isGood = false;
        bool hasCode = false;

        string authentication_code = "AUTH CODE WORKS";
        if (!passwordService.VerifyPassword(user.password_hash, password))
            return null;
        return  jwtService.CreateToken(user);
        /*if (user.Id != -1)
        {
            //if(!reader.IsDBNull(reader.GetOrdinal("authentication_code")))
            if (user.authentication_code != "")
            {
                hasCode = true;
                authentication_code = user.authentication_code;
            }
            else
            {
                authentication_code = Service.CookieService.CreateCookieValue();
            }


            
            if (!hasCode)
            {

                user.authentication_code = authentication_code;
                updateUser(user);
            }
        }
        
        return authentication_code;*/
    }

    public UserItem getUserByEmail(string email)
    {

        runMySqlConnection();
        MySqlCommand command = new MySqlCommand("sp_GetUserByEmail", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_email", email);
        var reader = command.ExecuteReader();
  
        //Console.WriteLine("Result: " + reader[0] + " " + reader[1] + " " + reader[2] + " " + reader[3] + " " + reader[4] + " " + reader[5] + " " + reader[6] + " " + reader[7]);
        //for(int i = 0;i<reader.FieldCount;i++) Console.WriteLine(reader[i]);
        UserItem newUser = new UserItem();
        newUser.Id = -1;
        if(reader.Read()){
            newUser.Id = (int)reader["id"];
            newUser.authentication_code = "";
            //reader.GetValues
            if (!reader.IsDBNull("authentication_code"))
                newUser.authentication_code = reader.GetString("authentication_code");//(string)reader["authentication_code"];    
            newUser.username = (string)reader["username"];
            newUser.email = (string)reader["email"];
            newUser.password_hash = (string)reader["password_hash"];
            newUser.created_at = (DateTime)reader["created_at"];
        }
        reader.Close();
        return newUser;
    }
    public string createUser(UserItem user)
    {
        Service.PasswordService passwordService = new Service.PasswordService();

        string auth_token = "AUTH TOKEN WORKS";


        runMySqlConnection();
        MySqlCommand command = new MySqlCommand("sp_RegisterUser", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_username", user.username);
        command.Parameters.AddWithValue("p_email", user.email);
        command.Parameters.AddWithValue("p_password_hash", user.password_hash);
        //command.Connection.Open();
        var result = command.ExecuteNonQuery();
        command.Connection.Close();
        return auth_token;
    }


    public bool createExercise(UserItem user, Excercises exercise)
    {


        runMySqlConnection();
        MySqlCommand command = new MySqlCommand("sp_CreateExercise", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_category_id", exercise.category_id);
        command.Parameters.AddWithValue("p_created_by_user_id", user.Id);
        command.Parameters.AddWithValue("p_name", exercise.name);
        command.Parameters.AddWithValue("p_description", exercise.description);
        command.Parameters.AddWithValue("p_is_custom", true);
        //command.Connection.Open();
        var result = command.ExecuteNonQuery();
        command.Connection.Close();
        return true;
    }



public WorkOuts[] getUserWorkouts(int userId)
    {
        runMySqlConnection();
        MySqlCommand command = new MySqlCommand("sp_GetUserWorkouts", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_user_id", userId);
        //command.Connection.Open();
        WorkOuts[] end = new WorkOuts[0]; 
        int i=0;
        var reader = command.ExecuteReader();
        while (reader.Read())
        {
            WorkOuts newWorkout = new WorkOuts();
            newWorkout.Id = (int)reader["id"];
            newWorkout.title = (string)reader["title"];
            newWorkout.workout_date = (DateTime)reader["workout_date"];
            newWorkout.duration_minutes = (int)reader["duration_minutes"];
            newWorkout.notes = (string)reader["notes"];
            newWorkout.created_at = (DateTime)reader["created_at"];
            
            //end.Append(newWorkout);
            //end.Concat([newWorkout]);
            i++;
            Array.Resize(ref end, i);
            end[i-1] = newWorkout;

        }

        
        command.Connection.Close();
        foreach (var item in end)
        {
            item.WorkoutExercises = getWorkoutExercises(item.Id);
        }
        return end;
    }

    public WorkoutExcercises[] getWorkoutExercises(int workoutID)
    {
        runMySqlConnection();
        MySqlCommand command = new MySqlCommand("sp_GetWorkoutExercises", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_workout_id", workoutID);
        //command.Connection.Open();
        WorkoutExcercises[] end = new WorkoutExcercises[0]; 
        int i=0;
        var reader = command.ExecuteReader();
        while (reader.Read())
        {
            WorkoutExcercises newExercise = new WorkoutExcercises();
            newExercise.Id = (int)reader["id"];
            newExercise.workout_id = (int)reader["workout_id"];
            newExercise.excercise_id = (int)reader["exercise_id"];
            newExercise.order_index = (int)reader["order_index"];
            newExercise.created_at = (DateTime)reader["created_at"];
            //newExercise.deleted_at = (DateTime)reader["deleted_at"];
            newExercise.updated_at = (DateTime)reader["updated_at"];
            //end.Append(newWorkout);
            //end.Concat([newWorkout]);
            i++;
            Array.Resize(ref end, i);
            end[i-1] = newExercise;

        }

        
        command.Connection.Close();
        foreach (var item in end)
        {
            item.exercise_sets = GetExcerciseSets(item.Id);
        }
        return end;
    }


    public Excercises[] getUserAndNonCustomExercises(UserItem user){
                runMySqlConnection();
        MySqlCommand command = new MySqlCommand("sp_GetUserAndNonCustomExercises", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_user_id", user.Id);
        //command.Connection.Open();
        Excercises[] end = new Excercises[0]; 
        int i=0;
        var reader = command.ExecuteReader();
        while (reader.Read())
        {
            Excercises newExercise = new Excercises();
            newExercise.id = (int)reader["id"];
            newExercise.category_id = (int)reader["category_id"];
            if(reader["created_by_user_id"] != DBNull.Value)
                newExercise.created_by_user_id = (int)reader["created_by_user_id"];
            newExercise.is_custom = (bool)reader["is_custom"];
            newExercise.description = (string)reader["description"];
            newExercise.name = (string)reader["name"];
            //newExercise.completed = (int)reader["completed"];

            //end.Append(newWorkout);
            //end.Concat([newWorkout]);
            i++;
            Array.Resize(ref end, i);
            end[i-1] = newExercise;

        }

        
        command.Connection.Close();
        return end;
    }


    public ExcerciseSet[] GetExcerciseSets(int workoutExerciseId)
    {
        runMySqlConnection();
        MySqlCommand command = new MySqlCommand("sp_GetExerciseSetByWorkoutExerciseId", conn);
        command.CommandType = System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_workout_exercise_id", workoutExerciseId);
        //command.Connection.Open();
        ExcerciseSet[] end = new ExcerciseSet[0]; 
        int i=0;
        var reader = command.ExecuteReader();
        while (reader.Read())
        {
            ExcerciseSet newExercise = new ExcerciseSet();
            newExercise.id = (int)reader["id"];
            newExercise.workout_exercise_id = (int)reader["workout_exercise_id"];
            newExercise.set_number = (int)reader["set_number"];
            newExercise.weight_kg = (decimal)reader["weight_kg"];
            newExercise.reps = (int)reader["reps"];
            newExercise.rest_time_seconds = (int)reader["rest_time_seconds"];
            //newExercise.completed = (int)reader["completed"];

            //end.Append(newWorkout);
            //end.Concat([newWorkout]);
            i++;
            Array.Resize(ref end, i);
            end[i-1] = newExercise;

        }

        
        command.Connection.Close();
        return end;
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