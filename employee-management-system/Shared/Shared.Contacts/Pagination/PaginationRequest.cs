namespace Shared.Contacts.Pagination;

// Defaults must be on the constructor: [AsParameters] ignores property initializers.
public record PaginationRequest(int LastPageKey = 0, int PageSize = 10, int Page = 1);
