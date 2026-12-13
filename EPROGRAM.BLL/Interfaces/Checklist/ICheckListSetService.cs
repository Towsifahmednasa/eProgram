using EPROGRAM.DAO.Entities.CheckList;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.BLL.Interfaces.Checklist
{
    public interface ICheckListSetService
    {
        BaseResponse GetAll(bool onlyActive, bool onlyLatest);
        BaseResponse GetByIdWithQuestions(int setId);
        BaseResponse GetQuestionsForSet(int setId);
        BaseResponse HasSubmission(int setId);
        BaseResponse SaveWithQuestions(CheckListSetDao model, int currentUserId);
    }
}
