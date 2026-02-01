namespace Infrastructure.Repositories;

public interface ISubscriptionRepository
{
     Task<Response<string>> AddSubscriptionAsync(SubscriptionInsertDto subscriptionInsertDto );
    Task<Response<SubscriptionGetDto>> GetSubscriptionByIdAsync(int subscriptionId);
    Task<Response<List<SubscriptionGetDto>>> GetAllSubscriptionAsync();
    Task<Response<string>> DeleteAsync(int subscriptionId);
    Task<Response<string>> UpdateAsync(int subscriptionId,SubscriptionUpdateDto subscriptionUpdateDto);

}
