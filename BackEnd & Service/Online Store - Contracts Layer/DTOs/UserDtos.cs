using System;
using System.Collections.Generic;
using System.Text;

namespace Online_Store_DataAccess_Tire.DTOs
{
    public sealed record InsertUserRequest(
        string FullName,
        string Email,
        string PasswordHash,
        string Role = "User"
    );  

    public sealed record UpdateUserRequest(
        int UserID,
        string FullName,
        string Email,
        string Role
    );

    public sealed record UpdatePasswordRequest(
        int UserID,
        string NewPasswordHash
    );

    public sealed record SearchUsersRequest(
        string Keyword,
        string? Role = null,
        int PageNumber = 1,
        int PageSize = 20
    );

    public sealed record PagedRequest(
        int PageNumber = 1,
        int PageSize = 20
    );

    public sealed record PagedResult<T>(
        IReadOnlyList<T> Items,
        int TotalCount
    );
}
