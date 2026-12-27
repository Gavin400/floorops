# FloorOps – Design

Status: draft, written before starting the code. I'll update it as decisions change.

## 1. Problem

In grocery warehouses a lot of products get damaged, dropped or forgotten during picking and replenishment. Crushed packs, leaking bottles, items that roll under a rack and stay there. Most of this never gets recorded.

That causes a chain of problems:

- the system thinks stock is there when it isn't
- a picker walks to the location and finds it empty
- the customer gets an incomplete order
- nobody knows how much is actually being wasted, or where

FloorOps tries to fix this in three ways:

1. Floor staff can record waste in a few taps, right where it happens, so stock stays accurate.
2. Managers can see where waste happens (which aisles, products, stages, shifts) and what it costs.
3. When a product is missing during picking, the system suggests a good substitute instead of leaving the line empty.

I came up with this idea from working on a warehouse floor myself. All the data in this project (products, locations, orders, numbers) is made up.

## 2. Users and roles

| Role | What they do |
|---|---|
| Associate | Picks orders, refills shelves, logs waste, does aisle sweeps |
| Shift Lead | Everything an Associate does, plus the live waste feed and hotspots for their shift |
| Inventory Manager | Manages products and stock, sees all reports, handles expiring stock |

I merged "picker" and "replenisher" into one Associate role, because on a real floor the same people usually do both.

## 3. User stories

1. As an Associate, I can log a damaged or dropped item in a few taps, so it doesn't go unrecorded.
2. As an Associate, I can record items I find under racks during an aisle sweep.
3. As an Associate, when picking, I'm told which batch to take first (the one that expires first).
4. As an Associate, when a product is out of stock, I see substitutes that fit the customer's order.
5. As a Shift Lead, I see new waste events show up live during my shift.
6. As an Inventory Manager, I can see which aisles, products, stages and shifts cause the most waste and how much it costs.
7. As an Inventory Manager, I get a daily list of stock that is about to expire, so I can mark it down or donate it.
8. As any user, I log in and only see what my role allows.

Each story is a GitHub issue.

## 4. Scope

In scope:

- logging waste and aisle sweeps
- stock that goes down automatically when waste is logged
- "pick this batch first" hints (FEFO)
- substitute suggestions
- daily expiry alerts
- dashboard with hotspots and cost
- live feed for shift leads
- German and English UI
- login with roles
- deployed online

Not in scope for now:

- temperature sensors
- barcode scanner hardware (the UI is built so scanning could be added later)
- connecting to a real warehouse system
- native mobile apps (the web app should work fine on a phone)

## 5. Domain model

```
Product ──< StockBatch >── Location
   │                          │
   └──────< WasteEvent >──────┘

Order ──< OrderLine >── Product   (+ optional substitute Product)
```

**Product**
Sku, Name, Category, Brand, TemperatureZone (Ambient / Chilled / Frozen), PackSize, Unit (g, ml, pcs), Price, IsVegan, IsGlutenFree, IsOrganic.
The size, price and dietary fields are what the substitution logic compares.

**Location**
Code like `A-03-2` (aisle - rack - level), Aisle, Zone.

