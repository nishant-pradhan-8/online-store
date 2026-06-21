using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public interface IHomeService
{
    Task<HomeIndexViewModel> GetIndexViewModelAsync();
}
