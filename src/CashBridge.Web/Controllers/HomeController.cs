using Microsoft.AspNetCore.Mvc;namespace CashBridge.Web.Controllers;public sealed class HomeController:Controller{public IActionResult Index()=>View();public IActionResult Error()=>View();}
