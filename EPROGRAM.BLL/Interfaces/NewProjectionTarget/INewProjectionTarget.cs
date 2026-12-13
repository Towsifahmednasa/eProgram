using EPROGRAM.DAO.Entities.NewProjectionTarget;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Interfaces.NewProjectionTarget
{
    public interface INewProjectionTarget
    {
        BaseResponse GetFinancialYearDDL();
        BaseResponse GetProductDDL();
        BaseResponse GetAreaOfficeDDL();
        BaseResponse GetAll();
        BaseResponse GetByIdWithDetails(int projectionTargetMasterId);
        BaseResponse SaveWithDetails(NewProjectionTargetDao model, int currentUserId);
        BaseResponse Delete(int projectionTargetMasterId, int currentUserId);
    }
}
