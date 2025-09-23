using System;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Kukushka.Data.Entities;
using Kukushka.Data.Repositories;
using Kukushka.Data.Repositories.Base;
using Kukushka.Services;
using Kukushka.ViewModels.Authorization.Cells;
using Kukushka.ViewModels.Base;
using ReactiveUI;

namespace Kukushka.ViewModels.Authorization;

public class CreateProfileViewModel : BaseRoutableViewModel
{
    private readonly IPhotoPicker _photoPicker = null!;
    private readonly IRepository<ProfileEntity> _profilesRepository = null!;
    private readonly ImagesRepository _imagesRepository = null!;
    private Bitmap? _profilePhoto;
    private MemoryStream? _photoInMemory;
    private string _userName = string.Empty;

    public CreateProfileViewModel() { /* for axaml */ }
    
    public CreateProfileViewModel(IPhotoPicker photoPicker, 
        IRepository<ProfileEntity> profilesRepository, ImagesRepository imagesRepository)
    {
        _photoPicker = photoPicker;
        _profilesRepository = profilesRepository;
        _imagesRepository = imagesRepository;
        SelectProfilePhotoCommand = ReactiveCommand.CreateFromTask(ChooseProfilePhoto); 
        CreateProfileCommand = ReactiveCommand.CreateFromTask(CreateProfile); 
    }
    
    public ReactiveCommand<Unit, Unit>? SelectProfilePhotoCommand { get; }
    
    public ReactiveCommand<Unit, Unit>? CreateProfileCommand { get; }
    
    public Bitmap? ProfilePhoto
    {
        get => _profilePhoto;
        set => this.RaiseAndSetIfChanged(ref _profilePhoto, value);
    }
    
    public string UserName
    {
        get => _userName;
        set => this.RaiseAndSetIfChanged(ref _userName, value);
    }

    public async Task ChooseProfilePhoto()
    {
        var picked = await _photoPicker.PickPhotoAsync();
        if (picked == null)
            return;

        var stream = await picked.OpenReadAsync();
        _photoInMemory = new MemoryStream();
        await stream.CopyToAsync(_photoInMemory);
        _photoInMemory.Position = 0;
        ProfilePhoto = new Bitmap(_photoInMemory);
        _photoInMemory.Position = 0;
    }

    public async Task CreateProfile()
    {
        Guid? photoId = null;
        
        if (_photoInMemory != null)
            photoId = await _imagesRepository.Upload(_photoInMemory, "profile_image");

        var profileEntity = new ProfileEntity()
        {
            UserName = UserName,
            PhotoId = photoId
        };

        await _profilesRepository.Create(profileEntity);
    }
}