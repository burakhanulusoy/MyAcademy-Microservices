using Catalog.API.DTOs.CategoryDtos;
using Catalog.API.Entities;
using Catalog.API.Repositories.CategoryRepositories;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(ICategoryRepository _categoryRepository
                                     , IValidator<CreateCategoryDto> createValidator
                                     , IValidator<UpdateCategoryDto> updateValidator
        ) : ControllerBase
    {

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoryRepository.GetAllAsync();
            var mappedCategories = categories.Adapt<List<ResultCategoryDto>>();
            return Ok(mappedCategories);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {

            var catgeory = await _categoryRepository.GetByIdAsync(id);

            if (catgeory is null)
                return BadRequest("Bu id sahip kategori bulunamadı");



            await _categoryRepository.DeleteAsync(id);
            return Ok("Silinme işlemi başarılı");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var catgeory = await _categoryRepository.GetByIdAsync(id);

            if (catgeory is null)
                return BadRequest("Bu id sahip kategori bulunamadı");


            var mappedCategory = catgeory.Adapt<UpdateCategoryDto>();

            return Ok(mappedCategory);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateCategoryDto dto)
        {
            var validation = await updateValidator.ValidateAsync(dto);

            if (!validation.IsValid)
                return ValidationProblem(new ValidationProblemDetails(
                    validation.ToDictionary()));

            var mappedCategory = dto.Adapt<Category>();

            await _categoryRepository.UpdateAsync(mappedCategory);

            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDto dto)
        {
            var validation = await createValidator.ValidateAsync(dto);

            if (!validation.IsValid)
                return ValidationProblem(new ValidationProblemDetails(
                    validation.ToDictionary()));

            var mappedCategory = dto.Adapt<Category>();

            await _categoryRepository.CreateAsync(mappedCategory);

            return Created();
        }



    }
}
