using AutoMapper;
using Microsoft.AspNetCore.Http;
using PetLife.Application.DTOs.Pet;
using PetLife.Application.Interfaces.Repositories;
using PetLife.Application.Interfaces.Services;
using PetLife.Domain.Entities;
using PetLife.Domain.Enums;

namespace PetLife.Infrastructure.Services;

public class PetService : IPetService
{
    private readonly IPetRepository _pets;
    private readonly IImageService _images;
    private readonly IMapper _mapper;

    public PetService(IPetRepository pets, IImageService images, IMapper mapper)
    {
        _pets = pets;
        _images = images;
        _mapper = mapper;
    }

    public async Task<PetResponseDto> CreatePetAsync(Guid ownerId, CreatePetDto dto)
    {
        var pet = new Pet
        {
            OwnerId = ownerId,
            Name = dto.Name,
            Species = dto.Species,
            Breed = dto.Breed,
            AgeMonths = dto.AgeMonths,
            Gender = dto.Gender,
            Description = dto.Description,
            IsVaccinated = dto.IsVaccinated,
            IsNeutered = dto.IsNeutered
        };
        await _pets.AddAsync(pet);
        await _pets.SaveChangesAsync();

        // Reload with owner
        var created = await _pets.FirstOrDefaultAsync(p => p.Id == pet.Id);
        return _mapper.Map<PetResponseDto>(created!);
    }

    public async Task<PetResponseDto> UpdatePetAsync(Guid petId, Guid ownerId, UpdatePetDto dto)
    {
        var pet = await _pets.GetByIdAsync(petId)
            ?? throw new KeyNotFoundException("Pet not found.");
        if (pet.OwnerId != ownerId) throw new UnauthorizedAccessException();

        if (dto.Name != null) pet.Name = dto.Name;
        if (dto.Description != null) pet.Description = dto.Description;
        if (dto.AgeMonths.HasValue) pet.AgeMonths = dto.AgeMonths.Value;
        if (dto.IsVaccinated.HasValue) pet.IsVaccinated = dto.IsVaccinated.Value;
        if (dto.IsNeutered.HasValue) pet.IsNeutered = dto.IsNeutered.Value;
        if (dto.AdoptionNote != null) pet.AdoptionNote = dto.AdoptionNote;
        if (dto.Status != null && Enum.TryParse<PetStatus>(dto.Status, true, out var status))
            pet.Status = status;
        pet.UpdatedAt = DateTime.UtcNow;

        _pets.Update(pet);
        await _pets.SaveChangesAsync();
        return _mapper.Map<PetResponseDto>(pet);
    }

    public async Task DeletePetAsync(Guid petId, Guid ownerId)
    {
        var pet = await _pets.GetByIdAsync(petId) ?? throw new KeyNotFoundException("Pet not found.");
        if (pet.OwnerId != ownerId) throw new UnauthorizedAccessException();
        pet.IsDeleted = true;
        pet.UpdatedAt = DateTime.UtcNow;
        _pets.Update(pet);
        await _pets.SaveChangesAsync();
    }

    public async Task<PetResponseDto> GetPetByIdAsync(Guid petId)
    {
        var pet = await _pets.FirstOrDefaultAsync(p => p.Id == petId)
            ?? throw new KeyNotFoundException("Pet not found.");
        return _mapper.Map<PetResponseDto>(pet);
    }

    public async Task<IEnumerable<PetResponseDto>> GetMyPetsAsync(Guid ownerId)
    {
        var pets = await _pets.GetPetsByOwnerAsync(ownerId);
        return _mapper.Map<IEnumerable<PetResponseDto>>(pets);
    }

    public async Task<string> UploadPetImageAsync(Guid petId, Guid ownerId, Stream imageStream, string fileName)
    {
        var pet = await _pets.GetByIdAsync(petId) ?? throw new KeyNotFoundException("Pet not found.");
        if (pet.OwnerId != ownerId) throw new UnauthorizedAccessException();

        var ext = Path.GetExtension(fileName);
        var url = await _images.UploadImageAsync(imageStream, "pets", $"{petId}{ext}");

        pet.ImageUrl = url;
        pet.UpdatedAt = DateTime.UtcNow;
        _pets.Update(pet);
        await _pets.SaveChangesAsync();
        return url;
    }

    public async Task<IEnumerable<PetResponseDto>> GetAdoptionListingsAsync(ListPetsForAdoptionDto filter)
    {
        var pets = await _pets.FilterPetsAsync(filter.Species, filter.Breed, filter.Latitude, filter.Longitude, filter.RadiusKm);
        return _mapper.Map<IEnumerable<PetResponseDto>>(pets);
    }

    public async Task<IEnumerable<MedicalRecordResponseDto>> GetMedicalHistoryAsync(Guid petId, Guid requesterId)
    {
        var records = await _pets.GetMedicalHistoryAsync(petId);
        return _mapper.Map<IEnumerable<MedicalRecordResponseDto>>(records);
    }
}
