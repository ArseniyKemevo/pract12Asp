using ApiPracticWork.Database.Models;
using ApiPracticWork.Services.DTO;
using AutoMapper;

namespace ApiPracticWork.Services.Mapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Category, CategoryDTO>();
        CreateMap<CreateCategoryDTO, Category>();
        CreateMap<UpdateCategoryDTO, Category>();
        CreateMap<PatchCategoryDTO, Category>()
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember is not null));

        CreateMap<Product, ProductDTO>();
        CreateMap<CreateProductDTO, Product>()
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));
        CreateMap<UpdateProductDTO, Product>();
        CreateMap<PatchProductDTO, Product>()
            .ForMember(d => d.Price, o => { o.PreCondition(s => s.Price.HasValue); o.MapFrom(s => s.Price!.Value); })
            .ForMember(d => d.StockQuantity, o => { o.PreCondition(s => s.StockQuantity.HasValue); o.MapFrom(s => s.StockQuantity!.Value); })
            .ForMember(d => d.CategoryId, o => { o.PreCondition(s => s.CategoryId.HasValue); o.MapFrom(s => s.CategoryId!.Value); })
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember is not null));

        CreateMap<User, UserDTO>();
        CreateMap<CreateUserDTO, User>()
            .ForMember(d => d.PasswordHash, o => o.Ignore());
        CreateMap<UpdateUserDTO, User>()
            .ForMember(d => d.PasswordHash, o => o.Ignore());
        CreateMap<PatchUserDTO, User>()
            .ForMember(d => d.PasswordHash, o => o.Ignore())
            .ForMember(d => d.IsActive, o => { o.PreCondition(s => s.IsActive.HasValue); o.MapFrom(s => s.IsActive!.Value); })
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember is not null));

        CreateMap<Role, RoleDTO>();
        CreateMap<CreateRoleDTO, Role>();
        CreateMap<UpdateRoleDTO, Role>();
        CreateMap<PatchRoleDTO, Role>()
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember is not null));

        CreateMap<UserRole, UserRoleDTO>();
        CreateMap<CreateUserRoleDTO, UserRole>();
        CreateMap<UpdateUserRoleDTO, UserRole>();
        CreateMap<PatchUserRoleDTO, UserRole>()
            .ForMember(d => d.UserId, o => { o.PreCondition(s => s.UserId.HasValue); o.MapFrom(s => s.UserId!.Value); })
            .ForMember(d => d.RoleId, o => { o.PreCondition(s => s.RoleId.HasValue); o.MapFrom(s => s.RoleId!.Value); })
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember is not null));

        CreateMap<Cart, CartDTO>();
        CreateMap<CreateCartDTO, Cart>();
        CreateMap<UpdateCartDTO, Cart>();
        CreateMap<PatchCartDTO, Cart>()
            .ForMember(d => d.UserId, o => { o.PreCondition(s => s.UserId.HasValue); o.MapFrom(s => s.UserId!.Value); })
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember is not null));

        CreateMap<CartItem, CartItemDTO>();
        CreateMap<CreateCartItemDTO, CartItem>();
        CreateMap<UpdateCartItemDTO, CartItem>();
        CreateMap<PatchCartItemDTO, CartItem>()
            .ForMember(d => d.CartId, o => { o.PreCondition(s => s.CartId.HasValue); o.MapFrom(s => s.CartId!.Value); })
            .ForMember(d => d.ProductId, o => { o.PreCondition(s => s.ProductId.HasValue); o.MapFrom(s => s.ProductId!.Value); })
            .ForMember(d => d.Quantity, o => { o.PreCondition(s => s.Quantity.HasValue); o.MapFrom(s => s.Quantity!.Value); })
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember is not null));

        CreateMap<Order, OrderDTO>();
        CreateMap<CreateOrderDTO, Order>();
        CreateMap<UpdateOrderDTO, Order>();
        CreateMap<PatchOrderDTO, Order>()
            .ForMember(d => d.UserId, o => { o.PreCondition(s => s.UserId.HasValue); o.MapFrom(s => s.UserId!.Value); })
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember is not null));

        CreateMap<OrderItem, OrderItemDTO>();
        CreateMap<CreateOrderItemDTO, OrderItem>();
        CreateMap<UpdateOrderItemDTO, OrderItem>();
        CreateMap<PatchOrderItemDTO, OrderItem>()
            .ForMember(d => d.OrderId, o => { o.PreCondition(s => s.OrderId.HasValue); o.MapFrom(s => s.OrderId!.Value); })
            .ForMember(d => d.ProductId, o => { o.PreCondition(s => s.ProductId.HasValue); o.MapFrom(s => s.ProductId!.Value); })
            .ForMember(d => d.Quantity, o => { o.PreCondition(s => s.Quantity.HasValue); o.MapFrom(s => s.Quantity!.Value); })
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember is not null));

        CreateMap<ProductReservation, ProductReservationDTO>();
        CreateMap<CreateProductReservationDTO, ProductReservation>()
            .ForMember(dest => dest.ReservedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true));
    }
}