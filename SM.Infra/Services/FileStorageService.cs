using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SM.Application.Interfaces;

namespace SM.Infra.Services;

public class FileStorageService : IFileStorageService
{
      readonly string storagePath;
      readonly IWebHostEnvironment environment;
      readonly IHttpContextAccessor accessor;

      public FileStorageService(IWebHostEnvironment webHost, IHttpContextAccessor httpContext)
      {
            environment = webHost;
            accessor = httpContext;
            storagePath = Path.Combine(environment.WebRootPath ?? "wwwroot", "uploads");
            System.Console.WriteLine($"-->Storage Path: {storagePath}");

            if (!Directory.Exists(storagePath))
                  Directory.CreateDirectory(storagePath);
      }
      public Task<bool> DeleteFileAsync(string fileName)
      {
            throw new NotImplementedException();
      }

      public Task<Stream> GetFileAsync(string fileName)
      {
            throw new NotImplementedException();
      }

      public Task<string> GetFileUrlAsync(string fileName)
      {
            throw new NotImplementedException();
      }

      public Task<string> SaveFileAsync(Stream fileStream, string fileName, string contentType)
      {
            throw new NotImplementedException();
      }
}
