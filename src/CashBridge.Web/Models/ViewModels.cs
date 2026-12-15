using System.ComponentModel.DataAnnotations;
namespace CashBridge.Web.Models;
public sealed class LoginVm{[Required,EmailAddress]public string Email{get;set;}="";[Required,DataType(DataType.Password)]public string Password{get;set;}="";}
public sealed class RegisterVm{[Required,StringLength(100,MinimumLength=2)]public string Name{get;set;}="";[Required]public string Phone{get;set;}="";public string? ShopName{get;set;}[Required,EmailAddress]public string Email{get;set;}="";[Required,MinLength(8),DataType(DataType.Password)]public string Password{get;set;}="";}
public sealed class DepositVm
{
    [Range(typeof(decimal), "0.01", "4999.99",
         ParseLimitsInInvariantCulture = true,
         ConvertValueInInvariantCulture = true)]
    public decimal Amount { get; set; }

  
    [Required]public string ReceiverName{get;set;}="";[Required]public string ReceiverBank{get;set;}="";[Required,RegularExpression(@"^\d{6,20}$")]public string ReceiverAccount{get;set;}="";}
public sealed class VoucherVm
{
    [Range(typeof(decimal), "0.01", "4999.99",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    public decimal Amount { get; set; }
    [Required]public string SenderName{get;set;}="";}
public sealed class RedeemVm{[Required,RegularExpression(@"^CB-\d{4}-\d{3}$")]public string Code{get;set;}="";[Required,RegularExpression(@"^\d{4}$")]public string Pin{get;set;}="";[Required,RegularExpression(@"^\d{13}$")]public string IdNumber{get;set;}="";}
public sealed record AuthResult(string IdToken,string RefreshToken,string LocalId,string Email,string Role);
public sealed record TransactionItem(string Id,string Type,decimal Amount,string SenderName,string ReceiverName,string ReceiverBank,string ReceiverAccount,string Status,DateTime CreatedAt,string AgentId,string AgentName,decimal Commission,string? VoucherCode);
public sealed record DashboardVm(decimal TodayTotal,decimal CommissionEarned,int TransactionCount,IReadOnlyList<TransactionItem> RecentTransactions);
public sealed record DepositResult(string Id,string Reference,decimal Amount,string ReceiverName,string ReceiverBank,string AccountLastFour,decimal Commission,DateTime CreatedAt,string Status,bool Simulated);
public sealed record VoucherResult(string Code,string Pin,decimal Amount,string SenderName,string Status);
public sealed record RedeemResult(string Code,decimal Amount,string SenderName,string Status);
