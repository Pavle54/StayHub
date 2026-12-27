using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Companions.Queries
{
    public sealed class ListCompanionsQuery:BasePagedQuery<ListCompanionsQueryDto>
    {
        public string? Search { get; init; }        
    }
}
