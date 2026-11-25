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

    [HttpPut("RegisterUser")]
    [ProducesResponseType<String>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
public IActionResult  RegisterUser(String username, String password, String email)
{
    gymContext.startSQLConnection();
    if(gymContext.getUserByEmail(email).Id != -1) return Conflict("Felhasználó már létezik");
    string auth_token = gymContext.createUser(username,password,email);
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
    Console.WriteLine(gymContext.isValidCookie(HttpContext.Request.Cookies["session"]));
    Task<String> bodytext = new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
    WorkOuts workout = JsonSerializer.Deserialize<WorkOuts>(bodytext.Result);
    if(workout == null)
        return NoContent();
    bool result = gymContext.CreateWorkout(workout, HttpContext.Request.Cookies["session"]);
    if(result) return Ok((result));
    return BadRequest();
    
}

[HttpPost("Createexcercise")]
[ProducesResponseType<String>(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status206PartialContent)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
public IActionResult  CreateExcercise()
{
    if(!gymContext.isValidCookie(HttpContext.Request.Cookies["session"])) return Unauthorized();
    Console.WriteLine(gymContext.isValidCookie(HttpContext.Request.Cookies["session"]));
    Task<String> bodytext = new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
    Excercises excercise = JsonSerializer.Deserialize<Excercises>(bodytext.Result);
    if(excercise == null)
        return NoContent();
    bool result = gymContext.CreateExcercise(excercise, HttpContext.Request.Cookies["session"]);
    if(result) return Ok((result));
    return BadRequest();
}

    [HttpPut("AuthenticateLogin")]
    [ProducesResponseType<String>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
public  IActionResult AuthenticateLogin( String password, String email)
{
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
    [HttpGet("GetAllUsers")]
public List<UserItem> GetAllUsers()
{
    return gymContext.getAll();
    
}

}
