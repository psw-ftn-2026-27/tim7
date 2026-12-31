using Exploration.Application.Postcards;
using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Domain.Postcards;
using Shared.Domain.Exceptions;
using Shared.Domain.Images;

namespace Exploration.Application.PostcardSending;

public sealed class PostcardSendingService
{
    private readonly IPostcardRepository _postcardRepository;
    private readonly ITourRepository _tourRepository;
    private readonly ITourExecutionRepository _tourExecutionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IImageStore _imageStore;
    private readonly PostcardMaker _postcardMaker;

    public PostcardSendingService(
        IPostcardRepository postcardRepository,
        ITourRepository tourRepository,
        ITourExecutionRepository tourExecutionRepository,
        IUnitOfWork unitOfWork,
        IImageStore imageStore,
        PostcardMaker postcardMaker)
    {
        _postcardRepository = postcardRepository;
        _tourRepository = tourRepository;
        _tourExecutionRepository = tourExecutionRepository;
        _unitOfWork = unitOfWork;
        _imageStore = imageStore;
        _postcardMaker = postcardMaker;
    }

    public async Task<Guid> CreatePostcardAsync(Guid tourId, Guid keyPointId, Guid touristId, CreatePostcardDto dto, ImageUploadDto? photo)
    {
        var tour = await _tourRepository.GetByIdAsync(tourId)
            ?? throw new NotFoundException($"Tour {tourId} does not exist.");
        var keyPoint = tour.KeyPoints.FirstOrDefault(keyPoint => keyPoint.Id == keyPointId)
            ?? throw new NotFoundException($"Key point {keyPointId} does not exist.");
        var executions = await _tourExecutionRepository.GetByTouristAndTourAsync(touristId, tour.Id);
        var photoAddress = photo is null ? null : await SavePhotoAsync(photo);

        var postcard = _postcardMaker.Make(touristId, tour, executions, keyPoint, dto.Excerpt, photoAddress, dto.Message);

        _postcardRepository.Add(postcard);
        await _unitOfWork.SaveChangesAsync();
        return postcard.Id;
    }

    // The viewer is null when the recipient is not signed in.
    public async Task RecordOpeningAsync(Guid id, Guid? viewerId)
    {
        var postcard = await _postcardRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Postcard {id} does not exist.");

        postcard.Open(viewerId, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    // ImageFile and ImageSelection check the photo before anything is written to disk.
    // A photo saved for a postcard that the domain then rejects is removed later by the platform's image cleanup job.
    private async Task<string> SavePhotoAsync(ImageUploadDto photo)
    {
        var file = new ImageFile(photo.FileName, photo.Content, photo.Width, photo.Height);
        var addresses = await _imageStore.SaveAsync(new ImageSelection([file]));

        return addresses.Single();
    }
}
