using System.Runtime;
using AutoMapper;
namespace webApi.MapperProfiles;


public class InfrastructureProfile : Profile
{
    public InfrastructureProfile()
    {
        CreateMap<UserInsertDto, User>();
        CreateMap<UserUpdateDto, User>();
        CreateMap<User, UserGetDto>();
       
        CreateMap<PlanInsertDto, Plan>();
        CreateMap<PlanUpdateDto, Plan>();
        CreateMap<Plan, PlanGetDto>();
        
        CreateMap<PaymentInsertDto, Payment>();
        CreateMap<PaymentUpdateDto, Payment>();
        CreateMap<Payment, PaymentGetDto>();
        
        CreateMap<CourseInsertDto, Course>();
        CreateMap<CourseUpdateDto, Course>();
        CreateMap<Course, CourseGetDto>();
        
        CreateMap<CourseAccessInsertDto, CourseAccess>();
        CreateMap<CourseAccessUpdateDto, CourseAccess>();
        CreateMap<CourseAccess, CourseAccessGetDto>();
       
        CreateMap<SubscriptionInsertDto, Subscription>();
        CreateMap<SubscriptionUpdateDto, Subscription>();
        CreateMap<Subscription, SubscriptionGetDto>();
    }
}