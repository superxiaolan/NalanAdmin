using Nalan.Framework.AuditLogging.Domain.Entities;

namespace Nalan.Framework.AuditLogging.Domain;

public class EntityChangeWithUsername
{
    public EntityChangeEntity EntityChange { get; set; }

    public string UserName { get; set; }
}
