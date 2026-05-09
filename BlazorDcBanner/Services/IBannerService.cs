namespace BlazorDcBanner.Services
{
    public interface IBannerService
    {
        Task<List<string>> GetBanners();
    }
}