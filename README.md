# Seatrush

An event ticketing backend in .NET 10 and PostgreSQL. The goal is to stay correct in the
minute tickets go on sale, when many people want the same seat.

## Start it

You need Docker. This starts PostgreSQL and the API:

```bash
make up
```

Then open http://localhost:8080/docs. `make down` stops everything and keeps the data.
To run the tests with `make test`, you also need the .NET 10 SDK.

## What works

- Health checks: `/healthz` (is it running?) and `/readyz` (can it reach its database?)
- One error format with a stable `code`, and API docs at `/docs`

## What's coming

Events, seat maps, timed seat holds, orders with a mock payment provider, notifications
and load tests, tracked in the [issues](https://github.com/atalaymudanyali/seatrush/issues).

## How it's built

Design decisions are recorded in [docs/adr](docs/adr). I make the decisions and try every
change myself. Claude Code writes most of the code.
