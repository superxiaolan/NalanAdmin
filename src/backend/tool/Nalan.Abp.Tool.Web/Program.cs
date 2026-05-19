using Nalan.Abp.Tool.Web;


var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls(builder.Configuration["App:SelfUrl"]);
builder.Host.UseAutofac();
await builder.Services.AddApplicationAsync<NalanAbpToolWebModule>();
var app = builder.Build();

await app.InitializeApplicationAsync();
await app.RunAsync();