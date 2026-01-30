using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace beer.application.Commands;

public record CreateBeerCommand(string Name, double AlcoholContent) : IRequest<Unit>;
