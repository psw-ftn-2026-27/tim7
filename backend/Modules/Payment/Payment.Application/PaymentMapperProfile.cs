using AutoMapper;
using Payment.Application.TourPurchasing;
using Payment.Application.WalletAdministration;
using Payment.Application.WalletBrowsing;
using Payment.Domain.Carts;
using Payment.Domain.Wallets;

namespace Payment.Application;

public sealed class PaymentMapperProfile : Profile
{
    public PaymentMapperProfile()
    {
        CreateMap<Wallet, WalletDto>()
            .ForMember(dto => dto.Balance, options => options.MapFrom(wallet => wallet.Balance()))
            .ForMember(dto => dto.AvailableBalance, options => options.MapFrom(wallet => wallet.AvailableBalance()));
        CreateMap<Reservation, ReservationDto>()
            .ForCtorParam(nameof(ReservationDto.TourId), options => options.MapFrom(reservation => reservation.EntityId))
            .ForCtorParam(nameof(ReservationDto.TourName), options => options.MapFrom(reservation => (string?)null));
        CreateMap<Transaction, TransactionDto>()
            .ForCtorParam(nameof(TransactionDto.AdministratorName), options => options.MapFrom(transaction => (string?)null));
        CreateMap<OrderItem, CartItemDto>();
    }
}
