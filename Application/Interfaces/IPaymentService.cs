namespace Application.Interfaces.Services;
public interface IPaymentService
{
    Task<Response<string>> AddPaymentAsync(PaymentInsertDto paymentInsertDto);
    Task<Response<List<PaymentGetDto>>> GetPaymentsAsync(int paymentid);
    Task<Response<PaymentGetDto>> GetByIdAsync(int paymentid);
    Task<Response<List<PaymentGetDto>>> GetAllAsync();
    Task<Response<string>> UpdateAsync(int id, PaymentUpdateDto paymentUpdateDto);
     Task<Response<string>> DeleteAsync(int paymentid);

}
