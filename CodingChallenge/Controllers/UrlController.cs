using CodingChallenge.Dto;
using CodingChallenge.Service;
using Microsoft.AspNetCore.Mvc;

namespace CodingChallenge.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UrlController(IUrlService urlService) : ControllerBase
{

    /// <summary>
    /// This action take long url and generate new short one
    /// </summary>
    /// <param name="originalUrl">The original url you wanna to make it short</param>
    /// <returns>The new Generate short Url </returns>
    /// <response code="200">If the short url Generated successfully</response>
    /// <response code="400">If the request body has wrong parameters </response>
    /// <response code="500">If there is an internal server error</response>

    [HttpPost("shorten")]
    public async Task<IActionResult> ShortenUrl([FromBody] string originalUrl)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var response = await urlService.ShortenUrlAsync(originalUrl);
            return Ok(response);
        }
        catch(Exception ex) 
        {
            return StatusCode(500, new { message = "An error occurred while shortening the URL", error = ex.Message });
        }
    }

    /// <summary>
    /// This action redirects the user to the original URL from a short code.
    /// </summary>
    /// <param name="shortCode">The unique short code of the URL.</param>
    /// <returns>A redirect response to the original URL.</returns>
    /// <response code="302">If the short code exists, redirects to the original URL.</response>
    /// <response code="404">If the short code does not exist.</response>
    /// <response code="500">If there is an internal server error.</response>

    [HttpGet("{shortCode}/redirect")]
    public async Task<IActionResult> RedirectToOriginalUrl(string shortCode)
    {
        try
        {
            var originalUrl = await urlService.GetOriginalUrlAsync(shortCode);

            if (originalUrl == null)
                return NotFound(new { message = "Short URL not found" });

            await urlService.RecordVisitAsync(originalUrl);

            return Ok(new { OriginalUrl = originalUrl });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while Visiting the URL", error = ex.Message });
        }
        
    }

    /// <summary>
    /// Retrieves statistics for a specific short URL.
    /// </summary>
    /// <param name="shortCode">The unique short code of the URL.</param>
    /// <returns>
    /// An <see cref="UrlStatsResponse"/> object containing the original URL, 
    /// short code, short URL, total visits, creation date, and last visited date.
    /// </returns>
    /// <response code="200">If the statistics were retrieved successfully.</response>
    /// <response code="404">If the short code does not exist.</response>
    /// <response code="500">If there is an internal server error.</response>

    [HttpGet("{shortCode}/stats")]
    public async Task<IActionResult> GetUrlStats(string shortCode)
    {
        try
        {
            var stats = await urlService.UrlStatsAsync(shortCode);

            if (stats == null)
                return NotFound(new { message = "Short URL not found" });

            return Ok(stats);
        }
        catch(Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while Visiting the URL", error = ex.Message });
        }

    }
}
