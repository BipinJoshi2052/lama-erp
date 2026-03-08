var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.LamaERP_ApiGateway>("apigateway");

builder.Build().Run();
