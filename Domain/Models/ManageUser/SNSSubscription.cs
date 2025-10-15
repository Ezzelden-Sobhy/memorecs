namespace Domain.Models;

public class SNSSubscription
{
    public int Id { get; set; }

    public string ApplicationUserId { get; set; }

    public string SubscriptionArn { get; set; }

    public ApplicationUser ApplicationUser { get; set; }

}
