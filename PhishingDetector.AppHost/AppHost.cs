var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.PhishingDetector_Api>("phishingdetector-api")
    .WithHttpEndpoint(5002, name: "public");

builder.Build().Run();
