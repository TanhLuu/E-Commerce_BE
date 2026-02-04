using MediatR;
using E_Commerce.Application.Models.Chat.ViewHistory;

namespace E_Commerce.Application.UseCases.Chat.ViewCustomerHistory;

public class ViewCustomerChatHistoryQuery
    : IRequest<IEnumerable<ViewConversationHistoryResponse>>
{
    public Guid CustomerId { get; set; }
}
