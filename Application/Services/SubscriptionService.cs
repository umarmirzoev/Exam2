using AutoMapper;
using Infrastructure.Repositories;
using Application.Interfaces.Services;

public class SubscriptionService(IMapper mapper,ISubscriptionRepository subscriptionRepository) : ISubscriptionService
{
    private readonly ISubscriptionRepository _subscriptionRepository = subscriptionRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<Response<string>> PurchaseAsync(SubscriptionPurchaseDto dto)
    {
        var subscription = _mapper.Map<Subscription>(dto);
        subscription.StartDate = DateTime.UtcNow;

        return await _subscriptionRepository.AddAsync(subscription);
    }

    public async Task<Response<string>> CancelAsync(int subscriptionId)
    {
        return await _subscriptionRepository.CancelAsync(subscriptionId);
    }

    public async Task<Response<List<SubscriptionGetDto>>> GetByUserIdAsync(int userId)
    {
        var subscriptions = await _subscriptionRepository.GetByUserIdAsync(userId);
        return _mapper.Map<Response<List<SubscriptionGetDto>>>(subscriptions);
    }

    public async Task<Response<SubscriptionGetDto>> GetByIdAsync(int subscriptionId)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId);
        return _mapper.Map<Response<SubscriptionGetDto>>(subscription);
    }

    public async Task<Response<List<SubscriptionGetDto>>> GetAllAsync()
    {
        var subscriptions = await _subscriptionRepository.GetAllAsync();
        return _mapper.Map<Response<List<SubscriptionGetDto>>>(subscriptions);
    }
}

public interface ISubscriptionService
{
}