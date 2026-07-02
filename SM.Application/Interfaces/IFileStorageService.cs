using System;

namespace SM.Application.Interfaces;

public interface IFileStorageService
{
      Task<string> SaveFileAsync(Stream fileStream, string fileName, string contentType);
      Task<Stream> GetFileAsync(string fileName);
      Task<bool> DeleteFileAsync(string fileName);
      Task<string> GetFileUrlAsync(string fileName);
}
