using AutoBudget.Core.DTOs;
using AutoBudget.Core.Entities;
using AutoMapper;

namespace AutoBudget.Infrastructure.Mappings;

/// <summary>
/// AutoMapper profile for Transaction entity mappings
/// </summary>
public class TransactionMappingProfile : Profile
{
    public TransactionMappingProfile()
    {
        // Transaction -> TransactionDto
        CreateMap<Transaction, TransactionDto>()
            .ReverseMap();

        // Transaction -> TransactionListDto (simplified view)
        CreateMap<Transaction, TransactionListDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount))
            .ForMember(dest => dest.TransactionDate, opt => opt.MapFrom(src => src.TransactionDate))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
            .ForMember(dest => dest.Merchant, opt => opt.MapFrom(src => src.Merchant))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));

        // CreateTransactionDto -> Transaction (for creation, Id will be generated in service)
        CreateMap<CreateTransactionDto, Transaction>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.UserId, opt => opt.Ignore())
            .ForMember(dest => dest.TransactionId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.User, opt => opt.Ignore())
            .ForMember(dest => dest.BankAccount, opt => opt.Ignore());
    }
}
