var builder = DistributedApplication.CreateBuilder(args);

var defaultDashboardAppHttpPort = 18888;
var myDashboardAppHttpPort = 5020;
builder.AddDockerComposeEnvironment("prod")
    .WithDashboard(conf =>
    {
        conf.WithEndpoint("http", ep =>
        {
            ep.Port = myDashboardAppHttpPort;
            ep.TargetPort = defaultDashboardAppHttpPort;
            ep.Transport = "http";
            ep.IsExternal = true;
        });
        conf.WithEnvironment(ev => ev.EnvironmentVariables.Add("PORT", $"{defaultDashboardAppHttpPort}"));
        //Disable if exposed to public!
        conf.WithEnvironment(ev => ev.EnvironmentVariables.Add("ASPIRE_DASHBOARD_UNSECURED_ALLOW_ANONYMOUS", $"{true}"));
    });

var defaultAspNetCoreHttpPort = 8080;
var myApiHttpPort = 5010;
var myWasmHttpPort = 5011;

var api = builder.AddProject<Projects.DemoApi>("demoapi", opt => opt.ExcludeLaunchProfile = true)
    .WithHttpEndpoint(myApiHttpPort, defaultAspNetCoreHttpPort, env: "PORT")
    .WithExternalHttpEndpoints();

var wasm = builder.AddProject<Projects.DemoBlazor>("demowasm", opt => opt.ExcludeLaunchProfile = true)
    .WithHttpEndpoint(myWasmHttpPort, defaultAspNetCoreHttpPort, env: "PORT")
    .WithExternalHttpEndpoints();

//Possible todo: Add cloudflared tunnel container to expose to web.

builder.Build().Run();