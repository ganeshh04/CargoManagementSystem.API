using CargoManagementSystem.API.Data;
using CargoManagementSystem.API.Modules.CustomerManagement.DTOs;
using CargoManagementSystem.API.Modules.CustomerManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Modules.CustomerManagement.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers
                .Include(x => x.Bookings)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Customer?> GetByEmailAsync(string email)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(x => x.Email.ToLower() == email.ToLower());
        }

        public async Task<Customer?> GetByCodeAsync(string code)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(x => x.CustomerCode == code);
        }

        public async Task<List<Customer>> GetAllAsync(
            bool? isActive = null,
            string? customerType = null)
        {
            var query = _context.Customers
                .Include(x => x.Bookings)
                .AsQueryable();

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            if (!string.IsNullOrEmpty(customerType))
                query = query.Where(x => x.CustomerType == customerType);

            return await query
                .OrderBy(x => x.CustomerName)
                .ToListAsync();
        }

        public async Task<List<CustomerShipmentDto>> GetShipmentHistoryAsync(int customerId)
        {
            return await _context.Bookings
                .Include(x => x.Flight)
                .Include(x => x.Pricing)
                .Where(x => x.CustomerId == customerId)
                .OrderByDescending(x => x.BookingDate)
                .Select(x => new CustomerShipmentDto
                {
                    AWBNumber    = x.AWBNumber,
                    Origin       = x.Origin,
                    Destination  = x.Destination,
                    Weight       = x.Weight,
                    Pieces       = x.Pieces,
                    Status       = x.BookingStatus.ToString(),
                    BookingDate  = x.BookingDate,
                    FlightNumber = x.Flight != null ? x.Flight.FlightNumber : null,
                    TotalAmount  = x.Pricing != null ? x.Pricing.TotalAmount : null
                })
                .ToListAsync();
        }

        public async Task<CustomerSummaryDto> GetSummaryAsync()
        {
            var customers = await _context.Customers.ToListAsync();

            return new CustomerSummaryDto
            {
                TotalCustomers     = customers.Count,
                ActiveCustomers    = customers.Count(x => x.IsActive),
                CorporateCustomers = customers.Count(x => x.CustomerType == "Corporate"),
                AgentCustomers     = customers.Count(x => x.CustomerType == "Agent"),
                TotalCreditLimit   = customers.Sum(x => x.CreditLimit),
                TotalOutstanding   = customers.Sum(x => x.CurrentOutstanding)
            };
        }

        public async Task AddAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
