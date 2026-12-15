using CashBridge.Api.Models;using CashBridge.Api.Services;using Microsoft.AspNetCore.Mvc;
namespace CashBridge.Api.Controllers;
[ApiController,Route("api/vouchers")]
public sealed class VouchersController(AgentAccessService access,CashBridgeService cash):ControllerBase
{
 [HttpPost] public async Task<IActionResult> Create(CreateVoucherRequest r){var a=await access.RequireAgentAsync(HttpContext);if(a is null)return Unauthorized(new{message="Agent access required."});try{return Ok(await cash.CreateVoucherAsync(a,r));}catch(ArgumentException e){return BadRequest(new{message=e.Message});}}
 [HttpPost("redeem")] public async Task<IActionResult> Redeem(RedeemVoucherRequest r){var a=await access.RequireAgentAsync(HttpContext);if(a is null)return Unauthorized(new{message="Agent access required."});try{return Ok(await cash.RedeemAsync(a,r));}catch(InvalidOperationException e){return BadRequest(new{message=e.Message});}}
}
