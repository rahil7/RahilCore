using RahilCore.Application.Features.Customers.DTOs;
using RahilCore.Application.Features.Customers.Queries;
using RahilCore.Application.Features.Mobile.Masters.DTOs;
using RahilCore.Domain.Entities.Customers;

namespace RahilCore.Application.Features.Customers
{
    public interface ICustomerRepository
    {
        Task<(IReadOnlyList<CustomerListDto> Items, int TotalItems)> GetPagedAsync(CustomersQuery query, CancellationToken ct = default);

        Task<(IReadOnlyList<CustomerLookupDto> Items, int TotalItems)> GetPagedLookupAsync(long typeId, CustomerLookupQuery query, int pageSize, CancellationToken ct = default);

        Task<CustomerDetailDto?> GetByIdAsync(long id, CancellationToken ct = default);

        Task<bool> ExistsByIdAsync(long id,CancellationToken ct = default);
        Task<bool> ExistsByCodeAsync(string custCode,CancellationToken ct = default);

        Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);

        Task<bool> ExistsByPhoneAsync(string phone, CancellationToken ct = default);

        Task<CustomerEn?> GetEntityByIdAsync(long id, CancellationToken ct = default);

        Task UpdateAsync(CustomerEn customer, CancellationToken ct = default);

        Task AddAsync(CustomerEn customer, CancellationToken ct = default);
        Task AddEmailAsync(CustomerEmailEn email, long id, CancellationToken ct = default);
        Task AddPhoneAsync(CustomerPhoneEn phone, long id, CancellationToken ct = default);
        Task<List<CustomerEmailDto>?> GetEmailsAsync(long id, CancellationToken ct);
        Task<List<CustomerPhoneDto>?> GetPhonesAsync(long id, CancellationToken ct);
        Task<string> GenerateCustomerCodeAsync(CancellationToken ct = default);
        void Add(CustomerEn customer);
        Task<IReadOnlyList<MobileCustomerDto>?> GetMobileCustomerLookup(CancellationToken ct = default);
    }
}
