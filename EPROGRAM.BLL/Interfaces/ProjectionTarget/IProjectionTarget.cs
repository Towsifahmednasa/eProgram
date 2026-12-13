using EPROGRAM.DAO.Entities.ProjectionTarget;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.ProjectionTarget
{
    public interface IProjectionTarget
    {
        BaseResponse GetFinancialYearDDL();
        BaseResponse GetProductDDL();
        BaseResponse GetAll();
        BaseResponse GetByIdWithDetails(int projectionTargetMasterId);
        BaseResponse SaveWithDetails(ProjectionTargetDao model, int currentUserId);
        BaseResponse Delete(int projectionTargetMasterId, int currentUserId);
    }
}
