using EPROGRAM.BLL.Interfaces.Product;
using EPROGRAM.BLL.Validators.Product;
using EPROGRAM.DAL.Repositories.Product;
using EPROGRAM.DAO.Entities.Product;
using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation.Results;

namespace EPROGRAM.BLL.Services.Product
{
    public class ProductService : IProduct
    {
        private readonly ProductRepository _repo;
        private readonly ProductValidator _validator;

        public ProductService(ProductRepository repo)
        {
            _repo = repo;
            _validator = new ProductValidator();
        }

        public BaseResponse GetAll()
        {
            try
            {
                var list = _repo.GetAll();
                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load products.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetById(int id)
        {
            try
            {
                var item = _repo.GetById(id);
                if (item == null) return Response.Fail("Product not found.");
                return Response.Ok(item);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load product.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Save(ProductDao model, int currentUserId)
        {
            try
            {
                ValidationResult result = _validator.Validate(model);
                if (!result.IsValid)
                {
                    var errors = result.Errors.Select(e => e.ErrorMessage).ToList();
                    return Response.Fail("Validation failed.", errors);
                }

                if (model.ProductId == 0)
                {
                    model.EntryBy = currentUserId;
                    int newId = _repo.Insert(model);
                    model.ProductId = newId;
                    return Response.Ok(model, "Product created successfully.");
                }
                else
                {
                    model.UpdateBy = currentUserId;
                    bool ok = _repo.Update(model);
                    if (!ok) return Response.Fail("Update failed.");
                    return Response.Ok(model, "Product updated successfully.");
                }
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to save product.", new List<string> { ex.Message });
            }
        }

        public BaseResponse Delete(int id)
        {
            try
            {
                var item = _repo.GetById(id);
                if (item == null) return Response.Fail("Product not found.");

                bool ok = _repo.Delete(id);
                if (!ok) return Response.Fail("Delete failed.");

                return Response.Ok(true, "Product deleted successfully.");
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to delete product.", new List<string> { ex.Message });
            }
        }

        // -------- DDL --------

        public BaseResponse GetAllUOM()
        {
            try
            {
                var dt = _repo.GetAllUOM_DT();
                var list = new List<object>();

                if (dt != null)
                {
                    foreach (DataRow r in dt.Rows)
                        list.Add(new { UOMId = Convert.ToInt32(r["UOMId"]), UOMName = Convert.ToString(r["UOM"]) ?? "" });
                }

                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load UOM list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetAllProductCategory()
        {
            try
            {
                var dt = _repo.GetAllCategory_DT();
                var list = new List<object>();

                if (dt != null)
                {
                    foreach (DataRow r in dt.Rows)
                        list.Add(new { ProductCategoryId = Convert.ToInt32(r["ProductCategoryId"]), CategoryName = Convert.ToString(r["CategoryName"]) ?? "" });
                }

                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load product category list.", new List<string> { ex.Message });
            }
        }

        public BaseResponse GetAllProductType()
        {
            try
            {
                var dt = _repo.GetAllType_DT();
                var list = new List<object>();

                if (dt != null)
                {
                    foreach (DataRow r in dt.Rows)
                        list.Add(new { ProductTypeId = Convert.ToInt32(r["ProductTypeId"]), ProductTypeName = Convert.ToString(r["ProductTypeName"]) ?? "" });
                }

                return Response.Ok(list);
            }
            catch (Exception ex)
            {
                return Response.Fail("Failed to load product type list.", new List<string> { ex.Message });
            }
        }
    }
}
