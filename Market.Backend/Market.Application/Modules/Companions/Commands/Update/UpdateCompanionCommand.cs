using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Companions.Commands.Update
{
    public sealed class UpdateCompanionCommand: IRequest<Unit>
    {
        [JsonIgnore]
        public int Id { get; set; }
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public string Relationship { get; init; } = string.Empty;
        public DateOnly? DateOfBirth { get; init; }
    
    }
}
