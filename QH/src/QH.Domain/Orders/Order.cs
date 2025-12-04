using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace QH.Orders
{
    public class Order : FullAuditedAggregateRoot<Guid>
    {
        public string Code { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
        public string ShippingMethod { get; set; }
        public double ShippingFee { get; set; }
        public double Tax { get; set; }
        public double SubTotal { get; private set; }
        public double Discount { get; set; }
        public double GrandTotal { get; private set; }
        public string CustomerName { get; set; }
        public string CustomerPhoneNumber { get; set; }
        public string CustomerAddress { get; set; }
        public Guid? CustomerUserId { get; set; }
    }
}
