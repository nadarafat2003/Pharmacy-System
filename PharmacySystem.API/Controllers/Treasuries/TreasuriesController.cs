using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacySystem.Application.DTOs.Common;
using PharmacySystem.Application.DTOs.Treasuries;
using PharmacySystem.Application.Interfaces.IService;
using PharmacySystem.Common.Extensions.Pagination;

namespace PharmacySystem.API.Controllers.Treasuries;

/// <summary>
/// Provides secured endpoints for managing pharmacy treasuries.
/// </summary>
[ApiController]
[Route("api/treasuries")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status401Unauthorized)]
public sealed class TreasuriesController : ControllerBase
{

    private readonly ITreasuryService _treasuryService;

    /// <summary>
    /// Initializes a new instance of the
    /// <see cref="TreasuriesController"/> class.
    /// </summary>
    /// <param name="treasuryService">
    /// The treasury application service.
    /// </param>
    public TreasuriesController(
        ITreasuryService treasuryService)
    {
        _treasuryService = treasuryService;
    }

    /// <summary>
    /// Retrieves a filtered page of treasuries.
    /// </summary>
    /// <param name="pageParameters">
    /// The requested page number and page size.
    /// </param>
    /// <param name="search">
    /// An optional treasury name or code.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the asynchronous operation.
    /// </param>
    /// <returns>
    /// A page of matching treasuries and paging metadata.
    /// </returns>
    [HttpGet]
    [ProducesResponseType(
        typeof(PagedResult<TreasuryDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<TreasuryDto>>> GetAll(
        [FromQuery] PageParameters pageParameters,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        PagedResult<TreasuryDto> result =
            await _treasuryService.GetAllAsync(
                pageParameters,
                search,
                cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Retrieves a treasury by its unique identifier.
    /// </summary>
    /// <param name="id">The treasury identifier.</param>
    /// <param name="cancellationToken">
    /// Cancels the asynchronous operation.
    /// </param>
    /// <returns>The requested treasury.</returns>
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(
        typeof(TreasuryDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status403Forbidden)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TreasuryDto>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        TreasuryDto treasury =
            await _treasuryService.GetByIdAsync(
                id,
                cancellationToken);

        return Ok(treasury);
    }

    /// <summary>
    /// Creates a new treasury.
    /// </summary>
    /// <param name="request">
    /// The treasury creation values.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the asynchronous operation.
    /// </param>
    /// <returns>The newly created treasury.</returns>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(
        typeof(TreasuryDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status403Forbidden)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TreasuryDto>> Create(
        [FromBody] TreasuryCreateDto request,
        CancellationToken cancellationToken = default)
    {
        TreasuryDto treasury =
            await _treasuryService.CreateAsync(
                request,
                cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = treasury.Id },
            treasury);
    }

    /// <summary>
    /// Updates an existing treasury.
    /// </summary>
    /// <param name="id">The treasury identifier.</param>
    /// <param name="request">
    /// The updated treasury values.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the asynchronous operation.
    /// </param>
    /// <returns>The updated treasury.</returns>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(
        typeof(TreasuryDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status403Forbidden)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TreasuryDto>> Update(
        [FromRoute] Guid id,
        [FromBody] TreasuryUpdateDto request,
        CancellationToken cancellationToken = default)
    {
        TreasuryDto treasury =
            await _treasuryService.UpdateAsync(
                id,
                request,
                cancellationToken);

        return Ok(treasury);
    }

    /// <summary>
    /// Soft-deletes an existing treasury.
    /// </summary>
    /// <param name="id">The treasury identifier.</param>
    /// <param name="cancellationToken">
    /// Cancels the asynchronous operation.
    /// </param>
    /// <returns>
    /// An empty response when deletion succeeds.
    /// </returns>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status403Forbidden)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        await _treasuryService.DeleteAsync(
            id,
            cancellationToken);

        return NoContent();
    }
}