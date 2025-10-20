using FluentValidation;

namespace Graduate.Application.Contracts.Techinican
{
    public class TechinicanRequestValidator : AbstractValidator<TechinicanRequest>
    {
        public TechinicanRequestValidator()
        {
          
            RuleFor(x => x.JobId)
                    .NotEmpty()
                    .WithMessage("Job ID is required.");

            RuleFor(x => x.SkillDescription)
                    .NotEmpty()
                    .WithMessage("Skill description is required.")
                    .MaximumLength(500)
                    .WithMessage("Skill description cannot exceed 500 characters.");

            RuleFor(x => x.ExperienceYears)
                    .GreaterThanOrEqualTo(0)
                    .WithMessage("Experience years must be non-negative.");

            RuleFor(x => x.HourlyRateAtHire)
                    .GreaterThan(0)
                    .WithMessage("Hourly rate must be greater than zero.");
        }
    }
}