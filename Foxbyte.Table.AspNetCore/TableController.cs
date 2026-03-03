using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Foxbyte.Table.AspNetCore;

/// <summary>
/// Base controller for table endpoints with filtering support.
/// Delegates business logic to TableService from the domain layer.
/// </summary>
/// <typeparam name="TModel">The entity/model type for the table</typeparam>
public class TableController<TModel> : ControllerBase where TModel : class
{
    private readonly TableService<TModel> _service;
    private readonly IFilterOperatorMapper _operatorMapper;

    /// <summary>
    /// Creates a new table controller instance
    /// </summary>
    /// <param name="service">Table service containing business logic</param>
    /// <param name="operatorMapper">Filter operator mapper for string/enum conversion</param>
    public TableController(TableService<TModel> service, IFilterOperatorMapper operatorMapper)
    {
        _service = service;
        _operatorMapper = operatorMapper;
    }

    /// <summary>
    /// Queries table data with optional filtering and pagination.
    /// </summary>
    /// <param name="payload">Table request payload with filter and pagination (required)</param>
    /// <returns>Table result with paginated data and metadata</returns>
    /// <response code="200">Returns the paginated table result with data and metadata</response>
    /// <response code="400">If the request configuration is invalid or unsupported</response>
    [HttpPost("query")]
    public virtual async Task<ActionResult<TableResult<TModel>>> Query([FromBody] TableRequestPayload? payload)
    {
        try
        {
            if (payload == null)
            {
                return BadRequest(new ErrorResponse { Error = "Request payload is required" });
            }

            var request = payload.ToTableRequest(_operatorMapper);
            if (request == null)
            {
                return BadRequest(new ErrorResponse { Error = "Invalid request payload" });
            }

            var result = await _service.QueryAsync(request);
            return Ok(result);
        }
        catch (UnsupportedFilterException)
        {
            return BadRequest(new ErrorResponse { Error = "Unsupported filter configuration" });
        }
        catch (InvalidFilterValueException ex)
        {
            return BadRequest(new ErrorResponse { Error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ErrorResponse { Error = ex.Message });
        }
        catch (NotSupportedException ex)
        {
            return BadRequest(new ErrorResponse { Error = ex.Message });
        }
    }

    /// <summary>
    /// Gets the general table configuration including supported filters and capabilities.
    /// </summary>
    /// <returns>Table configuration with filters and feature availability</returns>
    /// <response code="200">Returns the table configuration</response>
    [HttpGet("config")]
    [ProducesResponseType(typeof(TableConfigResponse), StatusCodes.Status200OK)]
    public virtual ActionResult<TableConfigResponse> GetTableConfig()
    {
        var filters = _service.GetSupportedFilters();

        var mappedFilters = filters.ToDictionary(
            kvp => kvp.Key,
            kvp => _operatorMapper.MaskToStrings(kvp.Value)
        );

        var defaultSort = _service.GetDefaultSort();
        var defaultSortResponse = defaultSort != null
            ? new DefaultSortResponse
            {
                Field = defaultSort.Field,
                Direction = defaultSort.Direction == SortDirection.Asc ? "asc" : "desc"
            }
            : null;

        var config = new TableConfigResponse
        {
            Filters = mappedFilters,
            QuickFilterAvailable = _service.IsQuickFilterAvailable(),
            SortableFields = _service.GetSortableFields(),
            DefaultSort = defaultSortResponse
        };

        return Ok(config);
    }
}
