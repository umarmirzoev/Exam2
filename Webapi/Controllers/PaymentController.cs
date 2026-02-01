using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/users")]
public class PaymentController(IPaymentService service) : ControllerBase
{
    [HttpGet]
    public async Task<Response<List<PaymentGetDto>>> GetAllAsync()
    {

        return await service.GetAllAsync();
    }

    [HttpGet("{id}")]
    public async Task<Response<PaymentGetDto>> GetByIdAsync(int id)
    {

        return await service.GetByIdAsync(id);
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(PaymentInsertDto paymentInsertDto)
    {

        return await service.AddPaymentAsync(paymentInsertDto);
    }

    [HttpPut("{id}")]
    public async Task<Response<string>> UpdateAsync(int id, PaymentUpdateDto paymentUpdateDto)
    {

        return await service.UpdateAsync(id, paymentUpdateDto);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteAsync(int id)
    {

        return await service.DeleteAsync(id);
    }
}
