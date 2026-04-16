using API.Application.Common;
using API.Domain.Entities;
using API.Domain.Repositories;
using API.Infrastructure.Persistence;

namespace API.Application.CreateProject
{
    public class CreateProjectService
    {
        private readonly IUnitOfWork _unitOfWork;
        public CreateProjectService(IUnitOfWork unitOfWork) 
        { 
            _unitOfWork = unitOfWork;
        }

        public async Task<IdResponse> CreateAsync(CreateProjectCommand command)
        {
            var id = Guid.NewGuid();

            var project = Project.Create(id, command.Name, command.Description, command.StartDate, command.EndDate);

            _unitOfWork.ProjectRepository.Add(project);

            await _unitOfWork.SaveChangesAsync();

            return new IdResponse { Id = id };
        }
    }
}
