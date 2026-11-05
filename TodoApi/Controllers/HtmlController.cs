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

[HttpGet("index")]
public ContentResult IndexFile()
{
    return new ContentResult 
    {
        
        ContentType = "text/html",
        Content = System.IO.File.ReadAllText(@"FitTrackHtml/index.html")
    };
    
}
[HttpGet("indexstyle.css")]
public ContentResult IndexFileStyle()
{return new ContentResult     {
        ContentType = "text/css",
        Content = System.IO.File.ReadAllText(@"FitTrackHtml/indexstyle.css")
    };}
[HttpGet("index.html")]
public ContentResult IndexExtensionFile()
{return new ContentResult     {
        ContentType = "text/html",
        Content = System.IO.File.ReadAllText(@"FitTrackHtml/index.html")
    };}
[HttpGet("edzesnaplo.html")]
public ContentResult EdzesnaploFile(){return new ContentResult     {
        ContentType = "text/html",
        Content = System.IO.File.ReadAllText(@"FitTrackHtml/edzesnaplo.html")
    };}
[HttpGet("edzesnaplostyle.css")]
public ContentResult EdzesnaplostyleFile(){return new ContentResult     {
        ContentType = "text/css",
        Content = System.IO.File.ReadAllText(@"FitTrackHtml/edzesnaplostyle.css")
    };}

[HttpGet("statisztikak.html")]
public ContentResult StatisztikakFile(){return new ContentResult     {
        ContentType = "text/html",
        Content = System.IO.File.ReadAllText(@"FitTrackHtml/statisztikak.html")
    };}
[HttpGet("statisztikakstyle.css")]
public ContentResult StatisztikaStylekFile(){return new ContentResult     {
        ContentType = "text/css",
        Content = System.IO.File.ReadAllText(@"FitTrackHtml/statisztikakstyle.css")
    };}
[HttpGet("gyakorlatok.html")]
public ContentResult GyakorlatokFile(){return new ContentResult     {
        ContentType = "text/html",
        Content = System.IO.File.ReadAllText(@"FitTrackHtml/gyakorlatok.html")
    };}
[HttpGet("gyakorlatokstyle.css")]
public ContentResult GyakorlatokStyleFile(){return new ContentResult     {
        ContentType = "text/css",
        Content = System.IO.File.ReadAllText(@"FitTrackHtml/gyakorlatokstyle.css")
    };}
[HttpGet("login.html")]
public ContentResult LoginFile(){return new ContentResult     {
        ContentType = "text/html",
        Content = System.IO.File.ReadAllText(@"FitTrackHtml/login.html")
    };}
[HttpGet("loginstyle.css")]
public ContentResult LoginStyleFile(){return new ContentResult     {
        ContentType = "text/css",
        Content = System.IO.File.ReadAllText(@"FitTrackHtml/loginstyle.css")
    };}
}
