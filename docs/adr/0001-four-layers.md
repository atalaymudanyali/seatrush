# 0001. Four layers, one project each

**Status:** Accepted · 2026-12-28

## Context

Seatrush will talk to a database, a cache, a message broker, a payment provider and an AI
model. Its own rules, like how long a hold lasts, should stay the same when one of those
changes, and should be testable without starting any of them.

## Decision

I chose four layers because they make the system easier to test and easier to change:

- **Easier to test, because the rules don't depend on anything outside.** A rule like "an
  event has to start in the future" needs only an event and a date, so its test starts no
  database and no web server. It runs in milliseconds, and when it fails, the rule is
  wrong, not the network.
- **Easier to change, because each outside service sits behind an interface.** Application
  says "charge this card" without knowing who does it. A new payment provider means one new
  piece in Infrastructure, and the rules about seats and orders stay as they are.

Each layer is its own project, and may only use the next:

| Project | Holds | May use |
|---|---|---|
| `Seatrush.Api` | Addresses and status codes | Infrastructure |
| `Seatrush.Infrastructure` | Everything that talks to the outside | Application |
| `Seatrush.Application` | What the system does, step by step | Domain |
| `Seatrush.Domain` | The ticket rules | nothing |

Two things guard the borders. The compiler refuses code from a project that isn't
referenced, and `LayerTests` fails when Domain or Application gets a new reference.

## Alternatives

| Option | Why not |
|---|---|
| One project with folders | Simpler, and right for a small app with one database. But the borders are only a promise: nothing stops database code from slipping into the rules. |
| One folder per feature, with everything it needs inside | Keeps related code together. But the features here share the same seats and orders, so the shared rules need a home of their own. |

## Consequences

- More files, and a small feature often touches several projects.
- Api references Infrastructure to connect everything at startup, so the compiler can't
  stop an endpoint from using the database directly. That's left to review.
- Small helper services, like the mock payment provider, stay at one project each.
