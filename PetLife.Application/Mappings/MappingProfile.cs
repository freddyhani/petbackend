using AutoMapper;
using PetLife.Application.DTOs.Auth;
using PetLife.Application.DTOs.Pet;
using PetLife.Application.DTOs.Matchmaking;
using PetLife.Application.DTOs.Vet;
using PetLife.Application.DTOs.Shop;
using PetLife.Application.DTOs.Order;
using PetLife.Domain.Entities;

namespace PetLife.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User / Auth
        CreateMap<User, UserProfileDto>()
            .ForMember(d => d.Role, o => o.MapFrom(s => s.Role.ToString()));

        // Pet
        CreateMap<Pet, PetResponseDto>()
            .ForMember(d => d.OwnerName, o => o.MapFrom(s => $"{s.Owner.FirstName} {s.Owner.LastName}"))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));

        CreateMap<MedicalRecord, MedicalRecordResponseDto>()
            .ForMember(d => d.VetName, o => o.MapFrom(s => $"{s.Veterinarian.User.FirstName} {s.Veterinarian.User.LastName}"));

        // Match
        CreateMap<MatchRequest, MatchRequestResponseDto>()
            .ForMember(d => d.RequesterPetName, o => o.MapFrom(s => s.RequesterPet.Name))
            .ForMember(d => d.RequesterOwnerName, o => o.MapFrom(s => $"{s.Requester.FirstName} {s.Requester.LastName}"))
            .ForMember(d => d.TargetPetName, o => o.MapFrom(s => s.TargetPet.Name))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));

        // Vet
        CreateMap<Veterinarian, VetProfileResponseDto>()
            .ForMember(d => d.FullName, o => o.MapFrom(s => $"{s.User.FirstName} {s.User.LastName}"));

        CreateMap<Consultation, ConsultationResponseDto>()
            .ForMember(d => d.VetName, o => o.MapFrom(s => $"{s.Veterinarian.User.FirstName} {s.Veterinarian.User.LastName}"))
            .ForMember(d => d.OwnerName, o => o.MapFrom(s => $"{s.PetOwner.FirstName} {s.PetOwner.LastName}"))
            .ForMember(d => d.PetName, o => o.MapFrom(s => s.Pet.Name))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));

        // Shop / Products
        CreateMap<Product, ProductResponseDto>()
            .ForMember(d => d.ShopName, o => o.MapFrom(s => s.ShopOwner.ShopName));

        CreateMap<CartItem, CartItemDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.Name))
            .ForMember(d => d.ImageUrl, o => o.MapFrom(s => s.Product.ImageUrl))
            .ForMember(d => d.UnitPrice, o => o.MapFrom(s => s.Product.Price))
            .ForMember(d => d.SubTotal, o => o.MapFrom(s => s.Product.Price * s.Quantity));

        // Orders
        CreateMap<Order, OrderResponseDto>()
            .ForMember(d => d.ShopName, o => o.MapFrom(s => s.ShopOwner.ShopName))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.Name))
            .ForMember(d => d.SubTotal, o => o.MapFrom(s => s.UnitPrice * s.Quantity));
    }
}
