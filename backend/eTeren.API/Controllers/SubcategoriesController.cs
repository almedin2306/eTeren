using eTeren.Model.Requests;
using eTeren.Model.Responses;
using eTeren.Model.Search;
using eTeren.Services.Reference;
using Microsoft.AspNetCore.Mvc;

namespace eTeren.API.Controllers;

[Route("api/subcategories")]
public sealed class SubcategoriesController(SubcategoryService service)
    : ReferenceController<SubcategoryResponse, SubcategorySearch, SubcategoryRequest>(service);
