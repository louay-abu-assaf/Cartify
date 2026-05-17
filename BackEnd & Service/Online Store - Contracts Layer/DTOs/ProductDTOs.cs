using System;
using System.Collections.Generic;
using System.Text;

namespace Online_Store_DataAccess_Tire.DTOs
{
    public sealed record InsertProductRequest(
    string ProductName,
    decimal Price,
    int Quantity
);

    public sealed record UpdateProductRequest(
        int ProductID,
        string ProductName,
        decimal Price,
        int Quantity
    );

    public sealed record SearchProductsRequest(
        string Keyword,
        decimal? MinPrice = null,
        decimal? MaxPrice = null,
        bool InStockOnly = false,
        int PageNumber = 1,
        int PageSize = 20
    );

}
