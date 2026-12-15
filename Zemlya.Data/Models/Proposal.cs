namespace Zemlya.Data.Models;

public enum ProposalStatus
{
    New,
    Accepted,
    Rejected
}

public class Proposal
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ProposalStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}