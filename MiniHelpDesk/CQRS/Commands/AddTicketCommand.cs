namespace MiniHelpDesk.CQRS.Commands;

/*
 * Komenda zawiera dane potrzebne do utworzenia zgłoszenia.
 */
public record AddTicketCommand(
    string Name,
    string Description,
    string Priority);
