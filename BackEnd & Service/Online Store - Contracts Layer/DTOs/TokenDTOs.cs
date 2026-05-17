using System;
using System.Collections.Generic;
using System.Text;

namespace Online_Store_DataAccess_Tire.DTOs
{
    public sealed record InsertTokenRequest(
        int UserID,
        string Token,
        DateTime Expires
    );

    public sealed record ValidateAndRotateRequest(
        string OldToken,
        string NewToken,
        DateTime NewExpires
    );

    public sealed record ValidateAndRotateResult(
        int UserID,
        string Role,
        int NewTokenID
    );

}
