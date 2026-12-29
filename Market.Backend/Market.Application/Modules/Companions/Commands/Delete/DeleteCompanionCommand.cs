using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Companions.Commands.Delete
{
    public sealed class DeleteCompanionCommand:IRequest<Unit>
    {
        
        public int Id { get; init; }
    }
}
