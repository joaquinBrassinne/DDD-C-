using beer.application.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace beer.application.Commands
{
    public record DeleteBeerCommand(int Id) : IRequest<Result<bool>>;
    
}
