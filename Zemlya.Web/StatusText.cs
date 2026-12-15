using Zemlya.Data.Models;

namespace Zemlya.Web;

public static class StatusText
{
    public static string Russian(ObjectStatus s) => s switch
    {
        ObjectStatus.Draft => "Черновик",
        ObjectStatus.Review => "На проверке",
        ObjectStatus.Published => "Опубликован",
        _ => s.ToString()
    };

    public static string Russian(ProposalStatus s) => s switch
    {
        ProposalStatus.New => "Новая",
        ProposalStatus.Accepted => "Принята",
        ProposalStatus.Rejected => "Отклонена",
        _ => s.ToString()
    };
}