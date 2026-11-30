using MiniHelpDesk.CQRS.Commands;
using MiniHelpDesk.Data;
using MiniHelpDesk.Models;
using MiniHelpDesk.Validation;

namespace MiniHelpDesk.CQRS.Handlers;

/*
 * Handler obsługuje komendę dodawania zgłoszenia.
 * Przed zapisem sprawdza poprawność danych.
 */
public class AddTicketHandler
{
    private readonly ITicketRepository repository;
    private readonly TicketValidator validator;

    public AddTicketHandler(
        ITicketRepository repository,
        TicketValidator validator)
    {
        this.repository = repository;
        this.validator = validator;
    }

    /*
     * Waliduje dane i zapisuje nowe zgłoszenie.
     * Przy niepoprawnych danych zgłasza wyjątek.
     */
    public Ticket Handle(AddTicketCommand command)
    {
        var errors = validator.Validate(
            command.Name,
            command.Description,
            command.Priority);

        if (errors.Count > 0)
            throw new ArgumentException(
                string.Join("\n", errors.Values));

        var ticket = new Ticket
        {
            Name = command.Name.Trim(),
            Description = command.Description.Trim(),
            Priority = command.Priority,
            Status = "Nowe"
        };

        repository.Add(ticket);

        return ticket;
    }
}
