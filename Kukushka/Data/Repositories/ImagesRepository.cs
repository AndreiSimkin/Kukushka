using Kukushka.Data.Repositories.Base;
using LiteDB.Async;

namespace Kukushka.Data.Repositories;

public class ImagesRepository(ILiteDatabaseAsync connection) : BaseFileRepository(connection, nameof(ImagesRepository));