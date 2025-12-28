using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BiddingSystem.Domain.Entities;
using BiddingSystem.Domain.Enums;

namespace BiddingSystem.Domain.Entities
{
    public class Auction
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = null!;
        public decimal StartingPrice {  get; set; } 
        public decimal? BuyoutPrice { get; set; }   
        public DateTime StartTime { get; set; } 
        public DateTime EndTime { get; set; }
        public AuctionStatus Status { get; set; }   
        public Guid CollectorId { get; set; }


    }
}
