using CashBridge.Web.Models;using CashBridge.Web.Services;using Microsoft.AspNetCore.Mvc;
namespace CashBridge.Web.Controllers;
public sealed class AccountController(CashBridgeApiClient api):Controller
{
 [HttpGet]public IActionResult Login()=>View(new LoginVm());
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> Login(LoginVm m){if(!ModelState.IsValid)return View(m);try{var a=await api.Post<AuthResult>("api/auth/login",m);HttpContext.Session.SetString("IdToken",a.IdToken);HttpContext.Session.SetString("Role",a.Role);return RedirectToAction(a.Role=="AGENT"?"Dashboard":"CustomerNotice","Agent");}catch(Exception e){ModelState.AddModelError("",e.Message);return View(m);}}
 [HttpGet]public IActionResult Register()=>View(new RegisterVm());
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> Register(RegisterVm m){if(!ModelState.IsValid)return View(m);try{var a=await api.Post<AuthResult>("api/auth/register",m);HttpContext.Session.SetString("IdToken",a.IdToken);HttpContext.Session.SetString("Role",a.Role);TempData["Message"]="Account created. Agent access requires administrator approval.";return RedirectToAction("CustomerNotice","Agent");}catch(Exception e){ModelState.AddModelError("",e.Message);return View(m);}}
 public IActionResult Logout(){HttpContext.Session.Clear();return RedirectToAction("Index","Home");}
}
