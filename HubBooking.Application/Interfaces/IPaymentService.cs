using HubBooking.Application.Dto;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HubBooking.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<string> InitiatePayment(CheckoutDto checkout);
        Task<bool> ConfirmPayment(string transactionId);
        Task<bool> RefundPayment(string transactionId);
    }
}
