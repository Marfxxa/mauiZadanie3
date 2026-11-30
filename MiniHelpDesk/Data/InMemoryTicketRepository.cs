using MiniHelpDesk.Models;

namespace MiniHelpDesk.Data;

/*
 * Repozytorium przechowuje zgłoszenia w pamięci aplikacji.
 * Dane nie są zachowywane po zamknięciu programu.
 */
public class InMemoryTicketRepository : ITicketRepository
{
    private readonly List<Ticket> tickets = new();

    /*
     * Dodaje zgłoszenie do repozytorium.
     */
    public void Add(Ticket ticket)
    {
        tickets.Add(ticket);
    }

    /*
     * Usuwa zgłoszenie o podanym identyfikatorze.
     */
    public void Delete(Guid id)
    {
        var ticket = GetById(id);

        if (ticket != null)
            tickets.Remove(ticket);
    }

    /*
     * Wyszukuje zgłoszenie według identyfikatora.
     */
    public Ticket? GetById(Guid id)
    {
        return tickets.FirstOrDefault(t => t.Id == id);
    }

    /*
     * Zwraca wszystkie zgłoszenia.
     */
    public IReadOnlyList<Ticket> GetAll()
    {
        return tickets.ToList();
    }
}
