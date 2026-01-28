using Microsoft.AspNetCore.Mvc;
using RestaurantOrderApi.Dto;
using RestaurantOrderApi.Services;

namespace RestaurantOrderApi.Controllers;

[ApiController]
[Route("api/tables")]
public class TablesController : ControllerBase
{
    private readonly ITableService _tableService;

    public TablesController(ITableService tableService)
    {
        _tableService = tableService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TableDto>>> GetAllTables()
    {
        var tables = await _tableService.GetAllTablesAsync();
        return Ok(tables);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TableDto>> GetTableById(int id)
    {
        var table = await _tableService.GetTableByIdAsync(id);
        return Ok(table);
    }

    [HttpPost]
    public async Task<ActionResult<TableDto>> CreateTable([FromBody] CreateTableDto createTableDto)
    {
        var createdTable = await _tableService.CreateTableAsync(createTableDto);
        return CreatedAtAction(nameof(GetTableById), new { id = createdTable.Id }, createdTable);
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<TableDto>> UpdateTable(int id, [FromBody] UpdateTableDto updateTableDto)
    {
        var updatedTable = await _tableService.UpdateTableAsync(id, updateTableDto);
        return Ok(updatedTable);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTable(int id)
    {
        await _tableService.DeleteTableAsync(id);
        return NoContent();
    }
}