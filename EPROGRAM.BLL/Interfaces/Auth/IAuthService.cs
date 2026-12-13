using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.Auth
{
    /// <summary>
    /// Authentication (login) related operations.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Performs user login using LoginName and plain-text password.
        /// Returns BaseResponse:
        ///   - Success = true  -> Data = AuthUserDao (via SuccessResponse&lt;AuthUserDao&gt;)
        ///   - Success = false -> Message/Errors filled.
        /// </summary>
        /// <param name="loginName">User's login name / username.</param>
        /// <param name="passwordPlain">Plain text password (SP will validate / hash compare).</param>
        BaseResponse Login(string loginName, string passwordPlain);

        /// <summary>
        /// Change password for logged in user.
        /// </summary>
        BaseResponse ChangePassword(int userId, string currentPassword, string newPassword, string confirmPassword);
    }

    /// <summary>
    /// User CRUD & management operations.
    /// </summary>
    public interface IAuthUserService
    {
        /// <summary>
        /// Get users with optional office and active-status filters.
        /// </summary>
        BaseResponse GetAll(
            int? areaOfficeId = null,
            int? regionalOfficeId = null,
            int? divisionalOfficeId = null,
            bool? activeStatus = null,
            int? programId = null);

        /// <summary>
        /// Program dropdown list for User Entry.
        /// </summary>
        BaseResponse GetProgramDDL();

        /// <summary>
        /// User Role dropdown list for User Entry.
        /// </summary>
        BaseResponse GetUserRoleDDL();
       

        /// <summary>
        /// Get single user by Id.
        /// </summary>
        BaseResponse GetById(int userId);

        /// <summary>
        /// Create or update a user.
        /// If model.UserId == 0 → create, otherwise update.
        /// </summary>
        /// <param name="model">User DTO.</param>
        /// <param name="currentUserId">Logged-in user who is performing the operation.</param>
        BaseResponse Save(AuthUserDao model, int currentUserId);

        /// <summary>
        /// Soft delete / inactivate user.
        /// </summary>
        /// <param name="userId">Target user Id.</param>
        /// <param name="currentUserId">Operator user Id.</param>
        BaseResponse SoftDelete(int userId, int currentUserId);
    }
}
