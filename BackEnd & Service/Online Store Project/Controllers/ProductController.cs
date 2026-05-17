using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Online_Store_Buisness_Tire.Interfaces;
using Online_Store_Buisness_Tire.Services;
using Online_Store_Project.DOTs.Auth;
using  ContractsLayer.OnlineStore.Shared.DTOs;

namespace Online_Store_Project.Controllers;

[Route("api/Products")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IImageService _imageService;

    public ProductsController(IProductService productService, IImageService imageService)
    {
        _productService = productService;
        _imageService = imageService;
    }

    // ─────────────────────────────────────────────────────────────
    // GET All
    // ─────────────────────────────────────────────────────────────
    [AllowAnonymous]
    [HttpGet("All", Name = "GetAllProducts")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllProducts(int pageNumber = 1, int pageSize = 20)
    {
        try
        {
            var result = await _productService.GetAllProductsAsync(pageNumber, pageSize);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Internal server error", details = ex.Message });
        }
    }

    // ─────────────────────────────────────────────────────────────
    // POST Add  — [FromForm] لأن عندنا صورة + بيانات بنفس الـ request
    // ─────────────────────────────────────────────────────────────
    [Authorize(Roles = "Admin")]
    [HttpPost("Add", Name = "AddProduct")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddProduct([FromForm] ProductCreateApiRequest request)
    {
        // 1. نعرف المسار خارج الـ try لكي نستطيع الوصول إليه في الـ catch
        string? generatedImagePath = null;

        try
        {
            // 2. نحفظ الصورة أولاً
            generatedImagePath = await _imageService.SaveImageAsync(request.ImageFile);

            // 3. نجهز الـ DTO
            var businessDto = new clsProductCreateRequest(
                ProductName: request.ProductName,
                Price: request.Price,
                Quantity: request.Quantity,
                ImagePath: generatedImagePath
            );

            // 4. نحاول الحفظ في الداتا بيز
            int newProductId = await _productService.AddProductAsync(businessDto);

            if (newProductId > 0)
            {
                return CreatedAtAction(nameof(GetProductById), new { id = newProductId }, new { message = "Product added successfully.", id = newProductId });
            }

            // 🚨 وصلنا هنا؟ يعني الداتا بيز رفضت العملية (رجعت 0). يجب حذف الصورة فوراً!
            if (!string.IsNullOrEmpty(generatedImagePath))
            {
                _imageService.DeleteImage(generatedImagePath); // دالة الحذف (سأعطيك كودها بالأسفل)
            }

            return BadRequest(new { message = "Failed to add product." });
        }
        catch (Exception ex)
        {
            // 🚨 حدث انهيار (Exception) في قاعدة البيانات أو السيرفر؟ يجب حذف الصورة فوراً!
            if (!string.IsNullOrEmpty(generatedImagePath))
            {
                _imageService.DeleteImage(generatedImagePath);
            }

            return StatusCode(500, new { error = "An error occurred while saving. The uploaded file was rolled back.", details = ex.Message });
        }
    }

    // ─────────────────────────────────────────────────────────────
    // DELETE
    // ─────────────────────────────────────────────────────────────
    [Authorize(Roles = "Admin")]
    [HttpDelete("Delete/{id}", Name = "DeleteProduct")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        try
        {
            bool result = await _productService.DeleteAsync(id);

            if (result) return Ok(new { message = "Product deleted successfully." });

            return NotFound(new { message = $"Product with ID {id} not found." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    // ─────────────────────────────────────────────────────────────
    // PUT Update  — [FromForm] لأن ممكن في صورة جديدة
    // ─────────────────────────────────────────────────────────────
    // PUT Update  — [FromForm] مع حذف الصورة القديمة والـ Rollback
    // ─────────────────────────────────────────────────────────────
    [Authorize(Roles = "Admin")]
    [HttpPut("Update/{id}", Name = "UpdateProduct")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProduct(int id, [FromForm] ProductUpdateApiRequest request)
    {
        if (id != request.ProductID)
            return BadRequest(new { message = "ID mismatch. The URL ID must match the Body ID." });

        string? newImagePath = null; // للاحتفاظ بمسار الصورة الجديدة (في حال الرفع)

        try
        {
            // 1. إحضار المنتج القديم لمعرفة مسار صورته الحالية
            var existingProduct = await _productService.FindAsync(id);
            if (existingProduct == null)
                return NotFound(new { message = $"Product with ID {id} not found." });

            // 2. رفع الصورة الجديدة (دالة SaveImageAsync ستُرجع null بهدوء إذا لم يرفع المستخدم شيئاً)
            newImagePath = await _imageService.SaveImageAsync(request.ImageFile);

            // 3. تحديد المسار النهائي: إذا رفع صورة نأخذ الجديد، وإلا نحتفظ بالقديم!
            string? finalImagePath = newImagePath ?? existingProduct.ImagePath;

            // 4. تجهيز الـ DTO النظيف للداتا بيز
            var businessDto = new clsProductUpdateRequest(
                ProductID: request.ProductID,
                ProductName: request.ProductName,
                Price: request.Price,
                Quantity: request.Quantity,
                ImagePath: finalImagePath
            );

            // 5. محاولة التحديث في قاعدة البيانات
            bool isUpdated = await _productService.UpdateProductAsync(businessDto);

            if (isUpdated)
            {
                // 🚀 سحر الهندسة: التحديث نجح، وتم رفع صورة جديدة؟ إذن احذف الصورة القديمة من السيرفر!
                if (!string.IsNullOrEmpty(newImagePath) && !string.IsNullOrEmpty(existingProduct.ImagePath))
                {
                    _imageService.DeleteImage(existingProduct.ImagePath);
                }

                return Ok(new { message = "Product updated successfully." });
            }

            // 🚨 وصلنا هنا؟ الداتا بيز رفضت التحديث. نحذف الصورة "الجديدة" فوراً (Rollback)
            if (!string.IsNullOrEmpty(newImagePath))
            {
                _imageService.DeleteImage(newImagePath);
            }

            return BadRequest(new { message = "Failed to update product." });
        }
        catch (ArgumentException ex) // يتم اصطياد أخطاء الـ Validation (حجم/امتداد الصورة) هنا
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            // 🚨 حدث انهيار عام في النظام؟ تراجع عن الصورة الجديدة!
            if (!string.IsNullOrEmpty(newImagePath))
            {
                _imageService.DeleteImage(newImagePath);
            }

            return StatusCode(500, new { error = "Internal server error. Any uploaded files were rolled back.", details = ex.Message });
        }
    }



    // ─────────────────────────────────────────────────────────────
    // GET by ID
    // ─────────────────────────────────────────────────────────────
    [AllowAnonymous]
    [HttpGet("FindById/{id}", Name = "GetProductById")]
    public async Task<IActionResult> GetProductById(int id)
    {
        var result = await _productService.FindAsync(id);
        if (result == null) return NotFound(new { message = "Product not found." });
        return Ok(result);
    }

    // ─────────────────────────────────────────────────────────────
    // GET by Name
    // ─────────────────────────────────────────────────────────────
    [AllowAnonymous]
    [HttpGet("FindByName/{name}", Name = "GetProductByName")]
    public async Task<IActionResult> FindProductByName(string name)
    {
        var result = await _productService.FindAsync(name);
        if (result == null) return NotFound(new { message = "Product not found." });
        return Ok(result);
    }

    // ─────────────────────────────────────────────────────────────
    // PATCH UpdateStock
    // ─────────────────────────────────────────────────────────────
    [Authorize(Roles = "Admin")]
    [HttpPatch("UpdateStock/{id}", Name = "UpdateStock")]
    public async Task<IActionResult> UpdateStock(int id, [FromBody] int newQuantity)
    {
        try
        {
            bool result = await _productService.UpdateStockAsync(id, newQuantity);

            if (result) return Ok(new { message = "Product stock updated successfully." });

            return BadRequest(new { message = "Failed to update stock or product not found." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [AllowAnonymous]
    [HttpPost("Search", Name = "SearchProducts")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SearchProducts([FromBody] clsProductSearchRequest request)
    {
        try
        {
            var results = await _productService.SearchProductsAsync(request);
            return Ok(results);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
