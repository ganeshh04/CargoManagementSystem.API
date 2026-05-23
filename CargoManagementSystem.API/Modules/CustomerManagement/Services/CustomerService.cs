using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.CustomerManagement.DTOs;
using CargoManagementSystem.API.Modules.CustomerManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API
.Modules.CustomerManagement.Services
{
    public class CustomerService
    {
        private readonly AppDbContext
            _context;

        public CustomerService(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<Customer>
        Create(
            CreateCustomerDto request)
        {
            var customer =
            new Customer
            {
                CustomerCode =
                GenerateCustomerCode(),

                CustomerName =
                request.CustomerName,

                Email =
                request.Email,

                Phone =
                request.Phone,

                Address =
                request.Address,

                CreditLimit =
                request.CreditLimit,

                BillingAccountNo =
                request.BillingAccountNo
            };

            _context.Customers
            .Add(customer);

            await _context
            .SaveChangesAsync();

            return customer;
        }

        public async Task<object>
        GetShipmentHistory(
        int customerId)
        {
            var history =
            await _context.Bookings

            .Where(
            x => x.CustomerId
            == customerId)

            .Select(
            x => new
            {
                x.AWBNumber,
                x.Origin,
                x.Destination,
                x.Weight,
                Status =
                x.BookingStatus
                .ToString()
            })

            .ToListAsync();

            return history;
        }

        private string
        GenerateCustomerCode()
        {
            return
            "CUS-" +
            Random.Shared
            .Next(
            1000, 9999);
        }
    }
}