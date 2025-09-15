using TheBeef.entities;
using TheBeef.Interfaces;
using TheBeef.Repository;

namespace TheBeef.Services;

public class SeatingService:ISeatingService
{
  private readonly ITableRepository _tables;
  public SeatingService(ITableRepository tables) => _tables = tables ?? throw new ArgumentNullException(nameof(tables));

  public bool isAvailable(string tableId)
  {
    var table = _tables.GetById(tableId);
    return table.isAviliable;
  }

  public void reserveTable(string tableId)
  {
    var table = _tables.GetById(tableId);
    if (!table.isAviliable)
      throw new Exception($"Table {tableId} not available");
    table.isAviliable = false;
    _tables.Save(table);
  }

  public void releaseTable(string tableId)
  {
    var table = _tables.GetById(tableId);
    if (!table.isAviliable)
    {
      table.isAviliable = true;
      _tables.Save(table);
    }
  }

  public Table Assign(int guestsAmount)
  {
    if (guestsAmount <= 0) throw new ArgumentOutOfRangeException(nameof(guestsAmount));
    var table = _tables.GetAll().Where(table => table.isAviliable && table.Seats >= guestsAmount)
      .OrderBy(table => table.Seats)
      .FirstOrDefault();
    if (table is null)
      throw new InvalidOperationException("No table available for this guests amount");
    table.isAviliable = false;
    _tables.Save(table);
    return table;
  }
}