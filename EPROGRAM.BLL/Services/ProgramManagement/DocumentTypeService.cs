using System;
using System.Collections.Generic;
using EPROGRAM.BLL.Interfaces.ProgramManagement;
using EPROGRAM.BLL.Validators.ProgramManagement;
using EPROGRAM.DAL.Repositories.ProgramManagement;
using EPROGRAM.DAO.Entities.ProgramManagement;
using EPROGRAM.Shared.Responses;

namespace EPROGRAM.BLL.Services.ProgramManagement
{
    public class DocumentTypeService : IDocumentTypeService
    {
        private readonly DocumentTypeRepository _repo;
        private readonly DocumentTypeValidator _validator;

        public DocumentTypeService(DocumentTypeRepository repo)
        {
            _repo = repo;
            _validator = new DocumentTypeValidator(_repo);
        }

        public BaseResponse GetAll(bool onlyActive)
        {
            try
            {
                var list = _repo.GetAll(onlyActive);
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load document types.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse GetById(int documentTypeId)
        {
            try
            {
                var docType = _repo.GetById(documentTypeId);
                if (docType == null)
                    return Response.Fail("Document type not found.");

                return Response.Ok(docType);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load document type.",
                    new List<string> { ex.Message });
            }
        }

        public BaseResponse Save(DocumentTypeDao model, int currentUserId)
        {
            try
            {
                var validation = _validator.Validate(model);
                if (!validation.IsValid)
                {
                    var errors = new List<string>();
                    foreach (var e in validation.Errors)
                        errors.Add(e.ErrorMessage);

                    return Response.Fail("Validation failed.", errors);
                }

                if (model.DocumentTypeId == 0)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model);
                    model.DocumentTypeId = newId;
                    return Response.Ok(model, "Document type created successfully.");
                }
                else
                {
                    if (model.IsActive == false)
                    {
                        if (_repo.HasActiveProgram(model.DocumentTypeId))
                        {
                            return Response.Fail(
                                "Cannot inactivate: active programs are linked to this document type.",
                                new List<string> { "Active programs exist under this document type." }
                            );
                        }
                    }

                    model.UpdateBy = currentUserId;
                    bool ok = _repo.Update(model);
                    if (!ok)
                        return Response.Fail("Update failed.");

                    return Response.Ok(model, "Document type updated successfully.");
                }
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save document type.",
                    new List<string> { ex.Message });
            }
        }

    }
}
