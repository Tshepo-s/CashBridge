using CashBridge.Api.Models;
using CashBridge.Api.Services;
using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Mvc;
namespace CashBridge.Api.Controllers;
[ApiController,Route("api/auth")]
public sealed class AuthController(FirebaseIdentityService identity,FirestoreDb db,AgentAccessService access):ControllerBase
{
 [HttpPost("register")] public async Task<IActionResult> Register(RegisterRequest r,CancellationToken ct){try{using var j=await identity.RegisterAsync(r.Email,r.Password,ct);var x=j.RootElement;var uid=x.GetProperty("localId").GetString()!;await db.Collection("users").Document(uid).SetAsync(new Dictionary<string,object>{{"name",r.Name.Trim()},{"role","AGENT"},{"phone",r.Phone.Trim()},{"shopName",r.ShopName?.Trim()??""},{"email",r.Email.Trim()},{"createdAt",Timestamp.GetCurrentTimestamp()}});return Ok(new AuthResponse(x.GetProperty("idToken").GetString()!,x.GetProperty("refreshToken").GetString()!,uid,r.Email,"CUSTOMER"));}catch(InvalidOperationException e){return BadRequest(new{message=e.Message});}}
 [HttpPost("login")] public async Task<IActionResult> Login(LoginRequest r,CancellationToken ct){try{using var j=await identity.LoginAsync(r.Email,r.Password,ct);var x=j.RootElement;var token=x.GetProperty("idToken").GetString()!;var ctx=new DefaultHttpContext();ctx.Request.Headers.Authorization="Bearer "+token;var p=await access.GetProfileAsync(ctx);return Ok(new AuthResponse(token,x.GetProperty("refreshToken").GetString()!,x.GetProperty("localId").GetString()!,r.Email,p?.Role??"CUSTOMER"));}catch(InvalidOperationException e){return Unauthorized(new{message=e.Message});}}
}
