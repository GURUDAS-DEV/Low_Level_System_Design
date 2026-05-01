// Lets code written against IProcessPayment use LegacyGateway unchanged.
class LegacyGatewayAdapter : IProcessPayment
{
    private readonly LegacyGateway gateway;

    public LegacyGatewayAdapter(LegacyGateway gateway)
    {
        this.gateway = gateway;
    }

    public void Processing(double amount, string currency) => gateway.ExecuteTransaction(amount, currency);

    public bool IsPaymentSuccessfully() => gateway.CheckStatus(gateway.GetReferenceNumber());

    public string GetId() => "LEGACY_" + gateway.GetReferenceNumber();
}
