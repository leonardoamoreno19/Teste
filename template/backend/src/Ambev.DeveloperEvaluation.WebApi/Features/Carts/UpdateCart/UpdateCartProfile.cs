using AutoMapper;
using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart;

public class UpdateCartProfile : Profile
{
    public UpdateCartProfile()
    {
        CreateMap<CartItemRequest, CreateSaleItemDto>();
        CreateMap<UpdateCartRequest, UpdateSaleCommand>()
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Products));

        CreateMap<SaleItemResult, CartItemResponse>();
        CreateMap<UpdateSaleResult, UpdateCartResponse>()
            .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.Items));
    }
}
