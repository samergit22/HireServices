using Graduate.Application.Contracts.Review;
using Graduate.Application.Contracts.Techinican;
using Graduate.Data.Models;
using Mapster;

namespace Graduate.Application.Mapping
{
    public class MappingConfigurations : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Add configuration that's global to app
            config.NewConfig<Technician, TechinicanResponse>()
                .Map(x => x.JobId, y => y.JobId)
                .Map(dest => dest.SkillDescription, src => src.SkillDescription)
                .Map(dest => dest.ExperienceYears, src => src.ExperienceYears)
                .Map(dest => dest.Location, src => src.Location)
                .Map(dest => dest.NationalImage, src => $"https://hscoding.runasp.net/{src.NationalImage}")
                .Map(dest => dest.HourlyRateAtHire, src => src.HourlyRateAtHire)
                .Map(dest => dest.JobTitle, src => src.Job.Name) 
                .Map(dest => dest.Status, src => src.Status)
                .Map(dest => dest.UserName, src => src.User.UserName);

            TypeAdapterConfig<TechinicanRequest, Technician>.NewConfig()
               .Map(dest => dest.JobId, src => src.JobId)
               .Map(dest => dest.SkillDescription, src => src.SkillDescription)
               .Map(dest => dest.ExperienceYears, src => src.ExperienceYears)
               .Map(dest => dest.Location, src => src.Location)
               .Map(dest => dest.HourlyRateAtHire, src => src.HourlyRateAtHire)
               .Map(dest=>dest.NationalImage , src => src.NationalImage);

            config.NewConfig<ReviewRequest, Review>()
            .Map(dest => dest.Comments, src => src.Comment)
            ;

            config.NewConfig<Review, ReviewResponse>()
                .Map(dest => dest.Comment, src => src.Comments)
                .Map(dest => dest.TechnicianName, src => src.Technician.User.FirstName) // Assuming User has FullName
                .Map(dest => dest.UserName, src => src.User.FirstName);
        }
    }
}