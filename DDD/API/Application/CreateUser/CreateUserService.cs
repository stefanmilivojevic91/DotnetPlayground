using API.Application.Common;
using API.Domain.Entities;
using API.Domain.Repositories;

namespace API.Application.CreateUser
{
    public class CreateUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        public CreateUserService(IUnitOfWork unitOfWork)
        { 
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<IdResponse>> CreateAsync(CreateUserCommand command)
        {
            var id = Guid.NewGuid();

            var user = User.Create(id, command.Email, command.FirstName, command.LastName, command.DateOfBirth, command.Address, command.Position);

            var project = await _unitOfWork.ProjectRepository.FindByIdAsync(command.ProjectId);

            if (project == null)
            {
                return Result<IdResponse>.Failure(ErrorCodes.ProjectNotFound);
            }

            user.AssignToProjectAsMember(command.ProjectId, DateTime.UtcNow.Date);

            _unitOfWork.UserRepository.Add(user);

            await _unitOfWork.SaveChangesAsync();

            return Result<IdResponse>.Success(new IdResponse { Id = id });
        }
    }
}
