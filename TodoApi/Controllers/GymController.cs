using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using MySQL;
using System;
using System.IO;
using System.Text;
using Service;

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
public Boolean RegisterUser(String username, String password, String email)
{
    return gymContext.createUser(username,password,email);
    
}
    [HttpPut("AuthenticateLogin")]
public Boolean AuthenticateLogin( String password, String email)
{

    return gymContext.authenticateLogin(email, password);
    
}
    [HttpGet("GetAllUsers")]
public List<UserItem> GetAllUsers()
{
    return gymContext.getAll();
    
}

}
