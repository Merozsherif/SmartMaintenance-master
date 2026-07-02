namespace SM.Application.DTOs.Common;

public class FilterRequest
{
      public string? Search { get; set; }
      public DateTime? CreatedFrom { get; set; }
      public DateTime? CreatedTo { get; set; }

      // Pagination
      public int PageNumber { get; set; } = 1;
      public int PageSize { get; set; } = 10;
}
