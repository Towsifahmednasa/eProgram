using System;
using System.Collections.Generic;
using System.Linq;
using EPROGRAM.BLL.Interfaces.Product;
using EPROGRAM.BLL.Validators.Product;
using EPROGRAM.DAL.Repositories.Product;
using EPROGRAM.DAO.Entities.Product;
using EPROGRAM.Shared.Responses;
using FluentValidation.Results;

namespace EPROGRAM.BLL.Services.Product
{
    public class ProductTypeService : IProductType
    {
        private readonly ProductTypeRepository _repo;
        private readonly ProductTypeValidator _validator;

        public ProductTypeService(ProductTypeRepository repo)
        {
            _repo = repo;
            _validator = new ProductTypeValidator(_repo);
        }

        public BaseResponse GetAll()
        {
            try
            {
                List<ProductTypeDao> list = _repo.GetAll();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load Product Type list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetById(int id)
        {
            try
            {
                var item = _repo.GetById(id);
                if (item == null)
                    return Response.Fail("Product Type not found.");

                return Response.Ok(item);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load Product Type.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Save(ProductTypeDao model, int currentUserId)
        {
            try
            {
                ValidationResult vr = _validator.Validate(model);
                if (!vr.IsValid)
                {
                    var errors = vr.Errors.Select(e => e.ErrorMessage).ToList();
                    return Response.Fail("Validation failed.", errors);
                }

                if (model.ProductTypeId == 0)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model);
                    model.ProductTypeId = newId;
                    return Response.Ok(model, "Product Type created successfully.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _repo.Update(model);
                    if (!ok)
                    {
                        return Response.Fail("Update failed.", new List<string> { "Database update returned false." });
                    }
                    return Response.Ok(model, "Product Type updated successfully.");
                }
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save Product Type.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Delete(int id, int currentUserId)
        {
            try
            {
                var item = _repo.GetById(id);
                if (item == null)
                    return Response.Fail("Product Type not found.");

                if (item.HasActiveChild)
                {
                    return Response.Fail("Cannot delete this Product Type because active products are using it.");
                }

                if (item.HasChild)
                {
                    bool softOk = _repo.SoftDelete(id, currentUserId);
                    if (!softOk)
                        return Response.Fail("Product Type could not be inactivated.");

                    return Response.Ok(true, "Product Type inactivated successfully because products are linked to it.");
                }

                bool hardOk = _repo.HardDelete(id);
                if (!hardOk)
                    return Response.Fail("Product Type could not be deleted.");

                return Response.Ok(true, "Product Type deleted permanently.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete Product Type.", new List<string> { ex.Message });
            }
        }
    }
}
