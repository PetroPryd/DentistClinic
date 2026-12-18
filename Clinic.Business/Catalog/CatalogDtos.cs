using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Business.Catalog
{
    // "record" = a small immutable class: properties set once through the constructor,
    // with Equals/ToString generated. Ideal for data that is only read.

    public record ProcedureDto(
        int Id,
        int CategoryId,
        string Name,               // already in the visitor's language (or the default)
        string? Description,
        decimal Price,
        int DurationMinutes,
        int? MinAge,
        int? MaxAge,
        string? ImageUrl,
        bool IsBookableOnline);

    public record CategoryDto(
        int Id,
        string Name,
        string? Description,
        IReadOnlyList<ProcedureDto> Procedures);
}
