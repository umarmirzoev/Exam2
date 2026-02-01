namespace Application.Interfaces.Services;

public interface ISubscriptionSercvice
{
     Task<Response<string>> AddSubscriptionAsync(SubscriptionInsertDto subscriptionInsertDto );
    Task<Response<SubscriptionGetDto>> GetSubscriptionByIdAsync(int subscriptionId);
    Task<Response<List<SubscriptionGetDto>>> GetAllUserAsync();
    Task<Response<string>> DeleteAsync(int subscriptionId);
    Task<Response<string>> UpdateAsync(int subscriptionId,SubscriptionUpdateDto subscriptionUpdateDto);
    Task<Response<List<SubscriptionGetDto>>> GetAllSubscriptionAsync();
}
