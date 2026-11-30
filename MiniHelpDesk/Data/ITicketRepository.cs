using MiniHelpDesk.Models;

namespace MiniHelpDesk.Data;

/*
 * Interfejs repozytorium określa operacje odczytu,
 * dodawania i usuwania zgłoszeń.
 */
public interface ITicketRepository
{
    void Add(Ticket ticket);
    void Delete(Guid id);
    Ticket? GetById(Guid id);
    IReadOnlyList<Ticket> GetAll();
}
