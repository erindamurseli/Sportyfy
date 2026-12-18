var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("sportyfy", "../Sportyfy/Sportyfy.csproj");

builder.Build().Run();
