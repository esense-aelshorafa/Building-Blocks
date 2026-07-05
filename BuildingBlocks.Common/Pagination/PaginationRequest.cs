using eSense.PlatformX.BuildingBlocks.Common.Enums;
using eSense.PlatformX.BuildingBlocks.Common.Exceptions;

namespace eSense.PlatformX.BuildingBlocks.Common.Pagination;

public class PaginationRequest
{
    private const int MaxPageSize = 100;

    private int _pageNumber = 1;
    private int _pageSize = 10;

    public int PageNumber
    {
        get => _pageNumber;
        set
        {
            if (value < 1)
                throw new ValidationException(
                    "Pagination.InvalidPageNumber",
                    "PageNumber must be greater than or equal to 1.");
            _pageNumber = value;
        }
    }

    public int PageSize
    {
        get => _pageSize;
        set
        {
            if (value < 1)
                throw new ValidationException(
                    "Pagination.InvalidPageSize",
                    "PageSize must be greater than or equal to 1.");
            if (value > MaxPageSize)
                throw new ValidationException(
                    "Pagination.PageSizeExceeded",
                    $"PageSize cannot exceed {MaxPageSize}.");
            _pageSize = value;
        }
    }

    public string? SortBy { get; set; }

    public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
}
