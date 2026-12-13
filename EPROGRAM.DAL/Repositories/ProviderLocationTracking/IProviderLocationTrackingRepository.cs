using EPROGRAM.DAO.Entities.ProviderLocationTracking;
using EPROGRAM.DAO.Entities.ProgramManagement;
using System.Collections.Generic;

namespace EPROGRAM.DAL.Repositories.ProviderLocationTracking
{
    public interface IProviderLocationTrackingRepository
    {
        List<ProviderLocationTrackingDao> GetTracking(string programIds);
        List<ProgramDDLDao> GetProgramDDL();
    }
}
