using System.Net;
using Microsoft.Extensions.Logging;
using AutoMapper;
using Application.Interfaces.Services;
using Infrastructure.Repositories;

public class PaymentService(IMapper mapper,IPaymentRepository PaymentRepository) : IPaymentService
{
    private readonly IPaymentRepository _PaymentRepository = PaymentRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<Response<string>> AddPaymentAsync(PaymentInsertDto PaymentInsertDto)
    {
        var Payment = _mapper.Map<Payment>(PaymentInsertDto);
        return await _PaymentRepository.AddPaymentAsync(Payment);
    }

    public async Task<Response<string>> DeleteAsync(int PaymentId)
    {
        return await _PaymentRepository.DeleteAsync(PaymentId);
    }

    public async Task<Response<List<PaymentGetDto>>> GetAllPaymentsAsync()
    {
        var Payments = await _PaymentRepository.GetAllPaymentsAsync();
        return _mapper.Map<Response<List<PaymentGetDto>>>(Payments);
    }

    public async Task<Response<PaymentGetDto>> GetPaymentByIdAsync(int PaymentId)
    {
        var Payment = await _PaymentRepository.GetPaymentByIdAsync(PaymentId);
        return _mapper.Map<Response<PaymentGetDto>>(Payment);
    }

    public async Task<Response<string>> UpdateAsync(int PaymentId,PaymentUpdateDto PaymentUpdateDto)
    {
        var Payment = _mapper.Map<Payment>(PaymentUpdateDto); 
        return await _PaymentRepository.UpdateAsync(PaymentId,Payment);
    }
}