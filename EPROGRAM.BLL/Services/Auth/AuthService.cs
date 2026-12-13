using System;
using System.Collections.Generic;
using System.Linq;
using EPROGRAM.BLL.Interfaces.Auth;
using EPROGRAM.BLL.Validators.Auth;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Auth;
using EPROGRAM.DAO.Entities.Auth;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.Auth
{
    /// <summary>
    /// Authentication (Login) Service
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly AuthUserRepository _repo;

        public AuthService(AuthUserRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse Login(string loginName, string passwordPlain)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(loginName) || string.IsNullOrWhiteSpace(passwordPlain))
                {
                    return Response.Fail("Login Name and Password are required.");
                }

                if (loginName.Any(char.IsWhiteSpace) || passwordPlain.Any(char.IsWhiteSpace))
                    return Response.Fail("Spaces are not allowed in Login Name or Password.");

                var user = _repo.GetByLogin(loginName, passwordPlain);

                if (user == null)
                    return Response.Fail("Invalid Login Name or Password.");

                if (!user.IsActive)
                    return Response.Fail("User is inactive. Please contact system admin.");

                // optional: restrict web login:
                // if (!user.IsWebUser) return Response.Fail("You are not allowed to login to web portal.");

                _repo.UpdateLastLogin(user.UserId);

                return Response.Ok<AuthUserDao>(user, "Login successful.");
            }
            catch (Exception ex)
            {
                return Response.Fail(
                    "Login failed due to an unexpected error.",
                    new List<string> { ex.Message }
                );
            }
        }
        public BaseResponse ChangePassword(int userId, string currentPassword, string newPassword, string confirmPassword)
        {
            try
            {
                if (userId <= 0)
                {
                    return Response.Fail("Session expired or invalid user. Please login again.");
                }

                if (string.IsNullOrWhiteSpace(currentPassword) || string.IsNullOrWhiteSpace(newPassword))
                {
                    return Response.Fail("Current password and new password are required.");
                }

                if (currentPassword.Any(char.IsWhiteSpace) || newPassword.Any(char.IsWhiteSpace))
                {
                    return Response.Fail("Spaces are not allowed in password.");
                }

                if (newPassword.Length < 4)
                {
                    return Response.Fail("New password must be at least 4 characters long.");
                }

                if (!string.Equals(newPassword, confirmPassword, StringComparison.Ordinal))
                {
                    return Response.Fail("New password and confirmation password do not match.");
                }

                if (string.Equals(currentPassword, newPassword, StringComparison.Ordinal))
                {
                    return Response.Fail("New password cannot be the same as current password.");
                }

                bool isCurrentValid = _repo.VerifyCurrentPassword(userId, currentPassword);
                if (!isCurrentValid)
                {
                    return Response.Fail("Current password does not match.");
                }

                bool ok = _repo.ChangePassword(userId, newPassword);
                if (!ok)
                {
                    return Response.Fail("Failed to change password. Please try again.");
                }

                return Response.Ok(true, "Password changed successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to change password.", new List<string> { ex.Message });
            }
        }
    }


    /// <summary>
    /// User CRUD & management service
    /// </summary>
    public class AuthUserService : IAuthUserService
    {
        private readonly AuthUserRepository _userRepo;
        private readonly AuthUserValidator _validator;

        public AuthUserService(AuthUserRepository userRepo)
        {
            _userRepo = userRepo;
            _validator = new AuthUserValidator(_userRepo);
        }

        public BaseResponse GetAll(
            int? areaOfficeId = null,
            int? regionalOfficeId = null,
            int? divisionalOfficeId = null,
            bool? activeStatus = null,
            int? programId = null)
        {
            try
            {
                var list = _userRepo.GetAll(areaOfficeId, regionalOfficeId, divisionalOfficeId, activeStatus, programId);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load users.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetProgramDDL()
        {
            try
            {
                var list = _userRepo.GetProgramDDL();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load programs.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetUserRoleDDL()
        {
            try
            {
                var list = _userRepo.GetUserRoleDDL();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load user roles.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetById(int userId)
        {
            try
            {
                var user = _userRepo.GetById(userId);
                if (user == null)
                    return Response.Fail("User not found.");

                var programIds = _userRepo.GetActiveProgramIds(userId);
                user.ProgramIds = programIds;
                user.ProgramId = programIds.Count > 0 ? programIds[0] : null;

                return Response.Ok(user);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load user.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse Save(AuthUserDao model, int currentUserId)
        {
            DataAccessManager? db = null;
            try
            {
                var validation = _validator.Validate(model);
                if (!validation.IsValid)
                {
                    var errors = new List<string>();
                    foreach (var err in validation.Errors)
                        errors.Add(err.ErrorMessage);

                    return Response.Fail("Validation failed.", errors);
                }

                string? passwordHash = model.PasswordHash;
                //if (!string.IsNullOrWhiteSpace(model.PasswordHash))
                //{
                //    passwordHash = HashPassword(model.PasswordHash);
                //}

                bool isNew = model.UserId == 0;
                if (isNew && string.IsNullOrWhiteSpace(passwordHash))
                    return Response.Fail("Password is required for new user.");

                db = new DataAccessManager();
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    int newId = _userRepo.Insert(model, passwordHash, db);
                    model.UserId = newId;

                    if (model.UserId <= 0)
                    {
                        db.SqlConnectionClose(true);
                        return Response.Fail("Create failed.");
                    }
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _userRepo.Update(model, passwordHash, db);
                    if (!ok)
                    {
                        db.SqlConnectionClose(true);
                        return Response.Fail("Update failed.");
                    }
                }

                var programIds = (model.ProgramIds ?? new List<int>())
                    .Where(x => x > 0)
                    .Distinct()
                    .ToList();

                _userRepo.SaveProgramDetails(model.UserId, programIds, db);
                model.ProgramIds = programIds;
                model.ProgramId = programIds.Count > 0 ? programIds[0] : null;

                string msg = isNew
                    ? "User created successfully."
                    : "User updated successfully.";

                db.SqlConnectionClose();
                return Response.Ok(model, msg);
            }
            catch (Exception ex)
            {
                try
                {
                    db?.SqlConnectionClose(true);
                }
                catch
                {
                    // ignore rollback errors; surface original exception
                }

                return Response.Fail("Failed to save user.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse SoftDelete(int userId, int currentUserId)
        {
            try
            {
                bool ok = _userRepo.SoftDelete(userId, currentUserId);
                if (!ok)
                    return Response.Fail("Delete failed.");

                return Response.Ok(true, "User inactivated successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete user.",
                    new List<string> { ex.Message });
            }
        }

        private string HashPassword(string password)
        {
            // TODO: replace with real hashing
            return Convert.ToBase64String(
                System.Text.Encoding.UTF8.GetBytes(password));
        }
    }
}
