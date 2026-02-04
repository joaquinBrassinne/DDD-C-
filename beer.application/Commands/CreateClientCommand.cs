using beer.application.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace beer.application.Commands
{
    public record CreateClientCommand(string name, string lastName): IRequest<Result<int>>
    {
    }
}
