using FirebaseAdmin.Auth;
namespace CashBridge.Api.Services;
public sealed class FirebaseTokenService
{
 public async Task<FirebaseToken?> VerifyAsync(HttpContext context)
 {
  var header=context.Request.Headers.Authorization.ToString();
  if(!header.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)) return null;
  try{return await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(header[7..].Trim());}
  catch(FirebaseAuthException){return null;}
 }
}
