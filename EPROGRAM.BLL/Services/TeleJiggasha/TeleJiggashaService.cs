using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.TeleJiggasha;
using EPROGRAM.DAL.Repositories.TeleJiggasha;
using EPROGRAM.DAO.Entities.TeleJiggasha;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.TeleJiggasha
{
    public class TeleJiggashaService : ITeleJiggasha
    {
        private readonly TeleJiggashaRepository _repo;

        public TeleJiggashaService(TeleJiggashaRepository repo)
        {
            _repo = repo;
        }

        public BaseResponse GetList()
        {
            try
            {
                var (rows, total) = _repo.GetList();
                return Response.Ok(new
                {
                    Items = rows,
                    TotalCount = total
                });
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load TeleJiggasha list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse SaveExcelUpload(List<TeleJiggashaUploadRowDao> rows, int currentUserId)
        {
            if (rows == null || rows.Count == 0)
                return Response.Fail("No TeleJiggasha rows to save.");

            try
            {
                bool ok = _repo.SaveExcelUpload(rows, currentUserId, out int insertedCount);
                if (!ok)
                    return Response.Fail("Failed to save TeleJiggasha rows.");

                return Response.Ok(new
                {
                    InsertedCount = insertedCount
                }, "TeleJiggasha rows saved successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save TeleJiggasha rows.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetGenderLookup()
        {
            try
            {
                return Response.Ok(_repo.GetGenderLookup());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load gender lookup.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetMaritalStatusLookup()
        {
            try
            {
                return Response.Ok(_repo.GetMaritalStatusLookup());
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load marital status lookup.", new List<string> { ex.Message });
            }
        }
    }
}
