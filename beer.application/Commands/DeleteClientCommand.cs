using beer.application.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace beer.application.Commands
{
    public record DeleteClientCommand(int Id): IRequest<Result<bool>>;
}
