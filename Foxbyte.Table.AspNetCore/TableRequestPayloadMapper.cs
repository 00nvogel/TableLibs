namespace Foxbyte.Table.AspNetCore;

/// <summary>
/// Maps presentation layer payloads to domain layer models
/// </summary>
public static class TableRequestPayloadMapper
{
    /// <summary>
    /// Converts a TableRequestPayload to a TableRequest
    /// </summary>
    /// <param name="payload">The payload from the HTTP request</param>
    /// <param name="operatorMapper">The filter operator mapper to use</param>
    /// <returns>Domain model for table operations, or null if payload is null</returns>
    public static TableRequest? ToTableRequest(this TableRequestPayload? payload, IFilterOperatorMapper operatorMapper)
    {
        if (payload == null)
            return null;

        return new TableRequest
        {
            Filter = payload.Filter.ToFilterModel(operatorMapper),
            Pagination = payload.Pagination.ToPaginationModel(),
            Sort = payload.Sort.ToSortModel()
        };
    }

    /// <summary>
    /// Converts a PaginationPayload to a PaginationModel
    /// </summary>
    /// <param name="payload">The payload from the HTTP request</param>
    /// <returns>Domain model for pagination</returns>
    public static PaginationModel ToPaginationModel(this PaginationPayload payload)
    {
        return new PaginationModel
        {
            Page = payload.Page,
            PageSize = payload.PageSize
        };
    }

    /// <summary>
    /// Converts a FilterPayload (with string operators) to a FilterModel (with enum operators)
    /// </summary>
    /// <param name="payload">The payload from the HTTP request</param>
    /// <param name="operatorMapper">The filter operator mapper to use</param>
    /// <returns>Domain model for filtering, or null if payload is null</returns>
    /// <exception cref="ArgumentException">Thrown when an operator string cannot be mapped</exception>
    public static FilterModel? ToFilterModel(this FilterPayload? payload, IFilterOperatorMapper operatorMapper)
    {
        if (payload == null)
            return null;

        var items = payload.Items?
            .Select(item => new FilterItem
            {
                Field = item.Field,
                Value = item.Value,
                Operator = operatorMapper.FromString(item.Operator)
            })
            .ToArray() ?? Array.Empty<FilterItem>();

        return new FilterModel
        {
            Items = items,
            LogicOperator = ParseLogicOperator(payload.LogicOperator),
            QuickFilterValue = payload.QuickFilterValue,
        };
    }

    /// <summary>
    /// Converts a SortPayload to a SortModel
    /// </summary>
    /// <param name="payload">The payload from the HTTP request</param>
    /// <returns>Domain model for sorting, or null if payload is null</returns>
    /// <exception cref="ArgumentException">Thrown when the direction string is invalid</exception>
    public static SortModel? ToSortModel(this SortPayload? payload)
    {
        if (payload == null)
            return null;

        return new SortModel
        {
            Field = payload.Field,
            Direction = ParseSortDirection(payload.Direction)
        };
    }

    private static FilterLogicOperator? ParseLogicOperator(string? logicOperator)
    {
        if (string.IsNullOrWhiteSpace(logicOperator))
            return null;

        return logicOperator.ToLowerInvariant() switch
        {
            "and" => FilterLogicOperator.And,
            "or" => FilterLogicOperator.Or,
            _ => throw new ArgumentException($"Unsupported logic operator: {logicOperator}", nameof(logicOperator))
        };
    }

    private static SortDirection ParseSortDirection(string? direction)
    {
        if (string.IsNullOrWhiteSpace(direction))
            return SortDirection.Asc;

        return direction.ToLowerInvariant() switch
        {
            "asc" => SortDirection.Asc,
            "desc" => SortDirection.Desc,
            _ => throw new ArgumentException($"Unsupported sort direction: {direction}", nameof(direction))
        };
    }
}
