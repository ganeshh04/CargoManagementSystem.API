using CargoManagementSystem.API.Common.Exceptions;
using CargoManagementSystem.API.Modules.CustomerManagement.DTOs;
using CargoManagementSystem.API.Modules.CustomerManagement.Models;
using CargoManagementSystem.API.Modules.CustomerManagement.Repository;

namespace CargoManagementSystem.API.Modules.CustomerManagement.Services
{
    public class CustomerService
    {
        private readonly ICustomerRepository _repo;
        private readonly ILogger<CustomerService> _logger;

        public CustomerService(
            ICustomerRepository repo,
            ILogger<CustomerService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        // ── CREATE ────────────────────────────────────────────────

        public async Task<Customer> Create(CreateCustomerDtos dto)
        {
            // Validate
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.CustomerName))
                errors.Add("Customer name is required.");

            if (string.IsNullOrWhiteSpace(dto.Email))
                errors.Add("Email is required.");

            if (dto.CreditLimit < 0)
                errors.Add("Credit limit cannot be negative.");

            if (errors.Any())
                throw new ValidationException(errors);

            // Check duplicate email
            var existing = await _repo.GetByEmailAsync(dto.Email);
            if (existing != null)
                throw new ConflictException(
                    $"A customer with email '{dto.Email}' already exists.");

            var customer = new Customer
            {
                CustomerCode = GenerateCustomerCode(),
                CustomerName = dto.CustomerName.Trim(),
                Email = dto.Email.Trim().ToLower(),
                Phone = dto.Phone?.Trim() ?? string.Empty,
                Address = dto.Address?.Trim() ?? string.Empty,
                CreditLimit = dto.CreditLimit,
                BillingAccountNo = dto.BillingAccountNo?.Trim() ?? string.Empty,
                CustomerType = dto.CustomerType ?? "Regular",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(customer);
            await _repo.SaveChangesAsync();

            _logger.LogInformation(
                "Customer {Code} — {Name} created",
                customer.CustomerCode, customer.CustomerName);

            return customer;
        }

        // ── READ ──────────────────────────────────────────────────

        public async Task<Customer> GetById(int id)
        {
            return await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Customer", id);
        }

        public async Task<List<Customer>> GetAll(
            bool? isActive = null,
            string? customerType = null)
        {
            return await _repo.GetAllAsync(isActive, customerType);
        }

        public async Task<List<CustomerShipmentDto>> GetShipmentHistory(int customerId)
        {
            // Ensure customer exists first
            var exists = await _repo.GetByIdAsync(customerId);
            if (exists == null)
                throw new NotFoundException("Customer", customerId);

            return await _repo.GetShipmentHistoryAsync(customerId);
        }

        public async Task<CustomerSummaryDto> GetSummary()
        {
            return await _repo.GetSummaryAsync();
        }

        // ── UPDATE ────────────────────────────────────────────────

        public async Task<Customer> Update(int id, UpdateCustomerDto dto)
        {
            var customer = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Customer", id);

            // Check email uniqueness if changing
            if (!string.IsNullOrWhiteSpace(dto.Email) &&
                dto.Email.ToLower() != customer.Email.ToLower())
            {
                var emailExists = await _repo.GetByEmailAsync(dto.Email);
                if (emailExists != null)
                    throw new ConflictException(
                        $"Email '{dto.Email}' is already used by another customer.");
            }

            // Apply only the fields that were provided
            if (!string.IsNullOrWhiteSpace(dto.CustomerName))
                customer.CustomerName = dto.CustomerName.Trim();

            if (!string.IsNullOrWhiteSpace(dto.Email))
                customer.Email = dto.Email.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(dto.Phone))
                customer.Phone = dto.Phone.Trim();

            if (!string.IsNullOrWhiteSpace(dto.Address))
                customer.Address = dto.Address.Trim();

            if (dto.CreditLimit.HasValue)
            {
                if (dto.CreditLimit.Value < customer.CurrentOutstanding)
                    throw new BusinessException(
                        $"New credit limit ({dto.CreditLimit:C}) cannot be less than " +
                        $"current outstanding ({customer.CurrentOutstanding:C}).");

                customer.CreditLimit = dto.CreditLimit.Value;
            }

            if (!string.IsNullOrWhiteSpace(dto.BillingAccountNo))
                customer.BillingAccountNo = dto.BillingAccountNo.Trim();

            if (!string.IsNullOrWhiteSpace(dto.CustomerType))
                customer.CustomerType = dto.CustomerType;

            await _repo.SaveChangesAsync();

            _logger.LogInformation("Customer {Id} updated", id);
            return customer;
        }

        // ── CREDIT ────────────────────────────────────────────────

        public async Task<string> UpdateCredit(int id, decimal amount)
        {
            var customer = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Customer", id);

            decimal newOutstanding = customer.CurrentOutstanding + amount;

            if (newOutstanding > customer.CreditLimit)
                throw new BusinessException(
                    $"Transaction would exceed credit limit. " +
                    $"Limit: {customer.CreditLimit:C}, " +
                    $"Outstanding: {customer.CurrentOutstanding:C}, " +
                    $"Requested: {amount:C}.");

            if (newOutstanding < 0)
                throw new BusinessException("Outstanding balance cannot be negative.");

            customer.CurrentOutstanding = newOutstanding;
            await _repo.SaveChangesAsync();

            return $"Credit updated. New outstanding: {customer.CurrentOutstanding:C}.";
        }

        // ── DEACTIVATE ────────────────────────────────────────────

        public async Task<string> Deactivate(int id)
        {
            var customer = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Customer", id);

            if (!customer.IsActive)
                throw new ConflictException("Customer is already inactive.");

            if (customer.CurrentOutstanding > 0)
                throw new BusinessException(
                    $"Cannot deactivate customer with outstanding balance of " +
                    $"{customer.CurrentOutstanding:C}. Clear the balance first.");

            customer.IsActive = false;
            await _repo.SaveChangesAsync();

            _logger.LogInformation("Customer {Code} deactivated", customer.CustomerCode);
            return $"Customer {customer.CustomerName} deactivated successfully.";
        }

        public async Task<string> Reactivate(int id)
        {
            var customer = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Customer", id);

            if (customer.IsActive)
                throw new ConflictException("Customer is already active.");

            customer.IsActive = true;
            await _repo.SaveChangesAsync();

            return $"Customer {customer.CustomerName} reactivated.";
        }

        // ── HELPER ────────────────────────────────────────────────

        private static string GenerateCustomerCode()
        {
            // KargIQ Airlines format: MAS-CUS-XXXXX
            return $"MAS-CUS-{Random.Shared.Next(10000, 99999)}";
        }
    }
}
