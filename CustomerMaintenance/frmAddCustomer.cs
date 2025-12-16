namespace CustomerMaintenance;
using Murach.Validation;
public partial class frmAddCustomer : Form
{
    public frmAddCustomer()
    {
        InitializeComponent();
    }

    private Customer customer = null!;

    public Customer GetNewCustomer()
    {
        this.ShowDialog();
        return customer;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (IsValidData())
        {
            customer = new Customer(txtFirstName.Text, txtLastName.Text, txtEmail.Text);
            this.Close();
        }
    }

    private bool IsValidData()
    {
        bool success = true;
        string errorMessage = "";

        errorMessage += Validator.IsPresent(txtFirstName.Text, nameof(Customer.FirstName));
        errorMessage += Validator.IsPresent(txtLastName.Text, nameof(Customer.LastName));
        errorMessage += Validator.IsValidEmail(txtEmail.Text, nameof(Customer.Email));

        if (errorMessage != "")
        {
            success = false;
            MessageBox.Show(errorMessage, "Entry Error");
        }
        return success;
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        this.Close();
    }

    private void txtFirstName_TextChanged(object sender, EventArgs e)
    {
        Validator.IsPresent(txtFirstName.Text, nameof(Customer.FirstName));

        // I hope I did this correctly, I am not sure how the Intellisense works here. Maybe I should delete what is in inside the parentheses?
    }

    private void txtLastName_TextChanged(object sender, EventArgs e)
    {

    }

    private void txtEmail_TextChanged(object sender, EventArgs e)
    {

    }
}