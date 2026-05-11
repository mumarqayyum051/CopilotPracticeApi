namespace CopilotPracticeApi.Api.Utilities;

public class InvoiceNumberGenerator
{
    /// <summary>
    /// Generates a new unique GUID for an invoice.
    /// </summary>
    /// <returns>A new GUID as a string.</returns>
    public string GenerateInvoiceNumber()
    {
        return Guid.NewGuid().ToString();
    }
}
