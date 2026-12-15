using System.Net.Http.Json;
using System.Text.Json;
namespace CashBridge.Api.Services;
public sealed class FirebaseIdentityService(HttpClient http,IConfiguration config)
{
 private readonly string apiKey=config["Firebase:WebApiKey"]??throw new InvalidOperationException("Firebase:WebApiKey is required.");
 public Task<JsonDocument> RegisterAsync(string email,string password,CancellationToken ct)=>Send("accounts:signUp",email,password,ct);
 public Task<JsonDocument> LoginAsync(string email,string password,CancellationToken ct)=>Send("accounts:signInWithPassword",email,password,ct);
 private async Task<JsonDocument> Send(string method,string email,string password,CancellationToken ct)
 {
  using var response=await http.PostAsJsonAsync($"https://identitytoolkit.googleapis.com/v1/{method}?key={apiKey}",new{email,password,returnSecureToken=true},ct);
  var body=await response.Content.ReadAsStringAsync(ct);
  if(!response.IsSuccessStatusCode){var message="Firebase Authentication failed.";try{using var error=JsonDocument.Parse(body);message=error.RootElement.GetProperty("error").GetProperty("message").GetString()??message;}catch(JsonException){}throw new InvalidOperationException(message);}
  return JsonDocument.Parse(body);
 }
}
