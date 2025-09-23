using Kukushka.Data.Entities;
using Kukushka.Data.Repositories.Base;
using SQLite;

namespace Kukushka.Data.Repositories;

public class ProfilesRepository(ISQLiteAsyncConnection connection) : BaseSQLRepository<ProfileEntity>(connection);