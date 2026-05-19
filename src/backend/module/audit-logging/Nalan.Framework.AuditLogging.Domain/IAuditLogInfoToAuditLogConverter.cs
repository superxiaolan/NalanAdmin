using System.Threading.Tasks;
using Volo.Abp.Auditing;
using Nalan.Framework.AuditLogging.Domain.Entities;

namespace Nalan.Framework.AuditLogging.Domain;

public interface IAuditLogInfoToAuditLogConverter
{
    Task<AuditLogAggregateRoot> ConvertAsync(AuditLogInfo auditLogInfo);
}
