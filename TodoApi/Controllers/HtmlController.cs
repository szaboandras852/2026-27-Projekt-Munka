using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using MySQL;
using System;
using System.IO;
using System.Text;

namespace TodoApi.Controllers;

[ApiController]
[Route("/")]
public class HtmlController : ControllerBase
{


[HttpGet("{file}")]
public IActionResult /*ContentResult*/ getFile(string file)
{
    string[] splitted = file.Split(".");
    string contType="text/css";
    if(splitted[splitted.Length-1] == "html") contType="text/html"; 
    if(splitted[splitted.Length-1] == "css") contType="text/css"; 
    if(splitted[splitted.Length-1] == "js") contType="text/javascript"; 
    if(splitted[splitted.Length-1] == "png") contType="image/png"; 
    if(splitted[splitted.Length-1] == "jpg") contType="image/jpeg"; 
    //Console.WriteLine(file);
    //Console.WriteLine(Request.Path.Value);
    Byte[] b = System.IO.File.ReadAllBytes(@"FitTrackHtml/"+file);   // You can use your own method over here.         
    return File(b, contType);
    /*return new ContentResult     {
        ContentType = contType,
        Content = System.IO.File.ReadAllText(@"FitTrackHtml/"+file)
    };*/
    }

}

[Route("/css")]
public class CssController : ControllerBase
{
[HttpGet("{file}")]
public IActionResult /*ContentResult*/ getFile(string file)
{
    string[] splitted = file.Split(".");
    string contType="text/css";
    if(splitted[splitted.Length-1] == "html") contType="text/html"; 
    if(splitted[splitted.Length-1] == "css") contType="text/css"; 
    if(splitted[splitted.Length-1] == "js") contType="text/javascript"; 
    if(splitted[splitted.Length-1] == "png") contType="image/png"; 
    if(splitted[splitted.Length-1] == "jpg") contType="image/jpeg"; 
    //Console.WriteLine(file);
    //Console.WriteLine(Request.Path.Value);
    Byte[] b = System.IO.File.ReadAllBytes(@"FitTrackHtml/css/"+file);   // You can use your own method over here.         
    return File(b, contType);
    /*return new ContentResult     {
        ContentType = contType,
        Content = System.IO.File.ReadAllText(@"FitTrackHtml/"+file)
    };*/
    }

}
