using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Companions.Commands.Create
{
    public sealed class CreateCompanionCommand : IRequest<int>
    {
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public string Relationship { get; init; } = string.Empty;
        public DateOnly? DateOfBirth { get; init; }
    }
}
