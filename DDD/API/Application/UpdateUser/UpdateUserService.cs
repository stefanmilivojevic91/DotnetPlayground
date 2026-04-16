using API.Application.Common;
using API.Domain.Repositories;
using Mapster;

namespace API.Application.UpdateUser
{
    public class UpdateUserService
    {       
        private readonly IUnitOfWork _unitOfWork;
        public UpdateUserService(IUnitOfWork unitOfWork) 
        { 
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<IdResponse>> UpdateAsync(UpdateUserCommand command)
        {
            var user = await _unitOfWork.UserRepository.FindByIdAsync(command.Id);

            if (user == null)
            {
                return Result<IdResponse>.Failure(ErrorCodes.UserNotFound);
            }

            user.UpdateBasicInfo(command.FirstName, command.LastName, command.DateOfBirth, command.Address, command.Position);
            user.AssignToProjectsAsMember(command.ProjectIds, DateTime.UtcNow);

            await _unitOfWork.SaveChangesAsync();

            return Result<IdResponse>.Success(new IdResponse { Id = user.Id });
        }
    }
}
