using EPROGRAM.DAO.Entities.CheckList;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.BLL.Interfaces.Checklist
{
    public interface ICheckListQuestionBankService
    {
        BaseResponse GetAll(bool onlyActive);
        BaseResponse GetWithOptionsById(int questionId);
        BaseResponse SaveWithOptions(CheckListQuestionBankDao model, int currentUserId);
        BaseResponse SoftDelete(int questionId, int currentUserId);
    }
}
