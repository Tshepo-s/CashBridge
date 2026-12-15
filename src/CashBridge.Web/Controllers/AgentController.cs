using CashBridge.Web.Models;using CashBridge.Web.Services;using Microsoft.AspNetCore.Mvc;
namespace CashBridge.Web.Controllers;
public sealed class AgentController(CashBridgeApiClient api):Controller
{
 private bool Agent=>HttpContext.Session.GetString("Role")=="AGENT";
 public async Task<IActionResult> Dashboard(){if(!Agent)return RedirectToAction("Login","Account");try{return View(await api.Get<DashboardVm>("api/agent/dashboard"));}catch(Exception e){TempData["Error"]=e.Message;return View(new DashboardVm(0,0,0,[]));}}
 public IActionResult CustomerNotice()=>View();
 [HttpGet]public IActionResult Deposit()=>Agent?View(new DepositVm()):RedirectToAction("Login","Account");
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> Deposit(DepositVm m){if(!Agent)return RedirectToAction("Login","Account");if(!ModelState.IsValid)return View(m);try{return View("DepositSuccess",await api.Post<DepositResult>("api/agent/deposits",m));}catch(Exception e){ModelState.AddModelError("",e.Message);return View(m);}}
 [HttpGet]public IActionResult CreateVoucher()=>Agent?View(new VoucherVm()):RedirectToAction("Login","Account");
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> CreateVoucher(VoucherVm m){if(!Agent)return RedirectToAction("Login","Account");if(!ModelState.IsValid)return View(m);try{return View("VoucherCreated",await api.Post<VoucherResult>("api/vouchers",m));}catch(Exception e){ModelState.AddModelError("",e.Message);return View(m);}}
 [HttpGet]public IActionResult RedeemVoucher()=>Agent?View(new RedeemVm()):RedirectToAction("Login","Account");
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> RedeemVoucher(RedeemVm m){if(!Agent)return RedirectToAction("Login","Account");if(!ModelState.IsValid)return View(m);try{return View("VoucherRedeemed",await api.Post<RedeemResult>("api/vouchers/redeem",m));}catch(Exception e){ModelState.AddModelError("",e.Message);return View(m);}}
 public async Task<IActionResult> History(string? search,DateOnly? date,string? type){if(!Agent)return RedirectToAction("Login","Account");var q=new List<string>();if(!string.IsNullOrWhiteSpace(search))q.Add("search="+Uri.EscapeDataString(search));if(date.HasValue)q.Add("date="+date.Value.ToString("yyyy-MM-dd"));if(!string.IsNullOrWhiteSpace(type))q.Add("type="+Uri.EscapeDataString(type));ViewBag.Search=search;ViewBag.Date=date?.ToString("yyyy-MM-dd");ViewBag.Type=type;try{return View(await api.Get<List<TransactionItem>>("api/agent/transactions"+(q.Count>0?"?"+string.Join("&",q):"")));}catch(Exception e){TempData["Error"]=e.Message;return View(new List<TransactionItem>());}}
}
