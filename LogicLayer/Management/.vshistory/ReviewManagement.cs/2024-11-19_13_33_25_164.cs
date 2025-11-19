using DomainLayer.Interfaces;
using LogicLayer.ManagementInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Management
{
    public class ReviewManagement : IReviewManagement
    {
        private readonly IReviewData reviewData;
        public ReviewManagement(IReviewData reviewData) 
        { 
            this.reviewData = reviewData;
        }
    }
}
