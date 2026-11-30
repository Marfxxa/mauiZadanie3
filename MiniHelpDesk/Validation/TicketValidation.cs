namespace MiniHelpDesk.Validation;

/*
 * Klasa TicketValidator odpowiada za sprawdzanie poprawności
 * danych wprowadzanych przez użytkownika.
 */
public class TicketValidator
{
    /*
     * Sprawdza nazwę, opis i priorytet zgłoszenia.
     * Zwraca słownik zawierający błędy przypisane do pól.
     */
    public Dictionary<string, string> Validate(
        string name,
        string description,
        string priority)
    {
        var errors = new Dictionary<string, string>();

        name = name.Trim();
        description = description.Trim();

        if (name.Length < 3)
            errors["Name"] = "Nazwa musi mieć minimum 3 znaki.";

        if (description.Length < 10)
            errors["Description"] = "Opis musi mieć minimum 10 znaków.";

        if (!new[] { "Niski", "Średni", "Wysoki" }
            .Contains(priority))
        {
            errors["Priority"] = "Wybierz poprawny priorytet.";
        }

        return errors;
    }
}
