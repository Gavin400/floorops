# FloorOps

A small web app for grocery warehouses that helps staff record waste where it happens, shows managers where products are being lost, and suggests substitutes when something is out of stock during picking.

I got the idea from working on a warehouse floor. Damaged and dropped items often go unrecorded, the stock numbers drift away from reality, and pickers end up at empty locations. FloorOps is my attempt at fixing that.

🚧 **Work in progress.** I'm building this step by step and pushing as I go.

## What it will do

- Log damaged, dropped or expired items in a few taps from a phone
- Record items found under racks during aisle sweeps
- Keep stock accurate by reducing it automatically when waste is logged
- Tell pickers which batch to take first (earliest expiry first)
- Suggest substitutes that match the original product (same category, same dietary needs, never more expensive)
- Flag stock that is about to expire every night
- Show managers which aisles, products and shifts cause the most waste, and what it costs
- Live waste feed for shift leads
- German and English UI

## Tech

- ASP.NET Core (.NET 10), Entity Framework Core, SQL Server
- Angular
- SignalR for live updates

## Design

The thinking behind the project, the data model and the main decisions are in [docs/design.md](docs/design.md).

## Progress

- [x] Design document
- [ ] Backend: data model and database
- [ ] Backend: waste logging and stock
- [ ] Backend: login and roles
- [ ] Backend: substitution logic with tests
- [ ] Backend: expiry check and reports
- [ ] Frontend
- [ ] Deployed online

All product, location and order data in this project is made up.