using Market.Domain.Entities.Companions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Companions.Commands.Create
{
    public sealed class CreateCompanionCommandValidator: AbstractValidator<CreateCompanionCommand>
    {
        public CreateCompanionCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Ime je obavezno.")
                .MaximumLength(CompanionEntity.Constraints.FirstNameMaxLength).WithMessage("Ime može imati najviše 50 znakova.");
            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Prezime je obavezno.")
                .MaximumLength(CompanionEntity.Constraints.LastNameMaxLength).WithMessage("Prezime može imati najviše 50 znakova.");
            RuleFor(x => x.Relationship)
                .NotEmpty().WithMessage("Odnos je obavezan.")
                .MaximumLength(CompanionEntity.Constraints.RelationshipMaxLength).WithMessage("Odnos može imati najviše 50 znakova.");
           
            RuleFor(x => x.DateOfBirth)
                .NotNull().WithMessage("Datum rođenja je obavezan.")
                .LessThan(DateOnly.FromDateTime(DateTime.Today)).WithMessage("Datum rođenja mora biti u prošlosti.");
        }
    }
}
