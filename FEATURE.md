# FXV-212: Don't give out stale vols

**Reporter:** Product owner, FX trading tools
**Priority:** High, needed before go-live

## Background

Last month a trader gave a client a price based on vols that hadn't updated for
hours, and we only noticed after the trade was done. Traders must never work from
stale data.

## Ask

Make sure the get-vol endpoint (`GET /api/surfaces/{pair}/vol`) handles stale
surfaces correctly.

## Acceptance criteria

- The get-vol endpoint handles stale surfaces correctly.
- Covered by tests.
