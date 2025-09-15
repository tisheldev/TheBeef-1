using TheBeef.entities;

namespace TheBeef.Interfaces;

public interface ISeatingService
{
    bool isAvailable(string tableId);
    void reserveTable(string tableId);
    void releaseTable(string tableId);
    Table Assign(int guestsAmount);
}