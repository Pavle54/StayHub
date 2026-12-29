using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Companions.Queries
{
    public sealed class GetCompanionByIdQuery : IRequest<GetCompanionByIdQueryDto>
    {
        public int Id { get; set; }

    }
}
