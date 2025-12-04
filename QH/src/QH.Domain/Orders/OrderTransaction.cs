using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace QH.Orders
{
    public class OrderTransaction : AuditedEntity<Guid>
    {
        public string Code { get; private set; }
        public Guid OrderId { get; private set; }
        public Guid? UserId { get; private set; }
        public string Type { get; private set; }
        public string Status { get; private set; }
        public string Note { get; private set; }
    }
}
