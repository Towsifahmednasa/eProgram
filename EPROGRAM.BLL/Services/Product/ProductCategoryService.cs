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
    public class ProductCategoryService : IProductCategory
    {
        private readonly ProductCategoryRepository _repo;
        private readonly ProductCategoryValidator _validator;

        public ProductCategoryService(ProductCategoryRepository repo)
        {
            _repo = repo;
            _validator = new ProductCategoryValidator(_repo);
        }

        public BaseResponse GetAll()
        {
            try
            {
                List<ProductCategoryDao> list = _repo.GetAll();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load Product Category list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetById(int id)
        {
            try
            {
                var item = _repo.GetById(id);
                if (item == null)
                    return Response.Fail("Product Category not found.");

                return Response.Ok(item);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load Product Category.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Save(ProductCategoryDao model, int currentUserId)
        {
            try
            {
                ValidationResult vr = _validator.Validate(model);
                if (!vr.IsValid)
                {
                    var errors = vr.Errors.Select(e => e.ErrorMessage).ToList();
                    return Response.Fail("Validation failed.", errors);
                }

                if (model.ProductCategoryId == 0)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model);
                    model.ProductCategoryId = newId;
                    return Response.Ok(model, "Product Category created successfully.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _repo.Update(model);
                    if (!ok)
                    {
                        return Response.Fail("Update failed.", new List<string> { "Database update returned false." });
                    }
                    return Response.Ok(model, "Product Category updated successfully.");
                }
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save Product Category.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Delete(int id, int currentUserId)
        {
            try
            {
                var item = _repo.GetById(id);
                if (item == null)
                    return Response.Fail("Product Category not found.");

                if (item.HasActiveChild)
                {
                    return Response.Fail("Cannot delete this Product Category because active products are using it.");
                }

                if (item.HasChild)
                {
                    bool softOk = _repo.SoftDelete(id, currentUserId);
                    if (!softOk)
                        return Response.Fail("Product Category could not be inactivated.");

                    return Response.Ok(true, "Product Category inactivated successfully because products are linked to it.");
                }

                bool hardOk = _repo.HardDelete(id);
                if (!hardOk)
                    return Response.Fail("Product Category could not be deleted.");

                return Response.Ok(true, "Product Category deleted permanently.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete Product Category.", new List<string> { ex.Message });
            }
        }
    }
}