**StockBatch**
Product, Location, Quantity, ExpiryDate (empty for things that don't expire), ReceivedAt.
The same product can sit in more than one place with different expiry dates, so stock is tracked per batch, not per product.

**WasteEvent**
Product, StockBatch (optional), Location, Quantity, Reason, Stage, UnitPrice, Note, ReportedBy, ReportedAt.

- Reason: Damaged, Crushed, Dropped, Leaking, Expired, FoundUnderRack, Other
- Stage: Inbound, Replenishment, Picking, StockCount, AisleSweep

Two things I want to remember here:

- **UnitPrice is saved on the waste event.** Prices change. If I worked out the cost of old waste using today's price, last month's report would change by itself.
- **The batch is optional.** Something found under a rack usually can't be matched to a batch, but it should still be recorded.

**Order / OrderLine**
Order: OrderNumber, AllowSubstitutes.
OrderLine: Product, Quantity, PickedQuantity, SubstituteProduct, Status (Open, Picked, Substituted, Missing).
Orders are only here so picking and substitutions have something to work with. FloorOps isn't an order system.

## 6. Business rules

1. Logging waste reduces the batch quantity. You can't waste more than what's in the batch.
2. Waste events are never edited or deleted. A mistake is fixed by logging a correction. That way the history can be trusted.
3. When picking, the batch that expires first is suggested first. Batches with no expiry date come last.
4. A substitute must have the same category and temperature zone, and keep every dietary property of the original. A vegan product can only be replaced with a vegan product, gluten-free with gluten-free, organic with organic.
5. Substitutes are ranked by pack size, price and brand. The customer never pays more than the original price.
6. If two substitutes score about the same, the one closer to its expiry date wins, so it gets sold instead of thrown away.
7. If the order says "no substitutes", none are offered and the line is marked as missing.
8. Every night, stock that expires within the next 2 days is flagged. The number of days is a setting.

## 7. Architecture

```
┌──────────────────────────────┐
│  Angular app (web/)          │  phone-friendly screens for the floor,
│  German / English            │  dashboard for managers
└──────────────┬───────────────┘
               │ HTTPS (JSON) + SignalR for live updates
┌──────────────▼───────────────────────────────────────────┐
│  ASP.NET Core API (FloorOps.Api)                         │
│                                                          │
│  Features/   Products, Stock, Waste, Picking,            │
│              Substitution, Dashboard, Auth               │
│  Data/       DbContext, configurations, migrations       │
│  Background  nightly expiry check                        │
│  Hub         live waste feed for shift leads             │
└──────────────┬───────────────────────────────────────────┘
               │ EF Core
        ┌──────▼──────┐
        │ SQL Server  │
        └─────────────┘
```

## 8. Decisions and why

**One API project with feature folders**
In my previous project (InvoiceFlow) I split the backend into Domain, Infrastructure and API projects. For FloorOps I'm keeping everything in one project and grouping code by feature (Waste, Picking, ...). The app is small, and having all the code for a feature in one folder is easier to work with. The downside is that nothing stops one feature from reaching into another, so I have to keep that tidy myself.

**int IDs instead of Guid**
This is an internal tool, so readable IDs are fine and easier to work with. Locations also get human codes like `A-03-2`.

**SQL Server + EF Core**
Waste and stock changes need to happen together (in one transaction), so a relational database makes sense. It's also the stack I know best.

**Substitution logic as a plain class with no database**
It takes a product and a list of candidates and returns them ranked. Because it doesn't touch the database, I can test it with simple lists in unit tests. This is the part with the most rules, so it's the part I want tested the most.

**SignalR for the live feed**
It's built into ASP.NET Core, so no extra service is needed.

**Angular with standalone components and signals**
Matches what I've used at work.

**Hosting**
Decided at the end. Free tiers change, so I'll check what's available when I deploy.

## 9. API sketch

```
POST /api/auth/login

GET  /api/products?search=
POST /api/products
GET  /api/locations

GET  /api/stock?productId=&aisle=
POST /api/stock                                     receive stock

POST /api/waste
GET  /api/waste?from=&to=&aisle=
POST /api/sweeps                                    aisle sweep + found items

GET  /api/orders/{id}/pick-list                     batches in FEFO order
POST /api/orders/{id}/lines/{lineId}/pick
GET  /api/orders/{id}/lines/{lineId}/substitutes
POST /api/orders/{id}/lines/{lineId}/substitute

GET  /api/dashboard/hotspots
GET  /api/dashboard/expiring
```

This will probably change a bit once I start building.

## 10. Repo layout

```
floorops/
├── docs/
│   └── design.md
├── api/
│   ├── FloorOps.slnx
│   ├── src/FloorOps.Api/
│   │   ├── Features/
│   │   ├── Data/
│   │   └── Program.cs
│   └── tests/FloorOps.Tests/
├── web/            Angular app
└── README.md
```

## 11. Plan

| Day | What |
|---|---|
| 1 | Solution setup, domain model, database |
| 2 | Stock and waste logging API |
| 3 | Login and roles |
| 4 | Substitution logic + unit tests |
| 5 | Nightly expiry check, hotspot queries |
| 6 | Angular setup, German/English, login screen |
| 7 | Floor screens: log waste, pick with substitutes |
| 8 | Dashboard |
| 9 | Live feed for shift leads |
| 10 | Docker, CI, deploy, demo data, README |

## 12. Open questions

- Should a Shift Lead be able to approve large waste entries (for example above 50 €)? Maybe later.
- How do I show the warehouse layout on the dashboard? Probably a simple grid of aisles coloured by waste.
- Should substitutions need the customer's approval? For now I'm assuming the customer said yes or no when ordering.