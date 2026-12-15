using CashBridge.Api.Models;
using Google.Cloud.Firestore;
namespace CashBridge.Api.Services;
public sealed class AgentAccessService(FirestoreDb db,FirebaseTokenService tokens)
{
 public async Task<UserProfile?> GetProfileAsync(HttpContext context)
 {
  var token=await tokens.VerifyAsync(context); if(token is null)return null;
  var snap=await db.Collection("users").Document(token.Uid).GetSnapshotAsync(); if(!snap.Exists)return null;
  var d=snap.ToDictionary(); string S(string k)=>d.TryGetValue(k,out var v)?v?.ToString()??"":"";
  return new UserProfile(token.Uid,S("name"),S("role"),S("phone"),S("shopName"),token.Claims.TryGetValue("email",out var email)?email?.ToString()??"":"");
 }
 public async Task<UserProfile?> RequireAgentAsync(HttpContext context){var p=await GetProfileAsync(context);return p?.Role=="AGENT"?p:null;}
}
