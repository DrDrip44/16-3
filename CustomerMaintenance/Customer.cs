namespace CustomerMaintenance;
// <summary> Represents a customer with basic information.</summary>
public class Customer
{
    public Customer() { }
    // <summary> Starts a new instance of the Customer class, collecting basic information.</summary>
    public Customer(string firstName, string lastName, string email) =>
        (this.FirstName, this.LastName, this.Email) = (firstName, lastName, email);
    // <summary> Gets or sets the first name of the customer.</summary>
    public string FirstName { get; set; } = "";
    // <summary> Gets the last name of the customer.</summary>
    public string LastName { get; set; } = "";
    // <summary>  Collects the customers email</summary>
    public string Email { get; set; } = "";

    public string GetDisplayText() => $"{FirstName} {LastName}, {Email}";
}