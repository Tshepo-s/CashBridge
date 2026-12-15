using CashBridge.Api.Services;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var projectId = builder.Configuration["Firebase:ProjectId"];
if (string.IsNullOrWhiteSpace(projectId))
    throw new InvalidOperationException("Firebase:ProjectId is required.");

var webApiKey = builder.Configuration["Firebase:WebApiKey"];
if (string.IsNullOrWhiteSpace(webApiKey) || webApiKey.StartsWith("YOUR_", StringComparison.OrdinalIgnoreCase))
    throw new InvalidOperationException("Set Firebase:WebApiKey using .NET User Secrets or an environment variable.");

var pinPepper = builder.Configuration["Voucher:PinPepper"];
if (string.IsNullOrWhiteSpace(pinPepper) || pinPepper.Length < 32 || pinPepper.StartsWith("REPLACE_", StringComparison.OrdinalIgnoreCase))
    throw new InvalidOperationException("Set Voucher:PinPepper to a random secret containing at least 32 characters.");

var servicePath = builder.Configuration["Firebase:ServiceAccountPath"] ?? "firebase-service-account.json";
var credentialPath = Path.IsPathRooted(servicePath)
    ? servicePath
    : Path.Combine(builder.Environment.ContentRootPath, servicePath);

if (!File.Exists(credentialPath))
    throw new FileNotFoundException("Firebase service account JSON was not found.", credentialPath);

var credential = GoogleCredential.FromFile(credentialPath);
FirebaseApp.Create(new AppOptions { Credential = credential, ProjectId = projectId });
builder.Services.AddSingleton(new FirestoreDbBuilder { ProjectId = projectId, Credential = credential }.Build());
builder.Services.AddHttpClient<FirebaseIdentityService>();
builder.Services.AddScoped<FirebaseTokenService>();
builder.Services.AddScoped<AgentAccessService>();
builder.Services.AddScoped<CashBridgeService>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
