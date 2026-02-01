using Application.Common.Interfaces;
using MediatR;

namespace Application.TEMPLATEExampleItem.Commands.CreateExampleItem;

public class CreateExampleItemCommand : IRequest<int>
{
    public required string Name {get; set;}

    public class CreateExampleItemCommandHandler (IApplicationDbContext dbContext) : IRequestHandler<CreateExampleItemCommand, int>
    {
        private readonly IApplicationDbContext _dbContext = dbContext;
        public async Task<int> Handle(CreateExampleItemCommand request, CancellationToken cancellationToken)
        {
            return 0;
        }
    }
}