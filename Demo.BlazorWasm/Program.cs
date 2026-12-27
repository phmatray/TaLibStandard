using DaisyBlazor;
using Demo.BlazorWasm;
using Ducky;
using Ducky.Blazor;
using Ducky.Generated;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddDaisyBlazor();
builder.Services.AddDucky(ducky => ducky.AddDuckyGenerated_Demo_BlazorWasm().AddBlazor());

await builder.Build().RunAsync();
