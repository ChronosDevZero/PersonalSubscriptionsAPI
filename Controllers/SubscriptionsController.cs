using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalSubscriptionsAPI.Contracts.Subscriptions;
using PersonalSubscriptionsAPI.Data;
using PersonalSubscriptionsAPI.Extensions;
using PersonalSubscriptionsAPI.Models;

namespace PersonalSubscriptionsAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/subscriptions")]
public class SubscriptionsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SubscriptionResponse>>> GetAll(CancellationToken cancellationToken)
    {
        if (TryGetCurrentUserId() is not { } userId)
        {
            return Unauthorized();
        }

        var items = await db.Subscriptions
            .AsNoTracking()
            .Where(s => s.UserId == userId)
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);

        return Ok(items.Select(SubscriptionResponse.FromEntity).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SubscriptionResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        if (TryGetCurrentUserId() is not { } userId)
        {
            return Unauthorized();
        }

        var entity = await db.Subscriptions.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        return Ok(SubscriptionResponse.FromEntity(entity));
    }

    [HttpPost]
    public async Task<ActionResult<SubscriptionResponse>> Create(
        [FromBody] CreateSubscriptionRequest request,
        CancellationToken cancellationToken)
    {
        if (TryGetCurrentUserId() is not { } userId)
        {
            return Unauthorized();
        }

        var entity = new Subscription
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = request.Name,
            Amount = request.Amount,
            Currency = request.Currency,
            BillingCycle = request.BillingCycle,
            NextRenewalDate = request.NextRenewalDate,
            Category = request.Category,
            IsActive = request.IsActive,
            Notes = request.Notes,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        db.Subscriptions.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, SubscriptionResponse.FromEntity(entity));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<SubscriptionResponse>> Update(
        Guid id,
        [FromBody] UpdateSubscriptionRequest request,
        CancellationToken cancellationToken)
    {
        if (TryGetCurrentUserId() is not { } userId)
        {
            return Unauthorized();
        }

        var entity = await db.Subscriptions.FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        entity.Name = request.Name;
        entity.Amount = request.Amount;
        entity.Currency = request.Currency;
        entity.BillingCycle = request.BillingCycle;
        entity.NextRenewalDate = request.NextRenewalDate;
        entity.Category = request.Category;
        entity.IsActive = request.IsActive;
        entity.Notes = request.Notes;

        await db.SaveChangesAsync(cancellationToken);

        return Ok(SubscriptionResponse.FromEntity(entity));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (TryGetCurrentUserId() is not { } userId)
        {
            return Unauthorized();
        }

        var entity = await db.Subscriptions.FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        db.Subscriptions.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    private Guid? TryGetCurrentUserId() => User.TryGetUserId();
}