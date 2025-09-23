using System;
using System.IO;
using System.Threading.Tasks;
using Kukushka.Data.Primitives;

namespace Kukushka.Data.Repositories.Base;

public interface IFileRepository
{
    public Task<Guid?> Upload(Stream stream, string fileName);
    
    public Task<bool> CopyTo(Guid id, Stream stream);
    
    public Task<Stream?> OpenRead(Guid id);
    
    public Task<bool> Delete(Guid id);

    public Task<EntityFileInfo?> GetFileInfo(Guid id);
}