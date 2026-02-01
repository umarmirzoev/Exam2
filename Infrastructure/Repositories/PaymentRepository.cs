using System.Net;
using Microsoft.Extensions.Logging;
using Dapper;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Infrastructure.Repositories;

public class PaymentRepository(ApplicationDBContext applicationDBContext,ILogger<PaymentRepository> logger) : IPaymentRepository
{
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<PaymentRepository> _logger = logger;

    public async Task<Response<string>> AddPaymentAsync(Payment Payment)
    {
        try
        {
            _context.Payments.Add(Payment);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Payment was added successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public Task<Response<string>> AddPaymentAsync(PaymentInsertDto paymentInsertDto)
    {
        throw new NotImplementedException();
    }

    public async Task<Response<string>> DeleteAsync(int PaymentId)
    {
        try
        {
            var delete = await _context.Payments.FindAsync(PaymentId);
            _context.Payments.RemoveRange(delete);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Payment was soft deleted successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public Task<Response<List<PaymentGetDto>>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Response<List<Payment>>> GetAllPaymentsAsync()
    {
        var result = await _context.Payments.ToListAsync();
        return new Response<List<Payment>>(HttpStatusCode.OK,"ok",result);
    }

    public Task<Response<PaymentGetDto>> GetByIdAsync(int paymentid)
    {
        throw new NotImplementedException();
    }

    public async Task<Response<Payment>> GetPaymentByIdAsync(int PaymentId)
    {
        try
        {
            var res = await _context.Payments.FindAsync(PaymentId);
            return new Response<Payment>(HttpStatusCode.OK,"The data that you were searching for:",res);
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<Payment>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public Task<Response<List<PaymentGetDto>>> GetPaymentsAsync(int paymentid)
    {
        throw new NotImplementedException();
    }

    public async Task<Response<string>> UpdateAsync(int PaymentId,Payment Payment)
    {
        try
        {
            await _context.Payments.FindAsync(PaymentId);
            _context.Update(Payment);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Payment was updated successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public Task<Response<string>> UpdateAsync(int id, PaymentUpdateDto paymentUpdateDto)
    {
        throw new NotImplementedException();
    }
}