using AutoMapper;
using TestingPlatform.API.Requests.Attempt;
using TestingPlatform.Application.Dtos;

namespace TestingPlatform.API.Mappings
{
    public class AttemptProfile: Profile
    {
        public AttemptProfile()
        {
            CreateMap<CreateAttemptRequest, AttemptDto>();
            CreateMap<UpdateAttemptRequest, AttemptDto>();
        }
    }
}
