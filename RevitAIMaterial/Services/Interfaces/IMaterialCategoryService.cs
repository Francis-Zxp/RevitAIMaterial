using System.Collections.Generic;
using RevitAIMaterial.Models;

namespace RevitAIMaterial.Services.Interfaces
{
    public interface IMaterialCategoryService
    {
        IEnumerable<MaterialCategory> GetAllCategories();
        MaterialCategory GetCategoryByName(string name);
    }
} 