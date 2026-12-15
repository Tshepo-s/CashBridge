using CashBridge.Api.Models;using CashBridge.Api.Services;using Microsoft.AspNetCore.Mvc;
namespace CashBridge.Api.Controllers;
[ApiController,Route("api/agent")]
public sealed class AgentController(AgentAccessService access,CashBridgeService cash):ControllerBase
{
 [HttpGet("profile")] public async Task<IActionResult> Profile(){var a=await access.RequireAgentAsync(HttpContext);return a is null?Unauthorized(new{message="Agent access required."}):Ok(a);}
 [HttpGet("dashboard")] public async Task<IActionResult> Dashboard(){var a=await access.RequireAgentAsync(HttpContext);return a is null?Unauthorized(new{message="Agent access required."}):Ok(await cash.DashboardAsync(a));}
 [HttpPost("deposits")] public async Task<IActionResult> Deposit(DepositRequest r){var a=await access.RequireAgentAsync(HttpContext);if(a is null)return Unauthorized(new{message="Agent access required."});try{return Ok(await cash.DepositAsync(a,r));}catch(ArgumentException e){return BadRequest(new{message=e.Message});}}
 [HttpGet("transactions")] public async Task<IActionResult> Transactions([FromQuery]TransactionQuery f){var a=await access.RequireAgentAsync(HttpContext);return a is null?Unauthorized(new{message="Agent access required."}):Ok(await cash.HistoryAsync(a,f));}
}
