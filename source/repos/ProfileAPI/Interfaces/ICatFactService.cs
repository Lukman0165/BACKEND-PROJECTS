namespace ProfileAPI.Interfaces
{
    public interface ICatFactService
    {
        Task<string> GetRandomCatFactAsync();
    }
}
