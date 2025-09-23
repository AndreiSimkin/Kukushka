using System;
using Kukushka.Data.Entities.Base;
using SQLite;

namespace Kukushka.Data.Entities;

public class ProfileEntity : BaseEntity
{
    public string UserName { get; init; } = string.Empty;

    public Guid? PhotoId { get; set; }
}