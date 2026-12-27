namespace FloorOps.Api.Domain;

public enum TemperatureZone { Ambient, Chilled, Frozen }

public enum WasteReason { Damaged, Crushed, Dropped, Leaking, Expired, FoundUnderRack, Other }

public enum WasteStage { Inbound, Replenishment, Picking, StockCount, AisleSweep }

public enum OrderLineStatus { Open, Picked, Substituted, Missing }