using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiddingSystem.Domain.Entities
{
    public class Bid_
    {
        public Guid Id { get; set; }    
        public Guid AuctionId { get; set; }
        public Guid BidderId { get; set; }  

        
        public decimal Amount {  get; set; }
        public DateTime PlacedAt { get; set; }
    }
}
