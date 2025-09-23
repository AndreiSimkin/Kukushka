using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using DynamicData;
using Kukushka.Data.Entities;
using Kukushka.Data.Repositories;
using Kukushka.Data.Repositories.Base;
using Kukushka.ViewModels.Authorization.Cells;
using Kukushka.ViewModels.Base;
using ReactiveUI;

namespace Kukushka.ViewModels.Authorization;

public class SelectProfileViewModel : BaseRoutableViewModel
{
    private readonly IRepository<ProfileEntity> _profileRepository;
    private readonly ImagesRepository _imagesRepository;
    
    // public SelectProfileViewModel() { /* for axaml */ }
    public ReactiveCommand<SelectableUserCellModel, Unit>? CreateProfileCommand { get; }

    public ObservableCollection<SelectableUserCellModel> Users { get; set; } = new();
    
    public SelectProfileViewModel(IRepository<ProfileEntity>  profileRepository, ImagesRepository imagesRepository)
    {
        _profileRepository = profileRepository;
        _imagesRepository = imagesRepository;
        
        CreateProfileCommand = ReactiveCommand.Create<SelectableUserCellModel>(ChooseProfile);
        LoadContent().ConfigureAwait(true);
    }

    private async Task LoadContent()
    {
        var users = (await _profileRepository.GetAll()).ToArray();
        foreach (var user in users)
        {
            Users.Add(new SelectableUserCellModel
            {
                ProfilePhoto = user.PhotoId.HasValue
                    ? new Bitmap((await _imagesRepository.OpenRead(user.PhotoId.Value))!)
                    : null,
                UserName = user.UserName
            });
        }

        Users.Add(new SelectableUserCellModel() { IsNew = true });
    }

    private void ChooseProfile(SelectableUserCellModel user)
    {
        if (user.IsNew)
            NavigateTo<CreateProfileViewModel>();
    }
}