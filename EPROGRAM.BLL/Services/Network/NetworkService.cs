using System;
using System.Collections.Generic;
using System.Linq;
using EPROGRAM.BLL.Interfaces.Network;
using EPROGRAM.BLL.Validators.Network;
using EPROGRAM.DAL.DataAccess;
using EPROGRAM.DAL.Repositories.Network;
using EPROGRAM.DAO.Entities.Network;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.Network
{
    public class NetworkService : INetworkService
    {
        private readonly NetworkRepository _networkRepo;
        private readonly NetworkValidator _validator;

        public NetworkService(NetworkRepository networkRepo)
        {
            _networkRepo = networkRepo;
            _validator = new NetworkValidator(_networkRepo);
        }

        public BaseResponse GetAll()
        {
            try
            {
                var list = _networkRepo.GetAll();

                // Fill ProgramCount from detail table when SP doesn't return count.
                foreach (var n in list)
                {
                    if (n.NetworkId > 0)
                    {
                        var ids = _networkRepo.GetProgramIdsByNetwork(n.NetworkId);
                        n.ProgramCount = ids.Count;
                    }
                }

                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load networks.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetByIdWithPrograms(int networkId)
        {
            try
            {
                var header = _networkRepo.GetById(networkId);
                if (header == null)
                    return Response.Fail("Network not found.");

                header.ProgramIds = _networkRepo.GetProgramIdsByNetwork(networkId);
                header.ProgramCount = header.ProgramIds.Count;

                return Response.Ok(header);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load network.", new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveWithPrograms(NetworkDao model, int currentUserId)
        {
            DataAccessManager? db = null;
            try
            {
                var validation = _validator.Validate(model);
                if (!validation.IsValid)
                {
                    var errors = validation.Errors.Select(e => e.ErrorMessage).ToList();
                    return Response.Fail("Validation failed.", errors);
                }

                bool isNew = model.NetworkId == 0;

                model.ProgramIds ??= new List<int>();
                model.ProgramIds = model.ProgramIds.Distinct().ToList();

                db = new DataAccessManager();
                db.SqlConnectionOpen(DataBase.CSTL_ERP_DB);

                if (isNew)
                {
                    model.EntryBy = currentUserId;
                    model.NetworkId = _networkRepo.Insert(model, db);
                    if (model.NetworkId <= 0)
                    {
                        db.SqlConnectionClose(true);
                        return Response.Fail("Failed to create network.");
                    }
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _networkRepo.Update(model, db);
                    if (!ok)
                    {
                        db.SqlConnectionClose(true);
                        return Response.Fail("Update failed.");
                    }
                }

                _networkRepo.SaveProgramsByNetwork(model.NetworkId, model.ProgramIds, db);

                string msg = isNew ? "Network created successfully." : "Network updated successfully.";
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
                    // ignore rollback/close errors; surface original exception
                }

                return Response.Fail("Failed to save network.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Delete(int networkId, int currentUserId)
        {
            try
            {
                bool ok = _networkRepo.Delete(networkId, currentUserId);
                if (!ok)
                    return Response.Fail("Delete failed.");

                return Response.Ok(true, "Network deleted successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete network.", new List<string> { ex.Message });
            }
        }
    }
}
