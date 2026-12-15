using System.ComponentModel.DataAnnotations;
namespace CashBridge.Api.Models;
public sealed class RegisterRequest { [Required, StringLength(100, MinimumLength=2)] public string Name {get;set;}=""; [Required] public string Phone {get;set;}=""; public string? ShopName {get;set;} [Required,EmailAddress] public string Email {get;set;}=""; [Required,MinLength(8)] public string Password {get;set;}=""; }
public sealed class LoginRequest { [Required,EmailAddress] public string Email {get;set;}=""; [Required] public string Password {get;set;}=""; }
public sealed class DepositRequest {
    [Range(
    typeof(decimal),
    "0.01",
    "4999.99",
    ParseLimitsInInvariantCulture = true,
    ConvertValueInInvariantCulture = true)]
    public decimal Amount { get; set; }
    [Required,StringLength(100,MinimumLength=2)] public string ReceiverName {get;set;}=""; [Required] public string ReceiverBank {get;set;}=""; [Required,RegularExpression(@"^\d{6,20}$")] public string ReceiverAccount {get;set;}=""; }
public sealed class CreateVoucherRequest
{
    [Range(typeof(decimal), "0.01", "4999.99",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    public decimal Amount { get; set; }
    [Required,StringLength(100,MinimumLength=2)] public string SenderName {get;set;}=""; }
public sealed class RedeemVoucherRequest { [Required,RegularExpression(@"^CB-\d{4}-\d{3}$")] public string Code {get;set;}=""; [Required,RegularExpression(@"^\d{4}$")] public string Pin {get;set;}=""; [Required,RegularExpression(@"^\d{13}$")] public string IdNumber {get;set;}=""; }
public sealed class TransactionQuery { public string? Search {get;set;} public DateOnly? Date {get;set;} public string? Type {get;set;} }
public sealed record AuthResponse(string IdToken,string RefreshToken,string LocalId,string Email,string Role);
public sealed record UserProfile(string Uid,string Name,string Role,string Phone,string ShopName,string Email);
public sealed record TransactionResponse(string Id,string Type,decimal Amount,string SenderName,string ReceiverName,string ReceiverBank,string ReceiverAccount,string Status,DateTime CreatedAt,string AgentId,string AgentName,decimal Commission,string? VoucherCode);
public sealed record DashboardResponse(decimal TodayTotal,decimal CommissionEarned,int TransactionCount,IReadOnlyList<TransactionResponse> RecentTransactions);
public sealed record DepositResponse(string Id,string Reference,decimal Amount,string ReceiverName,string ReceiverBank,string AccountLastFour,decimal Commission,DateTime CreatedAt,string Status,bool Simulated);
public sealed record VoucherResponse(string Code,string Pin,decimal Amount,string SenderName,string Status);
public sealed record RedeemResponse(string Code,decimal Amount,string SenderName,string Status);
