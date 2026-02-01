using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Repositories;

public class SubscriptionRepository( ApplicationDBContext applicationDBContext,ILogger<SubscriptionRepository> logger) : ISubscriptionRepository
{
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<SubscriptionRepository> _logger = logger;

    public async Task<Response<string>> AddAsync(Subscription subscription)
    {
        try
        {
            _context.Subscriptions.Add(subscription);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Subscription was created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> CancelAsync(int subscriptionId)
    {
        try
        {
            var subscription = await _context.Subscriptions.FindAsync(subscriptionId);
            if (subscription == null)
                return new Response<string>(HttpStatusCode.NotFound, "Subscription not found");

            subscription.Status = SubscriptionStatus.Canceled;
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Subscription was canceled");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<List<Subscription>>> GetByUserIdAsync(int userId)
    {
        try
        {
            var result = await _context.Subscriptions
                .Where(s => s.UserId == userId)
                .ToListAsync();

            return new Response<List<Subscription>>(HttpStatusCode.OK, "ok", result);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<List<Subscription>>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<List<Subscription>>> GetAllAsync()
    {
        var result = await _context.Subscriptions.ToListAsync();
        return new Response<List<Subscription>>(HttpStatusCode.OK, "ok", result);
    }

    public async Task<Response<Subscription>> GetByIdAsync(int subscriptionId)
    {
        try
        {
            var subscription = await _context.Subscriptions.FindAsync(subscriptionId);
            return new Response<Subscription>(
                HttpStatusCode.OK,
                "The data that you were searching for:",
                subscription
            );
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<Subscription>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public Task<Response<string>> AddSubscriptionAsync(SubscriptionInsertDto subscriptionInsertDto)
    {
        throw new NotImplementedException();
    }

    public Task<Response<SubscriptionGetDto>> GetSubscriptionByIdAsync(int subscriptionId)
    {
        throw new NotImplementedException();
    }

    public Task<Response<List<SubscriptionGetDto>>> GetAllSubscriptionAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Response<string>> DeleteAsync(int subscriptionId)
    {
        throw new NotImplementedException();
    }

    public Task<Response<string>> UpdateAsync(int subscriptionId, SubscriptionUpdateDto subscriptionUpdateDto)
    {
        throw new NotImplementedException();
    }
}
