using FluentValidation;
using StudentApi.DTO_DataTransferObject;

namespace StudentApi.Validators
{
    public class StudentCreateValidator : AbstractValidator<StudentCreateDto>
    {
        public StudentCreateValidator() 
        { 
            RuleFor(x => x.Name).NotEmpty().MinimumLength(2).MaximumLength(50);

            RuleFor(x => x.Score).InclusiveBetween(0, 10);
        }
    }
}
