namespace Infrastructure.Repositories;

public interface IPaymentRepository
{
    Task<Response<string>> AddPaymentAsync(PaymentInsertDto paymentInsertDto);
    Task<Response<string>> DeleteAsync(int paymentid);
    Task<Response<List<PaymentGetDto>>> GetAllAsync();
    Task<Response<PaymentGetDto>> GetByIdAsync(int paymentid);
    Task<Response<List<PaymentGetDto>>> GetPaymentsAsync(int paymentid);
    Task<Response<string>> UpdateAsync(int id, PaymentUpdateDto paymentUpdateDto);
}
