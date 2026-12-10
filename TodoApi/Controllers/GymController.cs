using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using MySQL;
using System;
using System.IO;
using System.Text;
using Service;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using MySqlX.XDevAPI;
using System.Text.Json;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;
using NuGet.Protocol;
using TodoApi.Service;


namespace TodoApi.Controllers;


[ApiController]
[Route("/api/gym")]
public class GymController : ControllerBase
{
    private readonly GymContext gymContextOrg;

    private readonly GymContextToo gymContext = new GymContextToo();
    public GymController(GymContext gymContextOrg)
    {
        this.gymContextOrg = gymContextOrg;

    }
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

   /* [HttpGet(Name = "GetUsers")]
    public IEnumerable<Models.UserItem> Get()
    {
        
        return Enumerable.Range(1, 1).Select(index => new Models.UserItem
        {
            Id = 1,
            username = "TEST",
            email = "Testmail@MAIL.com"
        })
        .ToArray();
    }*/
//https://dev.to/esdanielgomez/rest-api-with-aspnet-and-mysql-5c6h

    [HttpPost("RegisterUser")]
    [ProducesResponseType<String>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
public IActionResult  RegisterUser(String username, String password, String email)
{

    UserItem user = new UserItem();
    user.username = username;
    user.email = email;
    user.password_hash = new PasswordService().HashPassword(password);
    if(!user.validate().IsNullOrEmpty()) return Conflict(user.validate());
    gymContext.startSQLConnection();
    if(gymContext.getUserByEmail(email).Id != -1) return Conflict("Felhasználó már létezik");
    string auth_token = gymContext.createUser(user);
    if(auth_token == null) return Conflict("Ez a felhasználó már létezik");
    auth_token = gymContext.authenticateLogin(email,password);
    if(auth_token == null) return Conflict("Jelszó kód hiba");
    HttpContext.Response.Cookies.Append("session", auth_token, new CookieOptions
    {
        HttpOnly = true,
        Secure = true, // Requires HTTPS
        SameSite = SameSiteMode.Strict,
        Expires = DateTimeOffset.UtcNow.AddHours(1),
        Path = "/"
    });
    UserStats userStats = new UserStats();
    userStats.Id = gymContext.getUserByEmail(email).Id;
    userStats.weight_kg = 0;
    userStats.body_fat_percentage = 0;
    gymContext.CreateUserStat(userStats, auth_token );
    return Ok(auth_token);
    
}
[HttpPost("Createworkout")]
[ProducesResponseType<String>(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status206PartialContent)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
public IActionResult  CreateWorkout()
{
 


    if(!gymContext.isValidCookie(HttpContext.Request.Cookies["session"])) return Unauthorized();
    Task<String> bodytext = new StreamReader(HttpContext.Request.Body).ReadToEndAsync();


    JObject joResponse = JObject.Parse(bodytext.Result);

    JObject workoutJsonObject = (JObject)joResponse["workout"];
    //JArray array= (JArray)ojObject ["chats"];
    //int id = Convert.ToInt32(array[0].toString()); 
    WorkOuts workout = JsonSerializer.Deserialize<WorkOuts>(workoutJsonObject.ToJson());
    if(workout == null)
        return NoContent();
    if(workout.validate()!="") BadRequest(workout.validate());

    bool workoutGood = gymContext.CreateWorkout(workout, HttpContext.Request.Cookies["session"]);

    WorkOuts[] userWorkouits = gymContext.getUserWorkouts(gymContext.getUserByCookie(HttpContext.Request.Cookies["session"]).Id); 
    int workoutId = userWorkouits[userWorkouits.Length-1].Id;
    foreach (var item in workout.WorkoutExercises)
    {
        item.workout_id = workoutId;
        gymContext.CreateWorkoutExcercise(item);
        item.Id = gymContext.getWorkoutExercises(item.workout_id)[0].Id;
        foreach (var exerciseset in item.exercise_sets)
        {
            exerciseset.workout_exercise_id = item.Id;
            gymContext.CreateExcerciseSet(exerciseset, HttpContext.Request.Cookies["session"]);
        }
    }
    //JObject ojObject = (JObject)joResponse["exercise_sets"];
    /*JArray array= (JArray)joResponse ["exercise_sets"];
    ExcerciseSet[] excerciseSets = new ExcerciseSet[array.Count];
    foreach (var item in array)
    {
        ExcerciseSet newExerciseSet = JsonSerializer.Deserialize<ExcerciseSet>(item.ToJson()); 
    }*/
    //JsonSerializer.Deserialize<WorkOuts>(workoutJsonObject.ToJson());
    

   // bool workoutGood = gymContext.CreateWorkout(workout, HttpContext.Request.Cookies["session"]);

    bool result = true;


    if(result) return Ok((result));
    return BadRequest();
    
}

[HttpPost("CreateExcercise")]
[ProducesResponseType<String>(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status206PartialContent)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
public IActionResult  CreateExcercise()
{
    if(!gymContext.isValidCookie(HttpContext.Request.Cookies["session"])) return Unauthorized();
    Task<String> bodytext = new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
    Excercises excercise = JsonSerializer.Deserialize<Excercises>(bodytext.Result);
    if(excercise == null)
        return NoContent();
    bool result = gymContext.CreateExcercise(excercise, HttpContext.Request.Cookies["session"]);
    if(result) return Ok((result));
    return BadRequest();
}

[HttpPost("CreateexcerciseSet")]
[ProducesResponseType<String>(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status206PartialContent)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
public IActionResult  CreateExcerciseSet()
{
    if(!gymContext.isValidCookie(HttpContext.Request.Cookies["session"])) return Unauthorized();
    Task<String> bodytext = new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
    ExcerciseSet excerciseSet = JsonSerializer.Deserialize<ExcerciseSet>(bodytext.Result);
    if(excerciseSet == null)
        return NoContent();
    //bool result = gymContext.CreateExcerciseSet(excerciseSet, HttpContext.Request.Cookies["session"]);
    //if(result) return Ok((result));
    return BadRequest();
}

    [HttpPost("AuthenticateLogin")]
    [ProducesResponseType<String>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
public  IActionResult AuthenticateLogin( String password, String email)
{
    //jwtService.ValidateJWT( jwtService.CreateToken());
    
    String auth_token = gymContext.authenticateLogin(email, password); 
    if(auth_token.IsNullOrEmpty()) return NotFound("Nem jó az email vagy jelszó");


    HttpContext.Response.Cookies.Append("session", auth_token, new CookieOptions
    {
        HttpOnly = true,
        Secure = true, // Requires HTTPS
        SameSite = SameSiteMode.Strict,
        Expires = DateTimeOffset.UtcNow.AddHours(1),
        Path = "/"
    });
    
    return Ok("Sikeres bejelentkezés");
       
}
[HttpGet("GetUserWorkouts")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
[ProducesResponseType(StatusCodes.Status200OK)]
public IActionResult GetUserWorkouts()
{
    UserItem user = gymContext.getUserByCookie(HttpContext.Request.Cookies["session"]);
    if(user.Id==-1) return NotFound("Nincs ilyen felhasználó");
    return Ok(gymContext.getUserWorkouts(user.Id));
    
}

[HttpGet("GetUserAllowedExercises")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
[ProducesResponseType(StatusCodes.Status200OK)]
public IActionResult GetUserAllowedExercises()
{
    UserItem user = gymContext.getUserByCookie(HttpContext.Request.Cookies["session"]);
    if(user.Id==-1) return NotFound("Nincs ilyen felhasználó");
    return Ok(gymContext.getUserAndNonCustomExercises(user));
    
}



[HttpGet("GetAllUsers")]
public List<UserItem> GetAllUsers()
{
    return gymContext.getAll();
    
}

}
