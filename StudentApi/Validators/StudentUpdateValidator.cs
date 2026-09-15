using FluentValidation;
using StudentApi.DTO_DataTransferObject;

namespace StudentApi.Validators
{
    public class StudentUpdateValidator : AbstractValidator<StudentUpdateDto>
    {
        public StudentUpdateValidator() 
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ten kh dc de trong")
                .MinimumLength(2).WithMessage("Ten toi thieu co 2 ky tu")
                .MaximumLength(50).WithMessage("Ten toi da co 50 ky tu");

            RuleFor(x => x.Score)
                .InclusiveBetween(0, 10).WithMessage("Diem phai tu 1 -> 10");
        }
    }
}
