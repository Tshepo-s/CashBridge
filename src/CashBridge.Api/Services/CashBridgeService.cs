using CashBridge.Api.Models;
using Google.Cloud.Firestore;
using System.Security.Cryptography;
using System.Text;
namespace CashBridge.Api.Services;
public sealed class CashBridgeService(FirestoreDb db,IConfiguration config)
{
 private static readonly string[] Banks=["FNB","Standard Bank","Capitec","Nedbank","Absa"];
 private readonly string pepper=config["Voucher:PinPepper"]??throw new InvalidOperationException("Voucher:PinPepper is required.");
 public async Task<DepositResponse> DepositAsync(UserProfile agent,DepositRequest r)
 {
  Amount(r.Amount);if(!Banks.Contains(r.ReceiverBank,StringComparer.Ordinal))throw new ArgumentException("Select a supported bank.");
  var fee=Math.Round(r.Amount*.02m,2,MidpointRounding.AwayFromZero);var now=Timestamp.GetCurrentTimestamp();var doc=db.Collection("transactions").Document();var agentName=AgentName(agent);
  await doc.SetAsync(new Dictionary<string,object>{{"type","DIRECT"},{"amount",(double)r.Amount},{"senderName","Cash customer"},{"receiverName",r.ReceiverName.Trim()},{"receiverBank",r.ReceiverBank},{"receiverAccount",r.ReceiverAccount},{"status","COMPLETED"},{"createdAt",now},{"agentId",agent.Uid},{"agentName",agentName},{"commission",(double)fee},{"bankService","MOCK"},{"simulated",true}});
  return new DepositResponse(doc.Id,doc.Id[..12].ToUpperInvariant(),r.Amount,r.ReceiverName.Trim(),r.ReceiverBank,"****"+r.ReceiverAccount[^4..],fee,now.ToDateTime(),"COMPLETED",true);
 }
 public async Task<VoucherResponse> CreateVoucherAsync(UserProfile agent,CreateVoucherRequest r)
 {
  Amount(r.Amount);var agentName=AgentName(agent);var fee=Math.Round(r.Amount*.02m,2,MidpointRounding.AwayFromZero);
  for(var i=0;i<5;i++)
  {
   var code=$"CB-{RandomNumberGenerator.GetInt32(1000,10000)}-{RandomNumberGenerator.GetInt32(100,1000)}";var pin=RandomNumberGenerator.GetInt32(1000,10000).ToString();var vr=db.Collection("vouchers").Document(code);var tr=db.Collection("transactions").Document();
   var created=await db.RunTransactionAsync(async tx=>{var existing=await tx.GetSnapshotAsync(vr);if(existing.Exists)return false;var now=Timestamp.GetCurrentTimestamp();tx.Create(vr,new Dictionary<string,object>{{"code",code},{"pinHash",Hash(code,pin)},{"amount",(double)r.Amount},{"senderName",r.SenderName.Trim()},{"status","ACTIVE"},{"createdAt",now},{"redeemedAt",null!},{"agentId",agent.Uid},{"agentName",agentName},{"commission",(double)fee}});tx.Create(tr,new Dictionary<string,object>{{"type","VOUCHER"},{"amount",(double)r.Amount},{"senderName",r.SenderName.Trim()},{"receiverName",""},{"receiverBank",""},{"receiverAccount",""},{"status","COMPLETED"},{"voucherCode",code},{"createdAt",now},{"agentId",agent.Uid},{"agentName",agentName},{"commission",(double)fee}});return true;});
   if(created)return new VoucherResponse(code,pin,r.Amount,r.SenderName.Trim(),"ACTIVE");
  }
  throw new InvalidOperationException("Could not create a unique voucher. Try again.");
 }
 public async Task<RedeemResponse> RedeemAsync(UserProfile agent,RedeemVoucherRequest r)
 {
  var code=r.Code.ToUpperInvariant();var vr=db.Collection("vouchers").Document(code);var tr=db.Collection("transactions").Document();
  return await db.RunTransactionAsync(async tx=>{var snap=await tx.GetSnapshotAsync(vr);if(!snap.Exists)throw new InvalidOperationException("Voucher was not found.");var d=snap.ToDictionary();if(Str(d,"status")!="ACTIVE")throw new InvalidOperationException("This voucher has already been redeemed.");var stored=Encoding.UTF8.GetBytes(Str(d,"pinHash"));var supplied=Encoding.UTF8.GetBytes(Hash(code,r.Pin));if(stored.Length!=supplied.Length||!CryptographicOperations.FixedTimeEquals(stored,supplied))throw new InvalidOperationException("Voucher code or PIN is incorrect.");var amount=Convert.ToDecimal(d["amount"]);var sender=Str(d,"senderName");var now=Timestamp.GetCurrentTimestamp();tx.Update(vr,new Dictionary<string,object>{{"status","REDEEMED"},{"redeemedAt",now},{"recipientIdLast4",r.IdNumber[^4..]},{"redeemedByAgentId",agent.Uid}});tx.Create(tr,new Dictionary<string,object>{{"type","VOUCHER_REDEMPTION"},{"amount",(double)amount},{"senderName",sender},{"receiverName","Voucher recipient"},{"receiverBank",""},{"receiverAccount",""},{"status","COMPLETED"},{"voucherCode",code},{"createdAt",now},{"agentId",agent.Uid},{"agentName",AgentName(agent)},{"commission",0d}});return new RedeemResponse(code,amount,sender,"REDEEMED");});
 }
 public async Task<DashboardResponse> DashboardAsync(UserProfile agent)
 {
  var rows=await Transactions(agent.Uid,500);
  var today=DateTime.UtcNow.AddHours(2).Date;
  var todays=rows.Where(x=>x.CreatedAt.ToUniversalTime().AddHours(2).Date==today&&x.Status=="COMPLETED").ToList();
  var depositRows=todays.Where(x=>x.Type=="DIRECT"||x.Type=="VOUCHER").ToList();
  return new DashboardResponse(depositRows.Sum(x=>x.Amount),depositRows.Sum(x=>x.Commission),todays.Count,rows.Take(8).Select(ToResponse).ToList());
 }
 public async Task<IReadOnlyList<TransactionResponse>> HistoryAsync(UserProfile agent,TransactionQuery f)
 {
  IEnumerable<TransactionRecord> q=await Transactions(agent.Uid,500);
  if(!string.IsNullOrWhiteSpace(f.Type))q=q.Where(x=>x.Type.Equals(f.Type,StringComparison.OrdinalIgnoreCase));
  if(f.Date.HasValue)q=q.Where(x=>x.CreatedAt.ToUniversalTime().AddHours(2).Date==f.Date.Value.ToDateTime(TimeOnly.MinValue).Date);
  if(!string.IsNullOrWhiteSpace(f.Search))
  {
   var s=f.Search.Trim();
   q=q.Where(x=>(x.VoucherCode??"").Contains(s,StringComparison.OrdinalIgnoreCase)||x.ReceiverAccount.Contains(s,StringComparison.OrdinalIgnoreCase)||x.ReceiverName.Contains(s,StringComparison.OrdinalIgnoreCase)||x.SenderName.Contains(s,StringComparison.OrdinalIgnoreCase));
  }
  return q.Select(ToResponse).ToList();
 }
 private async Task<List<TransactionRecord>> Transactions(string uid,int take)
 {
  // Equality-only query avoids requiring a Firestore composite index for agentId + createdAt.
  var snap=await db.Collection("transactions").WhereEqualTo("agentId",uid).GetSnapshotAsync();
  return snap.Documents.Select(doc=>
  {
   var d=doc.ToDictionary();
   var created=d.TryGetValue("createdAt",out var c)&&c is Timestamp t?t.ToDateTime():DateTime.UtcNow;
   return new TransactionRecord(doc.Id,Str(d,"type"),Convert.ToDecimal(d["amount"]),Str(d,"senderName"),Str(d,"receiverName"),Str(d,"receiverBank"),Str(d,"receiverAccount"),Str(d,"status"),created,Str(d,"agentId"),Str(d,"agentName"),Convert.ToDecimal(d.GetValueOrDefault("commission",0d)),d.GetValueOrDefault("voucherCode")?.ToString());
  }).OrderByDescending(x=>x.CreatedAt).Take(take).ToList();
 }
 private static TransactionResponse ToResponse(TransactionRecord x)
 {
  var account=x.ReceiverAccount.Length>4?"****"+x.ReceiverAccount[^4..]:x.ReceiverAccount;
  return new TransactionResponse(x.Id,x.Type,x.Amount,x.SenderName,x.ReceiverName,x.ReceiverBank,account,x.Status,x.CreatedAt,x.AgentId,x.AgentName,x.Commission,x.VoucherCode);
 }
 private sealed record TransactionRecord(string Id,string Type,decimal Amount,string SenderName,string ReceiverName,string ReceiverBank,string ReceiverAccount,string Status,DateTime CreatedAt,string AgentId,string AgentName,decimal Commission,string? VoucherCode);
 private string Hash(string code,string pin){using var h=new HMACSHA256(Encoding.UTF8.GetBytes(pepper));return Convert.ToHexString(h.ComputeHash(Encoding.UTF8.GetBytes(code+":"+pin)));}
 private static string Str(Dictionary<string,object>d,string k)=>d.TryGetValue(k,out var v)?v?.ToString()??"":"";
 private static string AgentName(UserProfile p)=>string.IsNullOrWhiteSpace(p.ShopName)?p.Name:p.ShopName;
 private static void Amount(decimal a){if(a<=0||a>=5000)throw new ArgumentOutOfRangeException(nameof(a),"Amount must be greater than R0 and less than R5,000.");}
}
