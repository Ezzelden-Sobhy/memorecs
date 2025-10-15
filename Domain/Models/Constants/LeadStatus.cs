using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Constants;

public enum LeadStatus
{
    [Display(Name = "Prospecting => Initial stage where the lead is identified but not yet contacted")]
    Prospecting,
    [Display(Name = "Contacted => The lead has been reached out to via phone, email, or other means.")]
    Contacted,
    [Display(Name = "Qualified => The lead has shown interest and meets certain criteria, such as budget, need, authority, and timeline (BANT).")]
    Qualified,
    [Display(Name = "Proposal Sent => A proposal or quote has been sent to the lead")]
    ProposalSent,
    [Display(Name = "Negotiation => Negotiations are ongoing with the lead regarding terms, pricing, etc.")]
    Negotiation,
    [Display(Name = "Closed-Won => The lead has converted into a paying customer or client.")]
    ClosedWon,
    [Display(Name = "Closed-Lost => The lead did not convert into a customer for various reasons.")]
    ClosedLost,
}