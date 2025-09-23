using System;
using SQLite;

namespace Kukushka.Data.Entities.Base;

public class BaseEntity : IEntity
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();
}