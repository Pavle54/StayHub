using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Companions.Queries
{
    public sealed class ListCompanionsQueryDto
    {
        public required int Id { get; set; }
        public required string FirstName { get; set; }       
        public required string LastName { get; set; }    
        public required DateOnly DateOfBirth { get; set; }
        public required string Relationship { get; set; }
    }
}
