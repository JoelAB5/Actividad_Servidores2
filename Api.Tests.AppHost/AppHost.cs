var builder = DistributedApplication.CreateBuilder(args);

var bd = builder.AddSqlServer("tests-bdserver")
    .WithLifetime(ContainerLifetime.Persistent)
    .AddDatabase("bd");

builder.AddProject<Projects.Api>("api-tests")
    .WithReference(bd)
    .WaitFor(bd);

builder.Build().Run();
