using EPROGRAM.DAO.Entities.CheckList;
using EPROGRAM.Shared.Responses;
using System.Collections.Generic;

namespace EPROGRAM.BLL.Interfaces.Checklist
{
    public interface IChecklistAssignmentService
    {
        BaseResponse GetAll();
        BaseResponse GetEditDataBySetId(int setId);
        BaseResponse GetProgramsBySetId(int setId);
        BaseResponse DeleteBySetProgram(int setId, int programId, int currentUserId);
        BaseResponse SaveForSet(int setId, List<int> programIds, bool isActive, int currentUserId);
        BaseResponse SaveAll(List<ChecklistAssignmentMapDao> mappings, int currentUserId);
    }
}
