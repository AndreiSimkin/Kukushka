using System;
using System.IO;
using System.Threading.Tasks;
using Kukushka.Data.Primitives;
using LiteDB.Async;

namespace Kukushka.Data.Repositories.Base;

public class BaseFileRepository(ILiteDatabaseAsync connection, string repositoryName) : IFileRepository
{
    private readonly ILiteStorageAsync<Guid> _fileSystem =
        connection.GetStorage<Guid>($"_{repositoryName}Files", $"_{repositoryName}Chunks");

    public async Task<Guid?> Upload(Stream stream, string fileName)
    {
        Guid id = Guid.NewGuid();
        await _fileSystem.UploadAsync(id, fileName, stream);
        return id;
    }

    public async Task<bool> CopyTo(Guid id, Stream stream)
    {
        var file = await _fileSystem.FindByIdAsync(id);

        if (file == null)
            return false;
        
        file.CopyTo(stream);
        return true;
    }

    public async Task<Stream?> OpenRead(Guid id)
    {
        var file = await _fileSystem.FindByIdAsync(id);
        if (file == null)
            return null;
        
        return file.OpenRead();
    }

    public async Task<bool> Delete(Guid id)
        => await _fileSystem.DeleteAsync(id);

    public async Task<EntityFileInfo?> GetFileInfo(Guid id)
    {
        var file = await _fileSystem.FindByIdAsync(id);
        if (file == null)
            return null;
        
        return new EntityFileInfo(file.Filename, file.Length, file.UploadDate);
    }
}